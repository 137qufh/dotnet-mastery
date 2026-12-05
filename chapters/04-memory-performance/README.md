# 04 内存、GC 与性能

状态：**已完成**。

这一章测量对象放在哪一代、什么时候该 `Dispose`、以及怎样在不分配的前提下解析一行报表。
基准项目在 [`benchmarks/ch04`](../../benchmarks/ch04/Program.cs)，不在解决方案里，CI 不跑它。

示例 [`MemoryDemo`](examples/MemoryDemo/Program.cs) 断言大对象分界、固定数组的代、插值和 `TryFormat` 的分配差、结构体布局、`in` 参数的 `ldfld`，以及强制回收之后的弱引用。
它以 `MemoryDemo: ok` 结束，并打印当前进程的 GC 模式。
失败时退出码是 1。

## 阅读顺序

1. [谁决定它在栈上还是堆上](lessons/01-placement.md)
2. [代和大对象堆](lessons/02-generations.md)
3. [固定对象堆，以及两种 GC](lessons/03-gc-modes.md)
4. [Dispose，而不是终结器](lessons/04-dispose.md)
5. [Span、ReadOnlySpan、Memory](lessons/05-span.md)
6. [stackalloc](lessons/06-stackalloc.md)
7. [ArrayPool 和自己的缓冲区](lessons/07-pools.md)
8. [字符串分配](lessons/08-strings.md)
9. [字段布局和 in](lessons/09-layout.md)
10. [怎么读一次测量](lessons/10-measuring.md)
11. [检查点](lessons/11-checkpoint.md)
12. [项目：用 Span 读报表](lessons/12-project-span.md)

## 动手

```bash
dotnet run --project chapters/04-memory-performance/examples/MemoryDemo
dotnet test --project chapters/04-memory-performance/tests/Ch04.Tests.csproj
dotnet run -c Release --project benchmarks/ch04 -- --run
```

第三条才跑基准。前两条是日常检查。
练习在 [`exercises/ch04`](../../exercises/ch04)，解答在 [`solutions/ch04`](../../solutions/ch04)。

## 交给锻坊的一层

报表文本按 span 解析。
标签过滤和分钟求和不再为每一行分配字符串。
`Split` 留在基准里当对照，不留在热路径上。
