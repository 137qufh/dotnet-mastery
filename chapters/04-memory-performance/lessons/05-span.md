# Span、引用安全和 Memory

`Span<T>` 是起点加长度。
它不拥有那块内存，也不复制元素。
`ReadOnlySpan<T>` 是同一件事，只是不能写。
数组、字符串、栈缓冲区和 UTF-8 字面量都能变成 span。
它是 `ref struct`：编译器禁止它离开当前栈帧。
这条限制不是风格。
它是「里面那个指针可能指向栈」的证明。

## 切片不分配

`Substring` 返回新字符串。
`Slice` 返回另一对起点和长度。
[`MemoryDemo`](../examples/MemoryDemo/Program.cs) 对一个 32 字符的字符串，在预热之后做了一千次 `Substring(1, 4)` 和一千次 `Slice(1, 4)`。
一次真实输出：

```text
substring-1000=32000
slice-1000=0
```

四字符的子串，一次 32 字节，一千次就是 32000。
32 不是 4 个 `char` 的 8 字节。
它是一个字符串对象：对象头、长度，再加上字符和对齐。
切片的差是 0。
这是 `GC.GetAllocatedBytesForCurrentThread` 在循环前后的差，不是估算。

[`Spans.TrimAscii`](../../../exercises/ch04/Spans.cs) 只移动起点和终点。
`"  ab\t"` 切出 `"ab"`，中间没有 `ToString`。
[`EqualsOrdinal`](../../../exercises/ch04/Spans.cs) 按序数比较。
空和空相等。
[`IndexOf`](../../../exercises/ch04/Spans.cs) 在 `"a,b"` 里找逗号，下标是 1，找不到是 -1。
[`Spans.Sum`](../../../exercises/ch04/Spans.cs) 对栈上的三个整数求和，预热后再求一次，分配差是 0。
`int.MaxValue` 加 1 在 `checked` 下抛 `OverflowException`。

## 安全逃逸范围

span 内部是一个 `ref`。
编译器给每个 `ref` 一个安全逃逸范围：它最多能活到哪一层。
指向 `stackalloc` 的 span，范围就是声明它的方法。
返回它，就是让指针活过那块栈内存。
SDK 11.0.100 对下面这个方法的诊断是 CS8352：

```csharp
static Span<int> Bad()
{
    Span<int> s = stackalloc int[4];
    return s;
}
```

```text
error CS8352: Cannot use variable 's' in this context because it may expose
referenced variables outside of their declaration scope
```

返回一个普通局部变量的 `ref` 是另一条规则。
局部变量不是 ref 局部，诊断是 CS8168：

```text
error CS8168: Cannot return local 'x' by reference because it is not a ref local
```

把 span 传进一个原样返回它的方法，再从外层返回，两条一起出现。
`Identity` 的参数默认是 `scoped`：调用方不能假定返回值活得比实参更久。

```csharp
static Span<int> Identity(Span<int> s) => s;

static Span<int> Through()
{
    Span<int> local = stackalloc int[2];
    return Identity(local);
}
```

```text
error CS8352: Cannot use variable 'local' in this context ...
error CS8347: Cannot use a result of 'Program.Identity(Span<int>)' in this context
because it may expose variables referenced by parameter 's' outside of their declaration scope
```

在同一个方法里把 `Identity(local)` 赋给另一个局部 span，可以通过。
失败发生在继续往外返回的时候。
显式写成 `scoped Span<int> s` 再返回这个参数，仍然是 CS8352，变量名显示为 `scoped Span<int> s`。
`scoped` 是在收紧范围，不是在放宽。
`UnscopedRef` 在 `System.Diagnostics.CodeAnalysis` 里。
没有这个 using，编译器报的是 CS0246，根本还没到逃逸规则。

`ref struct` 可以包含 `ref` 字段。
字段指向调用方的局部变量时，这个值本身也不能逃出那个变量的范围。
在方法内部 `new Holder(ref x)` 并读取 `holder.Value` 可以编译。
把 `Holder` 返回出去：

```text
error CS8168: Cannot return local 'x' by reference because it is not a ref local
error CS8347: Cannot use a result of 'Holder.Holder(ref int)' in this context
because it may expose variables referenced by parameter 'value' outside of their declaration scope
```

`ref struct` 不能实现接口，也不能装箱。
把 span 交给 `IEnumerable<T>` 会被拒绝，因为那要求装箱或把元素复制到堆上。
需要一份与源无关的堆上序列时，在边界上 `ToArray`，并且承认这一次分配。

## Memory、MemoryMarshal 和列表的 span

