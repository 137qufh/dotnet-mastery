# 取消

取消是协作的。
`CancellationToken` 不会把别人的线程杀掉。
它只是一个可以查看的标志，外加一组在标志竖起来时运行的回调。
工作要在自己方便的地方看这个标志：循环的下一轮、下一次 I/O、下一次申请名额。
不看的代码会一直跑到自己结束。

## 令牌、链接和超时

[`Cooperative.SumAsync`](../../../exercises/ch05/Cooperative.cs) 在每个元素之前调用 `ThrowIfCancellationRequested`。
令牌在进入之前就已经取消，方法同步抛 `OperationCanceledException`，一个元素都不加。
列表的第一个元素在被读取时取消令牌，下一轮检查就失败，任务以取消结束。
这是确定的，不靠睡眠：取消发生在我们自己的索引器里，发生在下一次检查之前。
空列表的和是 0。
`checked` 的加法在 `int.MaxValue + 1` 时抛 `OverflowException`，那不是取消。

`Link` 使用 `CancellationTokenSource.CreateLinkedTokenSource`。
任一输入取消，链接出来的源也取消。
没有令牌就抛 `ArgumentException`。
`null` 数组抛 `ArgumentNullException`。
链接源用完要释放。
它登记在每个输入上，不释放就会把回调留在那些令牌上。

超时不是另一种令牌。
它是「到点时取消」的源。
`TimeProvider` 上这次没有 `CreateCancellationTokenSource`。
[`Cooperative.Timeout`](../../../exercises/ch05/Cooperative.cs) 用 `CreateTimer`：延迟到了就 `Cancel`。
`FakeTimeProvider` 把这个延迟变成可拨动的时钟。

```text
delay-before=False delay-after=True now=2026-12-05T00:00:00.5000000+00:00
```

这是 `Task.Delay(500ms, time)` 在 `Advance(500ms)` 前后的状态。
`Timeout` 用的是同一个计时器。
两秒的源在 `Advance` 之前 `IsCancellationRequested` 是 false，拨过两秒之后是 true。
拨四秒不会取消一个五秒的源。
延迟是 `TimeSpan.Zero` 时，方法直接取消并返回，不等时钟。
负延迟抛 `ArgumentOutOfRangeException`。
`timeProvider` 是 `null` 抛 `ArgumentNullException`。

回调里要防着源已经被释放。
`Cancel` 可能抛 `ObjectDisposedException`。
计时器触发之后把自己 `Dispose`，避免一次超时留下一个永久的定时器。

## 谁的令牌

一个操作通常有两个令牌要看：调用者的，和你自己的生命周期。
[`BoundedWorkers`](../../../exercises/ch05/BoundedWorkers.cs) 用 `CreateLinkedTokenSource` 把两者连在一起。
调用者取消，等待名额的那一步结束，委托不会开始。
对象被释放，同样取消。
已经在跑的委托拿到的是这个链接令牌。
它看不看，是委托的事。
工人类型不能从外面把委托的线程打死。

通道的 `WriteAsync` 也接受令牌。
通道满了，写入停在那里。
取消这个令牌，写入以 `OperationCanceledException` 结束，那一项没有被接受。
[`ImportPipeline`](../../../exercises/ch05/ImportPipeline.cs) 的测试把第三项卡在满通道上再取消，处理过的集合里没有 3，有 1 和 2。
已经成功返回的写入不会因为后来的取消被撤回。
取消的是还没进去的那一次等待。

`OperationCanceledException` 派生于 `System.Exception`，`TaskCanceledException` 又派生自它。
测试用 `catch (OperationCanceledException)` 把两种都接住。
`Assert.Throws` 要精确类型时，已取消的 `Task.Delay` 常常是 `TaskCanceledException`。
合同写成「是取消」，不要写成某一个具体的子类，除非你自己 `throw new OperationCanceledException(token)`。

## 回调在谁的线程上跑

`ThrowIfCancellationRequested` 在已取消时抛 `OperationCanceledException`，并且异常带着那个令牌。
只读 `IsCancellationRequested` 的代码必须自己决定返回什么。
求和选择抛出，因为「加了一半」不是一个可以拿去用的结果。
管道的写入选择把取消抛给正在等的那一个调用者，已经返回的写入保持有效。

`Register` 的回调在调用 `Cancel` 的那个线程上同步运行。
回调里再 `Wait` 同一个操作，会自己等自己。
回调里只做标志位、`TrySetResult` 或从队列里摘掉等待者。
令牌桶取消等待者时就是这样：在锁里把等待者移出队列，再 `TrySetCanceled`。
链接源的实现本质上也是登记。
每个输入取消时回调把链接源取消。
`Dispose` 摘掉这些登记。
长寿命的令牌上留下短寿命操作的回调，回调会在以后某次取消时碰到已经释放的对象。

`CancellationToken` 是结构体，复制很便宜。
`CancellationTokenSource` 才是必须释放的对象。
不要为了「每次检查都新造一个源」。
源属于某一次操作或某一个生命周期，令牌才传进方法。

## 常见错误

- 造一个 `CancellationTokenSource`，却从不把它的 `Token` 传进循环。标志变了也没人看。
- 用 `Thread.Sleep` 当超时。测试和产品都会随机器变慢而偶发失败。用令牌和 `TimeProvider`。
- 把 `CancellationToken.None` 传进每一个调用，又在文档里写「支持取消」。`None` 永远不会取消。
- 链接源不释放。每个被链接的令牌都留着你的回调。
- 取消之后仍然把那一项算作已接受。满通道上被取消的写入没有进入管道，测试因此要求集合里没有它。
- 在令牌回调里做会阻塞的工作，或再去等同一个令牌。回调在发信号的线程上跑，它应该只做很短的状态修改。

## 可运行的例子

示例的 `delay-before` / `delay-after` 就是 `FakeTimeProvider` 驱动的等待。
超时源的拨钟在 [`CancellationTests`](../tests/CancellationTests.cs) 里，不靠墙钟。
求和、链接和「第一项读取时取消」也在那里。

## 检查点

1. 为什么取消不会停止一个从不检查令牌的循环？
2. `Link` 在其中一个输入取消时做什么？
3. 为什么超时用 `CreateTimer`，而不是 `Thread.Sleep`？
4. 延迟为 0 的 `Timeout` 在 `Advance` 之前是什么状态？
5. 满通道上取消 `WriteAsync` 之后，那一项会被处理吗？

<details>
<summary>答案</summary>

1. 令牌只是标志和回调。不读它的代码不会自己停下来。
2. 链接源也变为已取消。任一输入就够了。
3. 睡眠把线程占住，而且测试要等真实时间。计时器配合 `FakeTimeProvider`，`Advance` 就触发取消。
4. 已经取消。方法在返回前就调用了 `Cancel`。
5. 不会。写入没有成功返回，工人看不到这一项。

</details>
