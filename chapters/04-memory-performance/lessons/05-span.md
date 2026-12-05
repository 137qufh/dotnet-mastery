# Span、ReadOnlySpan、Memory

`Span<T>` 是一段已经存在的内存：起点和长度。
它不拥有这块内存，也不复制元素。
`ReadOnlySpan<T>` 是同一件事，只是不能写入。
数组、字符串和栈缓冲区都能变成 span。

## 切片不是新数组

[`Spans.TrimAscii`](../../../exercises/ch04/Spans.cs) 只移动起点和终点。
`"  ab\t"` 切出 `"ab"`。
没有 `ToString`，就没有新的字符串。
[`EqualsOrdinal`](../../../exercises/ch04/Spans.cs) 按序数比较两段字符。
空和空相等。
[`IndexOf`](../../../exercises/ch04/Spans.cs) 对 `"a,b"` 找逗号，下标是 1。
找不到是 -1。

[`Spans.Sum`](../../../exercises/ch04/Spans.cs) 对 `stackalloc` 出来的三个整数求和。
预热之后，再求一次，`GC.GetAllocatedBytesForCurrentThread` 的差是 0。
同一方法对 `int.MaxValue` 和 1 使用 `checked`，抛 `OverflowException`。
空 span 的和是 0。

## Memory 可以进堆

`Memory<T>` 和 `ReadOnlyMemory<T>` 不是 `ref struct`。
它们可以放进类，可以跨 `await`。
代价是它们只能包住堆上的内存，通常是数组或 `MemoryManager`。
要用下标循环时，在同步方法里取 `.Span`。
不要把 `.Span` 存进字段。
那又回到 `ref struct` 不能逃逸的规则。

`ref struct` 不能实现接口，不能装箱，不能放进 `yield` 后面还用。
这些限制不是风格。
它们是「这块内存可能在栈上」的证明。
把 span 交给一个接受 `IEnumerable<T>` 的方法，编译器会拒绝，因为那会要求装箱或把元素复制进堆。
需要堆上的序列时，在边界上 `ToArray`，并且承认这次分配。

## 和字符串 API 的边界

很多旧 API 只接受 `string`。
在边界上分配一次字符串是合理的。
循环里面每次 `ToString` 再 `Substring`，分配的是循环次数。
报表的热路径留在 span 上，只在要把标题交给字典或界面时才分配。
[`ReportText`](../../../exercises/ch04/ReportText.cs) 按这个形状写：解析不产生字符串，比较标签用的是 span。

## 检查点

1. `TrimAscii` 为什么不调用 `ToString`？
2. 对栈上的 span 求和，预热后的分配差是多少？
3. `Memory<T>` 为什么可以跨 `await`，`Span<T>` 不行？
4. 什么时候应该在边界上 `ToArray`？

<details>
<summary>答案</summary>

1. `ToString` 会分配新字符串。切片只是另一对起点和长度。
2. 0。示例和测试都断言了这一点。
3. `Memory<T>` 指向堆上的内存，可以放进状态机。`Span<T>` 可能指向栈，不能活过当前栈帧。
4. 调用方需要一份与源无关、可以放进堆的序列时。那一次分配要写在合同里。

</details>

练习：[Spans](../../../exercises/ch04/Spans.cs)。
