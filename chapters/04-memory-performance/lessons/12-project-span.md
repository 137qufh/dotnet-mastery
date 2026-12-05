# 本章项目：用 Span 读报表

第 3 章的报表对每一行做 `Split`，再分配标题和标签的字符串。
这一章把同一份文本留在 `ReadOnlySpan<char>` 上，直到调用方真的需要一个字符串。
热路径的合同是：预热之后，解析和求和的分配差是 0。
正确性的合同是：坏行被拒绝，分钟的和用 `long` 装得下。

## 一行的形状

[`LineParser.TryParse`](../../../exercises/ch04/LineParser.cs) 接收原文和两段调用方提供的字符缓冲区。
它写出标题和标签各用了多少字符，并给出分钟。
成功返回 `true`。
下列情况返回 `false`，分钟写 0，两个写入长度也写 0：

- 不是恰好三个字段。
- 有一个字段是空的，包括引号里的空字段 `""`。
- 引号没有闭合。
- 分钟里有非数字、有符号，或者超过 `int`。
- 标题或标签比缓冲区长。

未加引号的字段去掉两端的空格和制表符。
引号内部的空格留下。
`" a b "` 作为标题是中间带空格的那四个字符加上两边的空格，共五个字符位置，两端的空格属于字段。
引号里的逗号属于字段。
`""` 两个引号字符变成一个引号，写进缓冲区，而不是留下反斜杠。
分钟只接受十进制数字，溢出返回 `false`，不抛。

`"fix parser,bug,12"` 的标题是 `fix parser`，标签是 `bug`，分钟是 12。
`"\"a,b\",bug,3"` 的标题是 `a,b`。
`"\"a\"\"b\",t,1"` 的标题是 `a"b`。
对同一行解析 200 次，预热之后 `GC.GetAllocatedBytesForCurrentThread` 的差是 0。
这要求实现里没有 `Substring`、没有 `ToString`、没有按行 `new string`。
把原文做成字符串只是为了方便测试读出来。
解析器自己不分配。

缓冲区由调用方提供，解析器才能用于 `stackalloc`，也能用于数组切片。
解析器如果在内部 `stackalloc` 再返回 span，就是 CS8352，见 [span](05-span.md)。
解析器如果在内部 `new string`，200 次的差就不可能是 0。

## 整篇文档

[`ReportText.SumForTag`](../../../exercises/ch04/ReportText.cs) 自己切行。
分隔符是 `\n` 和 `\r`，所以 `\n`、`\r\n` 和单独的 `\r` 都是换行。
不要 `Split` 成字符串数组。
空行跳过。
解析失败的行抛 `FormatException`，因为整篇文档比单行更应该大声失败。
单行解析器返回 `false`，是为了让调用方决定。
文档求和选定了「坏行是格式错误」。
空文档是 0。
空标签抛 `ArgumentException`。
标签比较是序数比较。
`Bug` 不是 `bug`。
`a,Bug,4` 对标签 `bug` 的和是 0。
`a,bug,4` 的和是 4。
没有换行的单行 `title,bug,6` 仍然算，和是 6。

两个缓冲区在循环外：

```csharp
Span<char> title = stackalloc char[128];
Span<char> tag = stackalloc char[64];
```

CA2014 禁止在循环里 `stackalloc`。
上一行的字符在标签比较完之后就不再需要，下一行覆盖同一块内存。
行比缓冲区长，`TryParse` 返回 `false`，文档方法把它变成 `FormatException`。
不要为了迁就长行把 `stackalloc` 的长度改成输入长度。

分钟加进 `long`，用 `checked`。
两行都是 `int.MaxValue` 时，和是 `2L * int.MaxValue`。
这不会溢出 `long`。
不要写成「两个最大值会抛 `OverflowException`」。
溢出要更多的行，多到超过 `long`。
一份 `"alpha,bug,1\nbeta,bug,2\n"` 求和 100 次，总和是 300，分配差是 0。
过滤和求和不再为每一行制造字符串。

## 另外两件要一起做对的事

