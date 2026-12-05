# 检查点

放置、代、释放和测量是四件不同的事。
下面每条都对应一次在 SDK 11.0.100 上跑过的观察，或一个测试锁住的合同。

1. 装箱的 `int` 是第 0 代的堆对象。
   局部 `int` 可以只在寄存器里。
   `Span<T>` 不能逃到堆上，所以它能指向栈。
2. `byte[84975]` 不在大对象堆上，`byte[84976]` 出生就是第 2 代。
   `string` 的分界是 42,485 和 42,486 个字符。
   安静进程里小的一侧是 0。
   这次分配若触发了回收，它可能在你读取之前变成 1。
   阈值看对象大小，数组头算在里面。
   `GetGeneration` 对大对象返回 2。
3. `GenerationInfo` 有 5 个槽：0、1、2、大对象堆、固定对象堆。
   64 字节的普通数组是第 0 代。
   同样长度的固定数组是第 2 代，因为它在固定对象堆上。
   测试不锁定 `IsServerGC`。
4. `using` 在抛异常时仍然 `Dispose`。
   `Dispose` 可以再调用，第二次不做工作。
   未密封类型调用 `SuppressFinalize`。
   终结器的时机不是合同。
   `await using` 走 `DisposeAsync`，同样只计一次。
5. `TrimAscii` 返回切片。
   栈上的 span 求和，预热后的分配是 0。
   `Memory<T>` 能进状态机。
   从它取出的 `Span<T>` 不能存进字段。
6. `stackalloc` 的长度在练习里不超过 128。
   不受信任的长度会打穿栈，而不是抛一个可靠的托管异常。
   不要在循环里 `stackalloc`。
7. `ArrayPool.Shared` 不会在重复 `Return` 时抛。
   `PooledBuffer` 自己记住已经归还，第二次 `Dispose` 抛 `InvalidOperationException`。
   增长时归还旧数组并清空。
8. 插值会分配。
   `TryFormat` 进栈缓冲区不分配。
   `LineParser` 对同一行解析 200 次，分配差是 0。
   基准比较的是这条路径和 `Split`，CI 不跑基准。
9. 顺序布局下，`byte, long, byte` 是 24 字节，`long, byte, byte` 是 16，`Pack = 1` 是 10。
   `in` 参数上的字段读取在 IL 里是 `ldfld`。
10. 分配差要在预热之后读。
    它回答「这个线程有没有新分配」，不回答「停顿有多长」。

弱引用那一题在强制回收之后，键的 `WeakReference` 必须失效。
`ConditionalWeakTable` 不会把键留活。
值如果反过来引用键，键就还在，那是你的对象图，不是表的合同。

练习从 [Heaps](../../../exercises/ch04/Heaps.cs) 到 [ReportText](../../../exercises/ch04/ReportText.cs)。
示例是 [`MemoryDemo`](../examples/MemoryDemo/Program.cs)。
它以 `MemoryDemo: ok` 结束，并打印当前进程的 GC 模式。
失败时退出码是 1。
