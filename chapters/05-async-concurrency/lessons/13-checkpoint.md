# 检查点

这一章的合同是：池被堵住时工作会停，状态机把跨 `await` 的局部变量留在堆上，取消和时钟不靠睡眠，通道接受过的项会排空。
下面每一条都能在示例输出或测试里对上。
先答，再打开折叠。

## 池和值任务

新进程打印 `min=4,1 max=32767,1000 avail=32767,1000 threads=0`。
4 不是合同。
上限收成 2、两个工人堵在闸门上时，`thirdRan=False`，`threads=2`。
放开之后第三个项才跑。
一万次已完成的 `ValueTask` 包装分配 0 字节。
一万次 `Task.FromResult` 分配 720000 字节。
通道的 `ValueTask` 在消费之后再查状态，抛出 “already consumed”。
已完成的 `new ValueTask<int>(42)` 在这套 SDK 上连读两次也还是 42。
那不是许可。

1. 为什么要先 `SetMinThreads(2)` 再 `SetMaxThreads(2)`？
2. 72 字节能不能写进测试？

## 状态机和上下文

示例的状态机叫 `<SampleAsync>d__0`。
字段包括 `<>1__state`、`<>t__builder`、参数、跨等待的 `<local>5__2` 和 `<>u__1`。
`configure-true=ui`，`configure-false=none`。
单线程上下文上 `Wait(300)` 的结果是 `blocked`。
`await Task.WhenAll` 抛出 `alpha`，`Exception` 里仍有 2 个内部异常。
丢掉的任务先进入失败状态并且不再被引用，强制回收之后以 `AggregateException` / `InvalidOperationException lost` 出现。

3. `<>1__state` 存的是什么？
4. 为什么 ASP.NET Core 上 `.Result` 不一定死锁，却仍然危险？

## 取消、序列和锁

求和在每一项之前看令牌。
提前取消则同步抛出，一项都不加。
链接源在任一输入取消时取消。
`FakeTimeProvider.Advance` 触发超时，零延迟则立刻取消。
`await foreach` 在第一项之后取消，集合里只留下那一项。
`LockedCounter` 八路各加 200 次等于 1600。
`Interlocked` 八路各加 250 次等于 2000。
`volatile` 的发布是先值后标志。成功的读者看到的是 8，不是半初始化的数。
`ReaderWriterLockSlim` 让 `Bug` 和 `bug` 保持两个键。

5. `volatile` 为什么修不好 `count++`？
6. 超时为什么不使用 `Thread.Sleep`？

## 集合、通道和并行

序数计数下 `Bug` 出现一次、`bug` 出现两次。
`AddOrUpdate` 的委托可能跑多次。
容量 1 的管道在工人堵在处理函数里时，第二次写入仍能完成，第三次等待。
`CompleteAsync` 排空已接受的项。
被取消的那一次写入不会被处理。
一百个并发项每个恰好一次。
`ForEachAsync` 的并行度 2 在闸门打开前只有两个人进去。
三种求和在表里结果相同。
两个 `int.MaxValue` 放进 `long` 是 `2L * int.MaxValue`。

7. 为什么第三次写入才是背压，而不是第二次？
8. 并行循环体里为什么不能无锁地改 `List<T>`？

## 时间和两个星号

令牌桶从满开始，补充不超过容量。
等待者按调用顺序离开。
取消等待者不消耗令牌。
`AsyncMemoizer` 对同一个键只跑一个工厂。
取消其中一个等待者，工厂继续，另一个人拿到结果。
取消唯一的等待者，工厂的令牌被取消。
失败不缓存。
容量里全是未完成的调用时，新键抛 `InvalidOperationException`。
最近最少使用的已完成项会被新键挤掉，正在飞的项不会被挤掉。

9. 为什么失败的工厂调用不能留在缓存里？
10. 唯一的等待者取消时，工厂为什么也该取消？

## 把这些数放回锻坊

导入不能在池线程上 `.Wait()`。
上限一旦被工人占满，处理下一项的延续就和示例里的第三个工作项一样跑不起来。
写入用通道的 `WriteAsync`，限速用认 `TimeProvider` 的令牌桶，同一个键的重复工作用合并缓存。
三项都是等待，不是占住线程。
关闭用 `CompleteAsync` 排空，不用取消去扔掉已经接受的日志行。

`min=4` 和 720000 只描述这次进程。
换一台机器，下限会变。
换一个运行时，任务对象的大小会变。
测试锁的是形状：堵住且没有余量时新工作不跑，已完成的 `ValueTask` 包装差为 0，接受过的项恰好处理一次，假时钟不靠睡眠。

## 常见错误

- 用这一页的 `min=4` 或 720000 代替规则。4 随 CPU 变，72 字节随运行时变。堵住时第三个项不跑、已完成的 `ValueTask` 不分配，才是要记住的形状。
- 把 `ConfigureAwait(false)` 当成取消。它只改变延续回到哪。
- 在测试里 `Thread.Sleep` 来“等线程池冷静”。本章的并发合同都是计数器和假时钟。
- 关闭通道时取消读者。已经写入的项会留在缓冲区里不被处理。

## 可运行的例子

```bash
dotnet run --project chapters/05-async-concurrency/examples/AsyncDemo
dotnet test --project chapters/05-async-concurrency/tests/Ch05.Tests.csproj
```

示例以 `AsyncDemo: ok` 结束，并打印池、分配、通道、`WhenAll`、上下文、未观察任务、状态机字段和假时钟。
失败时退出码是 1，标准错误里是失败项的名字。
测试覆盖桶、合并缓存和管道。那些结果是整数和集合，不打印在示例里。

<details>
<summary>答案</summary>

1. 上限不能低于当前下限。这台机器的下限是 4，先降上限会失败。
2. 不能。它是这一万次、这个运行时的测量。测试只断言 `ValueTask` 的差是 0，任务包装更大。
3. 下一次 `MoveNext` 从哪一段继续。
4. 那里通常没有单线程同步上下文，所以不一定自己等自己。它仍然占着池线程，被等的工作可能也需要池线程。
5. `++` 是读改写三步。`volatile` 不把它们合成一个原子操作。
6. 睡眠占住线程，而且随机器变慢。`TimeProvider` 的假时钟用 `Advance` 触发定时器。
7. 工人已经把第一项从通道里取走了。容量里的那一个槽还能放下第二项。第三项才在槽外等待。
8. `List<T>` 不允许并发写。两个分区同时 `Add` 会损坏内部结构。
9. 下一次调用应该可以再试。把异常留在缓存里，这个键就永远失败。
10. 没有人再等结果。继续跑工厂是在做调用者已经放弃的工作，也应该把取消传进工厂本身。

</details>

练习从 [BoundedWorkers](../../../exercises/ch05/BoundedWorkers.cs) 到 [AsyncMemoizer](../../../exercises/ch05/AsyncMemoizer.cs)。
下一课把通道、取消和排空收成导入管道。
