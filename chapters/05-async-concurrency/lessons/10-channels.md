# Channel 和背压

通道是异步的生产者-消费者队列。
`Channel.CreateUnbounded` 会一直接，直到内存不够。
`Channel.CreateBounded` 有容量。
容量满时，`WriteAsync` 不返回，直到读者取走一项。
这就是背压：快的一方等慢的一方，而不是把差出来的数据堆成列表。

## 容量是缓冲区，不是「正在处理的项」

[`ImportPipeline<T>`](../../../exercises/ch05/ImportPipeline.cs) 用 `BoundedChannelFullMode.Wait`。
工人从 `ReadAllAsync` 里取项，再调用你的处理函数。
处理函数还在 `await` 时，那一项已经离开通道。
通道里又能放进 `capacity` 个新项。
所以「容量 1、一个工人正堵在处理函数里」时，第二次 `WriteAsync` 仍然能完成，它占住那一个空位。
第三次才等。

测试把这个顺序钉死。
第一项进入处理函数并停住。
第二项写入成功。
第三项的 `ValueTask` 在放开处理函数之前 `IsCompleted` 是 false。
放开之后第三次写入完成，三项都被看到，而且各一次。
取消停在第三次写入上的令牌，那一项不出现在处理结果里。
前两项在。
这就是上一课说的：取消的是还没被接受的等待。

`Wait` 以外还有 `DropWrite`、`DropOldest`、`DropNewest`。
它们不抛，也不等，只是丢掉数据。
导入日志不能丢。
这一章只用 `Wait`。
要在满的时候立刻失败，可以自己看 `WaitToWriteAsync` 再决定，不要换成丢弃模式还以为数据还在。

## 完成和排空

`CompleteAsync` 先拒绝新的 `WriteAsync`，再 `TryComplete` 写端。
已经在通道里的项仍会被 `ReadAllAsync` 读完。
工人在处理函数里的等待也会跑完，因为完成路径不取消处理函数。
`CompleteAsync` 等到所有工人退出。
第二次调用等到同一次完成，不重新启动工人。
`DisposeAsync` 就是这次完成。
完成之后的写入抛 `InvalidOperationException`。

处理函数抛出的异常让对应工人失败，`CompleteAsync` 把这个异常传出来。
那一项不会被自动再送一次。
别的已在通道里的项仍可能被其他工人读走。
合同不是「失败则回滚」，合同是「成功写入的项至少被交给处理函数一次，正常完成时恰好一次」。
测试用并发字典数一百个键，每个键的次数是 1。
四个生产者同时写，四个工人同时读。
没有 `Thread.Sleep`。

写端完成后，`ReadAllAsync` 在读空时结束，不抛。
这和取消不同。
取消令牌会让读取以 `OperationCanceledException` 停止，通道里可能还留着项。
优雅关闭用完成写端，不用取消读者。
取消留给「调用者不再等待这一次写入」。

## ValueTask 再次出现

`WriteAsync` 和 `WaitToWriteAsync` 返回 `ValueTask`。
通道满时，返回的是池化的未完成操作。
示例里第二次查询已经被消费的 `WaitToWriteAsync`：

```text
channel-again=The result of the operation was already consumed and may not be used again.
```

管道的调用者应当 `await WriteAsync` 一次。
测试为了看 `IsCompleted`，把实例留在局部变量里，这是故意的，而且只读一次状态、再 `await` 一次。
读完再查状态，就是上面那句异常。
不要在业务代码里把同一次写入的 `ValueTask` 传给两处。

## 读者数量是提示，不是检查

管道在只有一个工人时把 `SingleReader` 设为 true。
这是给通道的优化提示：内部可以少做一些同步。
它不会在第二个读者出现时抛异常。
我们启动的读者数和这个标志一致。
多个工人时标志是 false，每个工人一个 `ReadAllAsync`。
不要在外面再对同一个 `Reader` 开一个循环。
两个读者会把项分走，处理次数仍然是一次，但你的「这个工人负责这一段」的假设会碎掉。

`TryWrite` 在满的时候返回 false，不等待。
导入不用它。
返回 false 的项没有被接受，调用者必须自己决定重试或失败。
`WriteAsync` 把这个决定变成等待，容量就是压力的边界。
`WaitToWriteAsync` 适合「先看有没有空位，再做昂贵的准备」。
看过之后的 `ValueTask` 仍然只能消费一次。
示例是先看状态，`await` 一次，再看就抛。
准备数据应当发生在你确定要写、并且还没把 `ValueTask` 用掉的时候。

写端 `TryComplete` 可以带一个异常。
管道的正常关闭不带异常。
处理函数的异常留在工人任务上，由 `WhenAll` 抛出。
不要既让工人失败，又把同一个异常完成到写端上，调用者会看到两次。

## 常见错误

- 用无界通道接外部输入。生产者不睡觉时，进程的内存就是上限。
- 把容量理解成「同时处理的工人数」。工人已经取走的项不占容量。真正在等的是容量之外的那一次写入。
- 关闭时取消读者。通道里剩下的项被丢掉，而调用者以为 `WriteAsync` 成功就一定会被处理。
- 选择 `DropOldest` 还把管道叫成可靠导入。丢弃模式的合同是丢数据。
- 完成之后继续写，把 `InvalidOperationException` 吞掉并计成成功。
- 在处理函数里再 `await` 同一次 `WriteAsync` 的 `ValueTask`。它已经被消费了。

## 可运行的例子

示例打印通道那一行，证明未完成的通道 `ValueTask` 不能看第二次。
背压和「恰好一次」在 [`PipelineTests`](../tests/PipelineTests.cs)。
第三项在工人放开之前完不成，放开之后一百个并发写入的每一个键都是 1。
这两件事都不靠时钟。

## 检查点

1. 容量是 1、工人正堵在处理函数里时，为什么第二次写入还能完成？
2. `CompleteAsync` 怎样保证已经接受的项还会被处理？
3. 为什么关闭不用取消令牌去停读者？
4. `DropOldest` 不适合导入的原因是什么？
5. 通道的 `ValueTask` 第二次查询会怎样？

<details>
<summary>答案</summary>

1. 工人取走第一项之后，那一项不再占用通道槽。容量里的那一个槽可以放下第二项。第三项才等待。
2. 它完成写端，但不取消处理。`ReadAllAsync` 会把缓冲区读空，`CompleteAsync` 等到工人退出。
3. 取消会停掉读取，缓冲里的项可能留下来不被处理。优雅关闭要排空，不是放弃。
4. 它在满的时候丢掉旧项。导入的合同是接受了就要处理。
5. 抛出 `InvalidOperationException`，消息是结果已经被消费、不能再用。

</details>
