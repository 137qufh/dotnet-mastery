# 字段顺序、填充和 in

结构体的大小不是字段大小之和。
运行时按对齐规则在字段之间和末尾补空字节。
补齐让 CPU 按对齐地址读 `long`。
代价是同样三个字段，换个顺序，体积可以差一倍。
热路径上的结构体数组，体积就是每次加载的字节数。

## 这次量到的三种布局

`Marshal.SizeOf` 和 `Unsafe.SizeOf` 在 SDK 11.0.100 上给出同一组数：

```text
split 24 24
grouped 16 16
packed 10 10
padded 128 128
```

`Split` 是 `[StructLayout(LayoutKind.Sequential)]`，字段顺序 `byte`、`long`、`byte`。
`byte` 后面要补到 8 字节对齐才能放 `long`，末尾再补齐，结果是 24。
`Grouped` 把 `long` 放在前面，两个 `byte` 共享后面的空间，结果是 16。
`Packed` 同样是 `byte`、`long`、`byte`，但 `Pack = 1`，不允许插入填充，结果是 10，也就是 1+8+1。

没有 `StructLayout` 的托管结构体，这次 `Marshal.SizeOf` 对 `byte, long, byte` 同样是 24。
不要写成「运行时会为了省空间重新排列字段」。
这一次它没有。
字段顺序是你写下来的顺序。
要省空间，自己把宽字段放在前面，然后用 `Unsafe.SizeOf` 确认。

[`Layouts`](../../../exercises/ch04/Layouts.cs) 把这三个大小做成方法：`SizeOfSplit` 是 24，`SizeOfGrouped` 是 16，`SizeOfPacked` 是 10。
字段是公开的，因为顺序本身就是被测量的东西。
分析器会提醒公开字段，文件里用 pragma 把这条关掉。
这不是业务类型的写法。
业务类型仍然用属性。

`Pack = 1` 让结构体可以出现在需要紧凑二进制的边界上。
托管代码里按字段读写仍然正确，只是 CPU 可能要做未对齐访问。
不要为了「看起来紧」给每个结构体都加 `Pack = 1`。
默认对齐通常更快。
只有线协议或文件格式规定了没有填充时才收紧。

## 伪共享

两个核频繁写相邻的两个计数器时，如果它们落在同一条缓存线里，一个核的写入会使另一个核的缓存失效。
这叫伪共享。
缓存线的常见长度是 64 字节。
把两个 `long` 放在偏移 0 和 64，并把结构体的大小定为 128，它们就落在不同的线上。

```csharp
[StructLayout(LayoutKind.Explicit, Size = 128)]
struct Padded
{
    [FieldOffset(0)] public long A;
    [FieldOffset(64)] public long B;
}
```

`Marshal.SizeOf` 和 `Unsafe.SizeOf` 都是 128。
128 减两个 `long` 的 16 字节，剩下的是你故意留的空位。
这次只量了体积，没有量多核下的失效次数。
体积是布局的合同。
失效次数要在两个线程上跑基准才有意义，而那一次基准的噪声会盖过布局本身。
需要每线程计数器时，用这种显式填充，或者用运行时提供的按缓存线填充的类型，不要靠「两个字段大概不会挨着」。

## in 参数读的是字段，不是整份拷贝

`in` 传入一个只读引用。
方法读一个字段时，JIT 应该发出按地址取字段的指令，而不是先把整个结构体复制到栈上。
[`MemoryDemo`](../examples/MemoryDemo/Program.cs) 里的 `Reads.Second` 标了 `NoInlining`，读取 `in Pair` 的第二个 `long`。
Release 构建的方法体是：

```text
02 7B 02 00 00 04 2A
```

`02` 是 `ldarg.0`，把引用压栈。
`7B` 是 `ldfld`，后面四字节是字段记号。
`2A` 是 `ret`。
这里没有把 16 字节的 `Pair` 拷进一个临时量的 `ldobj`。
示例只断言字节序列里含有 `0x7B`，因为字段记号会随编译变化，操作码不会。
`Layouts.ReadSecond(in Pair)` 做同一件事，测试给 `Pair(4, 9)` 时期望 9，而不是第一个字段 4。

`in` 不是「永远更快」。
方法很大、JIT 没能内联、又对 `in` 参数多次取地址时，编译器有时会复制一份来满足只读语义。
小结构体按值传递的复制本身就很便宜。
`in` 值得用的时候，是结构体明显比一个引用大，而且方法只读少数字段。
对一个 `int` 加 `in`，只是让调用点多一层间接。

`ref readonly` 和 `in` 是同一类只读引用。
区别在调用点：`in` 可以接受右值，编译器会为右值做一个临时量；`ref readonly` 要求调用方明确交出一个只读引用。
临时量的生命周期是这条语句。
不要把指向临时量的引用存起来。
那又是逃逸范围的问题，见 [span](05-span.md)。

## 常见错误

- 用字段大小之和估算结构体数组的内存。`byte, long, byte` 是 24，不是 10。差的那 14 字节会乘以元素个数。
- 以为运行时会自动重排字段。这次没有 `StructLayout` 的同样顺序仍然是 24。顺序要自己排。
- 给所有结构体加 `Pack = 1`。未对齐访问的成本可能超过省下的填充。
- 用 `in` 包一个 `int` 或一个很小的结构体，并指望它更快。先看 IL 里是不是 `ldfld`，再看基准里的分配和均值。
- 把伪共享理解成「两个字段不能放在同一个结构体里」。问题是两条热计数器落在同一条缓存线上。一次只读的数据没有这个成本。

## 可运行的例子

体积的四行输出来自 `Marshal.SizeOf` 和 `Unsafe.SizeOf` 的一次 Release 运行。
示例重复其中三项，并检查 `Reads.Second` 的 IL 含有 `ldfld`。
`dotnet run --project chapters/04-memory-performance/examples/MemoryDemo` 通过时打印 `MemoryDemo: ok`。
[`Layouts`](../../../exercises/ch04/Layouts.cs) 让你把 24、16、10 做成可以测试的方法，并用 `in` 读第二个字段。

## 检查点

1. 为什么 `byte, long, byte` 是 24，而 `long, byte, byte` 是 16？
2. `Pack = 1` 的 10 是怎么来的？
3. `02 7B ... 2A` 为什么说明没有拷贝整个结构体？
4. `padded` 的 128 在避免什么？
5. 这次测量有没有包含伪共享的时间差？

<details>
<summary>答案</summary>

1. `long` 要放在 8 字节边界上。它在中间时，前后都要补。它在开头时，两个 `byte` 可以放在它后面的尾部里。
2. `Pack = 1` 去掉填充。1+8+1=10。`Marshal.SizeOf` 和 `Unsafe.SizeOf` 都是 10。
3. `02` 加载参数引用，`7B` 按这个地址取一个字段，`2A` 返回。序列里没有整份结构体的拷贝。
4. 两个 `long` 相隔 64 字节，结构体占 128 字节，使它们落在不同的缓存线上，减少两个核互相失效。
5. 没有。量到的是体积。时间差需要两个线程的基准，这一课不把没跑过的纳秒写进来。

</details>