[`PooledBuffer`](../../../exercises/ch04/PooledBuffer.cs) 是数组池上的可增长写入器，给「结果要活过方法」的那一侧用。
构造时租一块至少 `minimum` 长的数组。
`Write` 不够就再租、复制、用 `clearArray: true` 归还旧数组。
`Dispose` 只归还一次。
第二次抛 `InvalidOperationException`，因为 [`池`](07-pools.md) 那一课量过：`Shared.Return` 两次并不抛，重复归还会让两个租用者拿到同一块数组。
`Rent(17)` 这次返回 32。
写入长度用 `WrittenLength`，不用 `Capacity`。

[`WeakCache`](../../../exercises/ch04/WeakCache.cs) 用 `ConditionalWeakTable<object, object>`。
键还被别人引用时，`TryGet` 能取到值。
键死了，条目一起走，表本身不把键留活。
测试把创建和 `Set` 放进一个 `NoInlining` 方法，只返回 `WeakReference`。
然后 `GC.Collect(2, Forced, blocking: true, compacting: true)`，等待终结器，再收集一次。
之后弱引用必须失效。
换成 `Dictionary<,>` 会把键留住，测试就是用来抓住这个替换的。
值如果反过来引用键，键还在，那是你的对象图，不是表的合同。
`null` 键和 `null` 值都抛 `ArgumentNullException`。

## 基准只作对照

[`benchmarks/ch04`](../../../benchmarks/ch04/ParseBench.cs) 对照 `Split` 和 `TryParse`。
一次 ShortRun 里，`Split` 每次分配 160 B，均值 39.070 ns，Error 6.8457 ns。
`Span` 没有分配，Ratio 0.22。
Error 太宽，不要把纳秒写进注释当合同。
项目引用 BenchmarkDotNet 0.16.0-preview.2。
0.15.8 在 .NET 11 上不能识别运行时。
基准不在解决方案里。
CI 跑的是测试和示例。

怎么读 Mean、Error 和 Allocated，在 [测量](10-measuring.md)。
这一课只要你知道：热路径选择 span，是因为分配列是 0，而 `Split` 不是。

## 常见错误

- 解析器里为了方便调用 `line.ToString()` 或 `Substring`。功能测试仍能过，200 次的分配差会失败。
- 失败时留下上一次的写入长度。调用方会把半行当成标题。失败必须把两个长度和分钟都写成 0。
- 在循环里 `stackalloc`。分析器会报 CA2014，栈也会随行数增长。
- 用 `int` 累加分钟。两行 `int.MaxValue` 在 `long` 里是合法的和，在 `int` 里会溢出。
- `Dispose` 里无条件 `Return`。第二次释放把同一数组归还两次。
- 用 `Dictionary` 实现弱缓存。强制回收之后键还在，测试失败。这是应有的失败。
- 把基准放进 `examples` 或解决方案。自检会运行示例，CI 会尝试跑基准。两者都不该发生。

## 可运行的例子

```bash
dotnet test --project chapters/04-memory-performance/tests/Ch04.Tests.csproj
dotnet run --project chapters/04-memory-performance/examples/MemoryDemo
```

测试里和这一课直接相关的事实包括：引号和制表符、200 次解析的分配差、100 次求和得到 300 且分配差为 0、`Bug` 不等于 `bug`、两倍 `int.MaxValue`、池的第二次 `Dispose`、弱引用在强制回收后失效。
示例不解析报表。
它检查这一章其余的稳定事实，并以 `MemoryDemo: ok` 结束。
基准另走一条命令，见上一课，CI 不跑。

## 检查点

1. 单行解析失败为什么返回 `false`，而文档求和抛 `FormatException`？
2. 200 次解析的分配差怎样才会变成非 0？
3. 缓冲区为什么在循环外面？
4. 两行 `int.MaxValue` 的和是多少，为什么不抛？
5. 弱缓存的测试为什么把 `Set` 放进 `NoInlining` 方法？

<details>
<summary>答案</summary>

1. 单行解析器把决定权留给调用方。文档求和选定了坏行就是格式错误，空行除外。
2. 实现里出现 `Substring`、`ToString`、`Split` 或按行 `new string`。功能上的标题可能仍然正确。
3. 循环里的 `stackalloc` 会叠加栈占用，CA2014 禁止它。每一行可以复用同一对缓冲区。
4. `2L * int.MaxValue`。累加类型是 `long`，两个 `int` 的最大值装得下。
5. 让键的局部变量不要被调用方的帧留住。方法返回后只剩弱引用，强制回收必须能收走键。内联可能把局部变量的生命周期拉长，测量就不可靠了。

</details>
