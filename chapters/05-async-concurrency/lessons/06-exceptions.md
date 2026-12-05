# 异步异常

同步方法抛出的异常顺着调用栈走。
`async` 方法抛出的异常被放进返回的任务。
调用者 `await` 它，异常才在等待的地方重新抛出。
多个任务一起等待时，你看到的往往不是全部。
没人等待的任务，异常会一直留到终结，然后变成未观察异常。

## await 只给你一个

两个任务分别带着 `InvalidOperationException("alpha")` 和 `ArgumentException("beta")`。
`await Task.WhenAll(...)` 的结果是：

```text
await-type=InvalidOperationException await-msg=alpha inners=2
```

等待点抛出的是第一个异常，类型和消息都是 `alpha`。
任务自己的 `Exception` 属性仍是 `AggregateException`，里面有两个内部异常。
只写 `catch (InvalidOperationException)` 会把 `beta` 吃掉，好像它没发生过。
[`AsyncErrors.MessagesAsync`](../../../exercises/ch05/AsyncErrors.cs) 先 `await Task.WhenAll`，接住这一个，再按原来的顺序读每个任务。
失败的任务贡献 `InnerExceptions[0].Message`。
取消的任务贡献单词 `canceled`，这样合同不依赖 `OperationCanceledException` 的英文消息。
成功的任务不贡献消息。
全部成功得到空列表。
`null` 列表或其中的 `null` 任务抛 `ArgumentNullException`。
默认构造的 `InvalidOperationException` 也有消息，是运行时的那句 “Operation is not valid…”。
空消息不是默认构造的结果。

`Task.WhenAll` 在任何一个失败时就结束等待，但其他任务还在跑。
它不会取消它们。
你如果希望失败时停掉其余的，要把一个链接令牌传进每个任务，并在捕获之后取消。
这一章的管道不这么做：工人抛出的异常让 `CompleteAsync` 失败，已经交给处理函数的项不会再交一次。

## 未观察的任务

没人 `await`、也没人读 `Exception` 的失败任务，会在被回收时触发 `TaskScheduler.UnobservedTaskException`。
示例把 `Task.Run` 放进一个不会被内联的方法里。
那个方法等到 `IsFaulted` 才返回。
读 `IsFaulted` 不会访问 `Exception`，所以失败仍然算未观察。
方法返回后，唯一的局部引用消失，任务才变得可回收。
如果在 `Task.Run` 还排在池里时就 `GC.Collect`，任务仍被池根着，终结器不会跑，事件就是 `none`。
Ubuntu 上的自检曾经因此失败，Windows 上任务碰巧已经跑完。
等它进入失败状态再回收，两次系统才一致：

```text
unobserved-type=AggregateException
unobserved-inner=InvalidOperationException lost
```

事件参数里的异常仍然是 `AggregateException`。
处理函数调用了 `SetObserved`。
不调用的话，有的宿主会在事件之后把进程打下来。
这不是你该依赖的日志通道。
终结器什么时候跑，测试不锁。
示例是单独的进程，回收是它自己要求的。
生产代码的做法是等待任务，或者在确定不再关心结果时显式观察它。

`async void` 更糟。
它没有任务可以等。
异常直接进同步上下文，没有上下文时可能变成未处理异常。
事件处理程序是少数还看得到 `async void` 的地方，因为事件签名是 `void`。
库的公共方法不要返回 `void` 又标记 `async`。

## 和取消的差别

取消不是失败。
`OperationCanceledException` 表示调用者或超时要求停下。
把它记成普通错误，重试策略会把用户的取消当成一次需要重试的故障。
[`MessagesAsync`](../../../exercises/ch05/AsyncErrors.cs) 把取消单独标成 `canceled`，把故障的消息分开。
调用者可以数故障，也可以对取消做别的事。
`WhenAll` 里既有故障又有取消时，`await` 可能抛出故障那一个。
各个任务的状态要自己看，不能只看那一个 catch。

## 一个任务和很多任务是同一种形状

单独 `await` 一个失败的 `Task`，抛出的也是内部异常，不是 `AggregateException`。
`task.Exception` 上仍是那个包装。
`WhenAll` 的特殊之处只是包装里可以有多个内部异常，而 `await` 仍然只重新抛出一个。
[`MessagesAsync`](../../../exercises/ch05/AsyncErrors.cs) 因此在 `catch` 之后走回原来的列表，按输入顺序读 `IsFaulted` 和 `IsCanceled`。
顺序是调用者给的顺序，不是「谁先失败」。
`WhenAll` 把第一个失败当作 `await` 的那个，其余的仍要靠这个循环才看得见。

失败的任务如果还有人会 `await`，就不要在循环里把 `Exception` 读完又当成未观察。
读过 `Exception`，或 `await` 过，任务就被观察了。
示例里的 `lost` 是两者都没做。
强制 `GC.Collect` 加上 `WaitForPendingFinalizers` 之后，事件才出现。
这证明通道存在，不证明它会在你的请求路径上及时出现。
请求路径上的做法仍是等待。

`async` 方法里 `throw` 之后的代码不会跑。
状态机把这个异常交给建造器，任务变成失败。
外壳方法在调用私有状态机之前抛出的异常不会进任务。
测试因此对 `null` 使用 `ThrowsAsync` 也能接住同步抛出，但合同本身是同步的参数检查。

## 常见错误

- `catch` 住 `WhenAll` 抛出的一个异常，就认为其余任务都成功了。`inners=2` 说明还有另一个。
- 写 `async void` 的辅助方法。异常没有任务可挂。
- 启动 `Task.Run` 之后不保存返回值。失败会变成上面的 `lost`。
- 在未观察事件里做业务补偿。它跑在终结阶段，对象可能已经不能用了。
- 把取消和故障合成一种异常类型。重试和用户取消需要不同的反应。
- 假定 `await` 抛出的就是 `AggregateException`。这次抛出的是 `InvalidOperationException`。`AggregateException` 在 `Task.Exception` 上。

## 可运行的例子

`AsyncDemo` 打印 `await-type`、`await-msg`、`inners`，以及 `unobserved-type` 和 `unobserved-inner`。
[`ErrorTests`](../tests/ErrorTests.cs) 锁住消息顺序：`alpha` 然后 `beta`，成功的任务被跳过，取消标成 `canceled`。

## 检查点

1. 为什么 `await WhenAll` 的类型是 `InvalidOperationException`，而 `inners` 是 2？
2. `Task.Exception` 和 `await` 抛出的对象是什么关系？
3. 未观察异常外面为什么还包着 `AggregateException`？
4. `async void` 和丢掉 `Task` 有什么共同点？
5. 为什么取消不该走和故障一样的重试？

<details>
<summary>答案</summary>

1. `await` 只重新抛出其中一个。两个任务都失败了，所以 `Exception.InnerExceptions` 的数量是 2。
2. `Task.Exception` 始终是包住全部内部异常的 `AggregateException`。`await` 拆开它，抛出其中一个内部异常。
3. 任务的失败存储格式就是 `AggregateException`，未观察事件拿到的是同一份。
4. 调用者都没有一个可以 `await` 的任务。异常只能从上下文或未观察事件里冒出来。
5. 取消是调用者的决定。重试会把用户已经放弃的操作再做一遍。

</details>
