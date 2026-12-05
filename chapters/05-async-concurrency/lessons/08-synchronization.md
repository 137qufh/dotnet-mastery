# 锁、原子操作和内存模型

多个线程读写同一块内存时，你要的保证有三种，不要混用。
互斥：这段代码同时只有一个线程在跑。
原子：这一次读或写不会被撕成两半。
可见性：一个线程写下的值，另一个线程之后能看见。
`lock` 三种都给。
`Interlocked` 给整数的原子更新。
`volatile` 只解决可见性和顺序，不让 `count++` 变成原子的。

## Lock 和 Monitor

`System.Threading.Lock` 是 .NET 9 加上的锁类型。
C# 的 `lock` 语句如果括号里是 `Lock`，用的就是它的 `EnterScope`，而不是 `Monitor`。
[`LockedCounter`](../../../exercises/ch05/LockedCounter.cs) 把加法和读取都放进 `lock`。
八个任务各加 200 次，结果是 1600。
没有锁的 `count++` 会丢更新，因为读和写之间别人能插进来。
`checked` 让 `int.MaxValue` 再加 1 抛 `OverflowException`，而不是绕回负数。
锁的范围要短。
等待 I/O、`await`、调用未知代码，都不该留在锁里。
`lock` 也不能跨 `await`：编译器不允许，运行时也没有「异步锁」的那种语句。
需要跨等待的名额，用 `SemaphoreSlim.WaitAsync`，[`BoundedWorkers`](../../../exercises/ch05/BoundedWorkers.cs) 就是这样。

`Monitor` 仍然是 `lock` 在普通对象上的实现。
`Pulse` / `Wait` 可以做条件变量。
新代码优先 `Lock`，除非你需要 `Monitor` 的脉冲。
不要锁字符串、`this` 或一个调用者也能看到的对象。
别人锁同一个引用，两段不相干的代码会串在一起，或者死锁。
锁是私有字段。

## Interlocked 和 volatile

[`Atomics.Add`](../../../exercises/ch05/Atomics.cs) 是 `Interlocked.Add`。
它返回加完之后的值。
八个任务各加 250 次，位置上的数是 2000。
`CompareThenSwap` 是 `CompareExchange`：当前值等于预期才换成新值，并返回看到的旧值。
预期不符时位置不变。
这是无锁栈和标志位的基础操作。
它仍然只保护这一个整数。
「先看 A 再写 B」两个字段，单次 `Interlocked` 不够。

[`Publication`](../../../exercises/ch05/Publication.cs) 先写 `_value`，再写 `volatile` 的 `_published`。
读者先看标志。
标志还是 0，`TryRead` 返回 false。
标志是 1，再读 `_value`。
`volatile` 写不会和前面的普通写换顺序，所以读者不会看见「已发布」却读到旧的值。
测试在发布 8 的同时开四个读者，每一个成功的读取都必须是 8。
这不是一次完整的内存模型证明。
x86 本身就比较强。
合同是这个发布协议：标志在值之后，读取在标志之后。
`count++` 即使字段是 `volatile` 也不是原子的。
要原子就用 `Interlocked`。

## 读写锁

[`ReadWriteRegistry`](../../../exercises/ch05/ReadWriteRegistry.cs) 用 `ReaderWriterLockSlim`。
多个 `TryGet` 可以同时持有读锁。
`Set` 要写锁，和读、和其他写互斥。
键是序数比较。
`Bug` 和 `bug` 是两个键。
`null` 键抛 `ArgumentNullException`。
释放之后的调用抛 `ObjectDisposedException`。
两次 `Dispose` 是安全的。
二十个任务写入不同的键，`Count` 是 20。
读写锁比单一的 `lock` 更容易用错：可重入模式、升级读锁、在锁里调用外部代码，都会死锁。
读远多于写、而且临界区很短时它才值得。
这一章的计数器用 `Lock` 就够了。
注册表用读写锁，是因为读可以并行，写要独占整张表。

## 屏障不是锁

`volatile` 读写带有排序：它前面的写不会挪到它后面。
这就是发布协议能工作的语言规则。
它不阻止两个线程同时进入同一段代码。
两个线程可以同时看到标志已经是 1，然后同时去改 `_value`。
`Publication` 只发布一次，读者只读。
如果发布会重复写值，就要在写值时也互斥，否则读者可能看到撕开的多字段结构。
一个 `int` 的对齐写在这个运行时上是原子的，所以单个整数不必怕「半个 int」。
两个字段就不是一个原子了。

`Lock.EnterScope` 返回的范围在 `Dispose` 时退出。
`lock` 语句把这件事放进 `try/finally`。
手写 `Enter` 而不 `Dispose`，和忘记 `ExitWriteLock` 一样，后来的线程都进不来。
`Monitor` 的 `Wait` 会暂时放开锁并等待脉冲，被叫醒后重新获得锁。
新代码若只需要互斥，不必上 `Monitor`。
需要「队列里有项时叫醒一个工人」时，优先通道，而不是自己用 `Pulse` 拼一个队列。
通道已经把等待做成异步的。

读写锁的读计数和写标志比一把 `Lock` 更多状态。
在读锁里再要写锁，默认会死锁，因为写者要等读者，而读者就是你。
`ReadWriteRegistry` 的方法要么只进读锁，要么只进写锁，不升级。

## 常见错误

- 用 `volatile` 修饰计数字段，再 `count++`。可见性有了，读改写仍然会丢。
- 在 `lock` 里 `await` 或调用会回到这把锁的代码。等待期间别人进不来，重入则死锁。
- 锁住 `this` 或一个公开的集合。调用者可能锁同一个对象。
- 只把 `Interlocked` 用在其中一个字段上，就认为两个字段的发布是原子的。发布协议要规定顺序，像先值后标志。
- `ReaderWriterLockSlim` 忘记在 `finally` 里退出。一次异常就把后来的所有读者堵死。
- 为两个整数的加法上读写锁。临界区比锁本身还短，`Interlocked` 或一把 `Lock` 更直接。

## 可运行的例子

并发计数不打印在示例里，因为正确的结果是精确的整数，测试比一段日志更硬。
`LockedCounter` 的 1600 和 `Atomics` 的 2000 在两个操作系统上都必须一样。
发布协议的测试要求成功读到的值是 8，不是「有时是 0 有时是 8」。
示例进程把线程池上限收紧的那一段，说明锁和等待如果占住池线程，会变成第 1 课的 `thirdRan=False`。

## 检查点

1. `lock (new Lock())` 和 `Interlocked.Add` 各适合什么？
2. 为什么 `volatile` 的 `count++` 仍会丢更新？
3. `Publication` 为什么先写值、再写标志？
4. 读写锁的 `finally` 在保护什么？
5. 为什么不在锁里等待 I/O？

<details>
<summary>答案</summary>

1. `Lock` 保护一段有多个步骤的代码。`Interlocked.Add` 保护一个整数的读改写，不需要持有锁跨越别的逻辑。
2. `++` 是读、加、写。`volatile` 让每次读写对别人可见，并不把三步合成一步。
3. 这样看见标志的读者不会看见标志之前的旧值。反过来就会发布一个还没写完的值。
4. 异常离开临界区时锁仍然退出。否则这把锁再也不会被拿到。
5. 锁会挡住所有其他线程，等待的时间里他们都不能读。跨等待用 `SemaphoreSlim.WaitAsync`，而且不要占住池线程。

</details>
