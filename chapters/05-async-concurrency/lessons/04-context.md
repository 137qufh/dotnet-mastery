# 同步上下文和 ConfigureAwait

`SynchronizationContext` 回答一个问题：等待结束之后，延续要回到哪。
UI 框架有一个。
经典 ASP.NET 有一个，用来恢复请求的 `HttpContext`。
ASP.NET Core 的请求路径上通常没有。
控制台程序也没有，除非你自己装一个。
把「永远有」或「永远没有」写进库里，代码就只在一种宿主里是对的。

## 捕获和放弃

示例装了一个上下文，`ToString` 返回 `ui`。
它的 `Post` 在调用回调之前把 `Current` 设成自己。
然后：

```text
configure-true=ui configure-false=none
```

`ConfigureAwait(true)` 是默认值。
等待从线程池上完成之后，延续被 `Post` 回 `ui`，所以 `SynchronizationContext.Current` 又是这个上下文。
`ConfigureAwait(false)` 不再投递。
延续在完成通知所在的线程上继续，`Current` 是 `none`。
任务若在 `await` 时已经完成，`ConfigureAwait(false)` 不会换线程，代码仍在当前上下文里同步往下走。
[`ContextFlow.AfterYieldAsync`](../../../exercises/ch05/ContextFlow.cs) 先把等待登记下来，再让另一个线程完成任务。
测试把上下文换成名字是 `probe` 的实现，`true` 得到 `probe`，`false` 得到 `none`。
当前线程上本来就没有上下文时，两个参数都得到 `none`。
没有东西可恢复。

`ConfigureAwait(false)` 不影响令牌，也不影响异常。
它只影响这一次 `await` 的延续。
方法里后面的 `await` 如果没写，又会捕获当时的上下文。
库代码在每一个 `await` 上都写 `false`，是为了不把调用者的 UI 或请求上下文拖进后续的 I/O。
应用代码在 UI 上要更新控件时，需要回到那个上下文，就保留默认，或者在内部用 `false`、在最外层再切回来。

## 同步等待怎样死锁

单线程上下文只有一个线程在抽 `Post` 进来的回调。
如果这个线程自己堵住等待任务，投回来的延续永远排不上。
示例用一个专用线程跑这种上下文。
回调里启动 `await Task.Delay(1)`，默认捕获上下文，然后 `Wait(300)`。
结果是：

```text
sync-over-async=blocked
```

三百毫秒是探测用的上限，不是产品里的超时合同。
`Delay` 在池线程上完成，延续要 `Post` 回那个被 `Wait` 占住的线程。
线程不回到循环，延续不跑，`Wait` 就到点返回 `blocked`。
换成 `ConfigureAwait(false)`，延续不需要那个线程，等待能结束。
这就是 UI 上 `.Result` 和 `.Wait()` 卡死的机制。
ASP.NET Core 没有这个上下文，同样的 `.Result` 不一定死锁，但它仍占着一个池线程，第 1 课的饥饿还在。
不要用「在我这台控制台上没死锁」证明 `.Result` 是安全的。

`Send` 比 `Post` 更危险。
`Send` 要在目标线程上同步执行。
目标线程如果就是调用者，它在等自己。
示例里的上下文让 `Send` 直接抛 `NotSupportedException`。
生产里的 UI 上下文会真的去 `Send`，死锁更安静。

## 库和应用的分界

库不知道调用者有没有上下文。
库的 `await` 使用 `ConfigureAwait(false)`，把「回不回 UI」留给应用最外层。
应用的事件处理程序要碰控件，就不要在整个调用链上都 `false`，否则你得自己把更新封送回去。
测试可以安装一个上下文，断言恢复之后的名字。
测试结束要把它设回原来的值。
xUnit 可能在同一条线程上跑下一个测试，泄漏的上下文会让别的测试突然变成串行投递。

[`BoundedWorkers`](../../../exercises/ch05/BoundedWorkers.cs) 的等待也带了 `ConfigureAwait(false)`。
名额释放在 `finally` 里，和延续跑在哪个线程无关。
上下文决定的是代码位置，不是信号量的计数。

## 不要和 ExecutionContext 混在一起

`SynchronizationContext` 决定延续的投递位置。
`ExecutionContext` 带着 `AsyncLocal<T>`、安全主体这类逻辑调用上下文，默认会跟着 `await` 走。
`ConfigureAwait(false)` 不关掉 `ExecutionContext`。
你在 `await` 之后仍然读得到自己设下的 `AsyncLocal`。
`ExecutionContext.SuppressFlow` 才会打断它，而且很容易让后面的异步本地值丢在池线程上。
业务代码不需要抑制它。

示例的 `ProbeContext.Post` 在回调期间把 `Current` 设成自己，回调结束再设回去。
这是同步上下文的最低实现。
它没有自己的线程。
死锁那个探测才有专用线程：队列里的回调只在那一个线程上执行，所以 `Wait` 能把它卡死。
两种上下文回答的测试也不一样。
恢复名字用没有专用线程的 `Post` 就够了。
死锁必须有一个会被堵住的唯一执行者。

UI 框架的上下文两者都有：控件线程是唯一执行者，`Post` 把委托封送过去。
在那个线程上 `Wait`，就和探测里的 `blocked` 是同一个结构。

## 常见错误

- 在库里依赖 `SynchronizationContext.Current` 一定存在。控制台和 ASP.NET Core 上它是 `null`，示例里 `configure-false=none` 就是这个结果。
- 在 UI 线程上 `task.Wait()`。单线程上下文的探测结果是 `blocked`。
- 只在第一个 `await` 上写 `ConfigureAwait(false)`，后面的 `await` 又捕获了中途出现的上下文。
- 用 `ConfigureAwait(false)` 代替取消或超时。它不缩短操作，只改变恢复的地方。
- 测试里 `SetSynchronizationContext` 之后不恢复。后面的测试会继承它。

## 可运行的例子

`AsyncDemo` 打印 `configure-true=ui` 和 `configure-false=none`。
死锁那一行来自同一次 SDK 上的另一个小进程：单线程上下文里 `Wait(300)` 返回 `blocked`。
它不进测试，因为那三百毫秒是观察「没有进展」的上限。
测试锁的是恢复之后的名字，不锁墙钟。

## 检查点

1. `configure-true=ui` 说明延续回到了哪？
2. 为什么 `false` 得到 `none`？
3. 单线程上下文上 `Wait` 为什么是 `blocked`？
4. ASP.NET Core 没有这个上下文时，`.Result` 还剩什么问题？
5. 库代码为什么在 `await` 上写 `ConfigureAwait(false)`？

<details>
<summary>答案</summary>

1. 回到了捕获到的那个上下文。示例里它的名字是 `ui`。
2. 延续没有被投递回去，完成时所在的线程上没有这个上下文。
3. 唯一能执行 `Post` 回调的线程正堵在 `Wait` 上。延续排不进去，等待到上限。
4. 它占住池线程。被等的延续如果也需要池线程，就会饥饿。见第 1 课。
5. 库不拥有 UI，也不该把调用者的上下文拖过每一次 I/O。回不回界面由应用的最外层决定。

</details>
