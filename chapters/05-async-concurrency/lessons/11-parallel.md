# Parallel 和 PLINQ

`Parallel.ForEachAsync` 和 PLINQ 把一个序列拆开，用多个池线程同时做。
它们适合纯计算：每一项不碰共享的可变状态，或者只通过 `Interlocked` 和锁做很短的合并。
它们不适合已经在等 I/O 的请求路径。
并行度会占住池，第 1 课里那个排不进去的第三个工作项会回来。

## ForEachAsync

[`ParallelWork.RunAsync`](../../../exercises/ch05/ParallelWork.cs) 把 `MaxDegreeOfParallelism` 设成调用者给的 `degree`。
`degree` 小于 1 抛 `ArgumentOutOfRangeException`。
八个项、并行度 2 时，测试在第二个项进入后观察：同时进来的是 2，不是 8。
放开闸门之后八个都跑完。
这和 `BoundedWorkers` 的信号量是同一类合同，实现不同。
`ForEachAsync` 自己调度，并且把令牌传进每一项。
令牌在开始前就取消，委托一次也不调用。

[`SumAsync`](../../../exercises/ch05/ParallelWork.cs) 用同一条路径把整数加进 `long`。
累加在锁里，并且 `checked`。
并行的是各项的调度，不是「两个线程同时改同一个 long」而不加保护。
空序列的和是 0。
表驱动测试里，顺序的 `SumAsync`、并行的 `SumAsync` 和 `PlinqSum` 对同一批数字结果相同。
`-2,5` 是 3，`1,2,3` 是 6。
两个 `int.MaxValue` 的和是 `2L * int.MaxValue`。
累加器是 `long`，两个最大的 `int` 装得下，不会抛 `OverflowException`。
上一章的报表分钟用的是同一条理由。

## PLINQ

`PlinqSum` 是 `AsParallel().Aggregate(0L, (sum, value) => checked(sum + value))`。
`AsParallel` 会占用默认的并行度，通常和处理器数量有关。
它不接受我们那个 `degree` 参数。
需要上限时用 `ForEachAsync` 或 `WithDegreeOfParallelism`。
这一章的方法把 PLINQ 留在「结果必须和顺序求和一致」的位置，不把并行度暴露出去。
`null` 抛 `ArgumentNullException`。

PLINQ 的查询是并行执行的。
`Select` 里的副作用会以你想不到的顺序、想不到的重叠发生。
聚合函数必须是纯的。
锁外面的 `sum += value` 会丢更新，和普通的 `count++` 一样。
异常会被包进 `AggregateException`。
`await` 一个 `ForEachAsync` 则更像普通任务：一个异常被重新抛出，其他分区可能还在跑到自己的取消点。

## 什么时候它们有害

请求线程或池线程上再 `Parallel.For`，而循环体里又 `Wait` 一个需要池线程的任务，就是把并行度和第 1 课的上限叠在一起。
示例把工人上限收成 2 之后，第三个项不跑。
`Parallel` 若在那两个被堵住的工人里再排队，新的分区也排不进来。
I/O 并发用 `BoundedWorkers` 或通道的工人数。
那是异步等待，线程可以去做别的项。
CPU 并行用 `ForEachAsync`，并且循环体不要阻塞。

合并很贵时，并行会变慢。
每一项只做一次加法，锁的争用比加法贵。
项本身是一小段真正的计算，合并只在最后发生，并行才赚得回来。
这一章不给纳秒。
第 4 章说过，短跑基准的误差比结论还宽。
这里的合同是结果和并行度，不是某一台机器上的加速比。

## 取消停的是调度，不是已经进去的身体

`ParallelOptions.CancellationToken` 在开始前就取消时，`RunAsync` 的委托不会被调用。
测试把调用次数留在 0。
循环已经跑起来之后取消，尚未开始的项不再调度。
已经进入委托的项要自己看令牌。
委托如果堵在一个不接受令牌的等待上，取消不会把它拽出来。
这和求和循环里主动 `ThrowIfCancellationRequested` 是同一条规则：并行库不杀线程。

`MaxDegreeOfParallelism` 是上限，不是「一定开这么多线程」。
只有两项时，并行度 8 也不会变出八个线程。
测试用八项和度 2，才能观察到上限而不是「项数不够」。
PLINQ 的默认度通常跟处理器数走。
`WithDegreeOfParallelism` 可以收紧它。
`PlinqSum` 没有暴露这个参数，因为它的合同只是和，不是占用多少核。
真要限制 CPU，用 `ForEachAsync` 的 `degree`。

分区会把异常包起来。
一个分区抛出，不代表其他分区已经停干净。
需要「失败就别再做」时，把令牌放进选项，并在捕获后取消。
否则其余分区会把自己的项做完。

`Environment.ProcessorCount` 是 PLINQ 默认度的常见起点，不是你的导入工人数。
导入工人在等下游时不该占满所有核。
`ForEachAsync` 的循环体如果是真正的 CPU 工作，度可以接近核数。
如果循环体里还有 `await` 网络，度应该按在途请求数来定，并且那一次等待必须异步。
把核数直接抄进导入管道的工人数，只会在高峰时把池占满。

## 常见错误

- 在 `ForEachAsync` 的循环体里修改共享的 `List<T>`。列表不是线程安全的，用并发集合或锁。
- 以为 `AsParallel()` 会看你传给 `SumAsync` 的 `degree`。那是另一个方法。
- 并行循环里同步等待。池被分区占满之后，被等的工作没有线程。
- 用并行去「加速」每一项都是网络调用的列表。你要的是异步并发上限，不是更多线程。
- 忽略 `checked`，把溢出当成并行算法的正常回绕。能装进 `long` 的就用 `long`，装不住的要抛。
- 在 PLINQ 的 `Select` 里做有顺序要求的副作用。顺序和重叠都不由你控制。

## 可运行的例子

并行度的「同时只有两个」在 [`ParallelTests`](../tests/ParallelTests.cs)，形状和第 1 课的工人一样，只是闸门由测试控制，不睡眠。
求和的表在 [`TableTests`](../tests/TableTests.cs)：同一种输入，三种算法同一个和。
示例里的 `threads=2` 和 `thirdRan=False` 是这些 API 在被堵住的池上会碰到的环境，不是它们自己的输出。

## 检查点

1. `degree` 为 2 时，测试为什么能在中途断言进入数是 2？
2. 两个 `int.MaxValue` 为什么不抛溢出？
3. PLINQ 的聚合函数为什么必须是纯的？
4. 什么负载不该用 `Parallel`？
5. `ForEachAsync` 和 `BoundedWorkers` 在「不要阻塞」上有什么共同点？

<details>
<summary>答案</summary>

1. 每一项在闸门上等待。第二个进入时放开观察，此时还没有第三项能进来。并行度就是这个上限。
2. 和是 `long`。`2L * int.MaxValue` 装得下。溢出要的是超过 `long` 的累加。
3. 分区会重试、会重叠。有副作用的函数会执行多次，或按你没指定的顺序执行。
4. 每一项都在等 I/O，或者循环体里还同步等待池工作。那会占住线程而不是等待。
5. 两者都从池里取执行名额。循环体或委托若堵在同步等待上，名额就还不回去，池的其余工作排不进来。

</details>
