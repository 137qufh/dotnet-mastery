# 05 异步、线程与并行

状态：**已完成**。

这一章测量线程池在被堵住时会发生什么，`async` 方法实际生成的状态机，以及有界通道怎样把背压变成等待而不是无限的队列。
示例 [`AsyncDemo`](examples/AsyncDemo/Program.cs) 在自己的进程里做这些观察，以 `AsyncDemo: ok` 结束。
失败时退出码是 1。

测试不使用 `Thread.Sleep`。
时间相关的合同用 `FakeTimeProvider` 把时钟往前拨。
取消、并发上限和「每一项恰好处理一次」都由任务和计数器锁住，不靠墙钟。

## 阅读顺序

1. [线程和线程池](lessons/01-threads.md)
2. [Task 和 ValueTask](lessons/02-valuetask.md)
3. [async 状态机](lessons/03-state-machine.md)
4. [同步上下文和 ConfigureAwait](lessons/04-context.md)
5. [取消](lessons/05-cancellation.md)
6. [异步异常](lessons/06-exceptions.md)
7. [IAsyncEnumerable](lessons/07-async-enumerable.md)
8. [锁、原子操作和内存模型](lessons/08-synchronization.md)
9. [并发集合](lessons/09-concurrent.md)
10. [Channel 和背压](lessons/10-channels.md)
11. [Parallel 和 PLINQ](lessons/11-parallel.md)
12. [TimeProvider](lessons/12-time.md)
13. [检查点](lessons/13-checkpoint.md)
14. [项目：有界通道导入](lessons/14-project-import.md)

## 动手

```bash
dotnet run --project chapters/05-async-concurrency/examples/AsyncDemo
dotnet test --project chapters/05-async-concurrency/tests/Ch05.Tests.csproj
```

练习在 [`exercises/ch05`](../../exercises/ch05)，解答在 [`solutions/ch05`](../../solutions/ch05)。

## 交给锻坊的一层

日志导入走 [`ImportPipeline<T>`](../../exercises/ch05/ImportPipeline.cs)。
容量有限。生产者在通道满时等待。`CompleteAsync` 停止接收，并等已经接收的项被工人处理完。
成功写入的项不会丢，也不会被处理两次。