`Memory<T>` 和 `ReadOnlyMemory<T>` 不是 `ref struct`。
它们可以放进类，可以跨 `await`。
代价是它们只能包住堆上的内存，通常是数组或 `MemoryManager<T>`。
同步代码里用 `.Span` 做下标循环。
不要把 `.Span` 存进字段。
那又回到不能逃逸的规则。

`MemoryMarshal` 是在已经拿到的 span 上重新解释字节，而不是分配。
`MemoryMarshal.AsBytes` 把 `Span<int>` 看成 `Span<byte>`，三个 `int` 是 12 字节，不复制。
它不检查你之后会不会按错误的类型写回去。
`MemoryMarshal.CreateSpan(ref field, length)` 从某个字段开始切一段，长度由你负责。
长度超过对象，读到的就是别的内存。

`CollectionsMarshal.AsSpan` 把 `List<T>` 当前的内部数组切出来，没有复制。
写入 span 会改列表里的元素。
列表一旦增长，内部数组换成新的，旧 span 仍指向旧数组。
[`SpanTests`](../tests/SpanTests.cs) 和示例都做了这件事。
容量 4 的列表放入 1、2、3，span 把下标 0 改成 9，列表跟着变成 9。
再 `Add` 八次，容量涨到 16，元素被复制到新数组。
旧 span 的长度仍是 3。
把旧 span 的下标 0 写成 77，列表的下标 0 还是 9。
示例打印：

```text
stale-span list0=9 span0=77 spanLen=3
```

这不是未定义行为的演示而已。
这是 API 的合同：span 的有效期到下一次可能更换内部数组的操作之前。
`Add`、`Insert`、`RemoveAt` 都算。
拿到 span 之后只读、只写元素，不要改列表的结构。

## UTF-8 字面量

`"abc"u8` 的类型是 `ReadOnlySpan<byte>`。
它指向程序集里的字节，不分配字符串，也不分配数组。
示例打印：

```text
utf8=97,98,99
```

长度是 3，三个字节是 `a`、`b`、`c` 的 ASCII。
`"hello"u8` 的分配差是 0。
把它赋给 `byte[]` 会复制一份到堆上。
协议解析要的是 span，就把字面量留在 span 上，不要为了调用一个只接受 `byte[]` 的旧 API 而在循环里物化它。
在边界上物化一次，写在合同里。

## 常见错误

- 返回 `stackalloc` 的 span。CS8352 就是这条。用数组或池，让内存活在堆上。
- 把 `Identity` 这样的方法当成可以把 span 传出去的通道。返回点上是 CS8347 加 CS8352。
- 在 `CollectionsMarshal.AsSpan` 之后 `Add`。上面的 9 和 77 就是结果：列表和 span 不再是同一块内存。
- 在循环里 `ToString()` 再 `Substring`。一千次就是 32000 字节。切片是 0。
- 把 `Span<T>` 存进类的字段，或让它跨 `await`。用 `Memory<T>`，在同步段里再取 `.Span`。
- 用 `MemoryMarshal` 把一段 span 解释成更长的类型，长度不够一个元素时读到相邻内存。

## 可运行的例子

`dotnet run --project chapters/04-memory-performance/examples/MemoryDemo` 会打印上面的三行：`substring-1000`、`slice-1000`、`utf8`、`stale-span`。
CS8352、CS8168、CS8347 来自同一个 SDK 上一个故意不能通过编译的文件，原文已经引在上面。
那个文件不在仓库里，因为它不能编译，示例和测试必须能编译。

## 检查点

1. 一千次四字符 `Substring` 为什么是 32000 字节？
2. 返回 `stackalloc` span 的错误号是什么，它在保护什么？
3. `Identity` 再返回，为什么同时有 CS8352 和 CS8347？
4. 列表增长之后，为什么 `list[0]` 仍是 9，而 span 的下标 0 是 77？
5. `"abc"u8` 的类型和三个字节是什么？

<details>
<summary>答案</summary>

1. 每次分配一个 32 字节的字符串对象。32000 / 1000 = 32。切片不分配。
2. CS8352。span 指向的栈内存会随方法返回消失，返回值会变成悬空指针。
3. CS8352 拒绝使用局部变量 `local`，因为它的范围盖不住返回值。CS8347 拒绝使用 `Identity` 的结果，因为参数 `s` 引用的变量会因此活得更久。参数默认是 `scoped` 的。
4. `Add` 换了内部数组，列表的元素在新数组里，旧 span 仍写着旧数组。span 的长度停在调用 `AsSpan` 时的 3。
5. `ReadOnlySpan<byte>`，字节是 97、98、99。

</details>

下一课把 span 的来源换成 `stackalloc`，并说明为什么报表解析把缓冲区放在循环外面。
