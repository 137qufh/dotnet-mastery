# 本章项目：用 Span 读报表

第 3 章的报表用 `string` 和 LINQ。
那些查询会在每一行上分配。
这一章把同一份文本留在 `ReadOnlySpan<char>` 上，直到真的需要一个字符串为止。

## 行的形状

[`LineParser.TryParse`](../../../exercises/ch04/LineParser.cs) 读三个字段：标题、标签、分钟。
未加引号的字段会去掉两端的空格和制表符。
字段可以用双引号包起来。
引号里的逗号是标题的一部分，`""` 是一个引号字符。
分钟是非负的十进制整数，没有符号。
超出 `int` 的数字、空字段、未闭合的引号、多余的字段，都返回 false。
解析把字符写进调用方给的 span。
目标太短也返回 false，并且不把这次失败伪装成一个更短的成功。

`"fix parser,bug,12"` 的标题是 `fix parser`，标签是 `bug`，分钟是 12。
`"\"a,b\",bug,3"` 的标题是 `a,b`。
`"\"a\"\"b\",t,1"` 的标题是 `a"b`。
对同一行解析 200 次，预热之后的分配差是 0。

## 整篇文档

[`ReportText.SumForTag`](../../../exercises/ch04/ReportText.cs) 按 `\n` 和 `\r\n` 切行，不分配字符串数组。
空行跳过。
解析失败的行抛 `FormatException`。
标签按序数比较。
`Bug` 不等于 `bug`。
分钟加进 `long`。
两行都是 `int.MaxValue` 时，和是 `2 * int.MaxValue`，不会先在 `int` 里溢出。
空文档是 0。
空标签抛 `ArgumentException`。

两个缓冲区在循环外 `stackalloc`。
CA2014 禁止在循环里 `stackalloc`。
上一行的字符在比较完标签之后就不再需要，下一次解析可以覆盖它们。

一份两行、每行分钟为 1 和 2 的文档，求和 100 次，总和是 300，分配差是 0。
这是热路径的合同：过滤和求和不再为每一行制造字符串。

## 星号还要求的两件东西

[`PooledBuffer`](../../../exercises/ch04/PooledBuffer.cs) 是数组池上的可增长写入器。
增长时归还旧数组并清空。
`Dispose` 只归还一次。
[`WeakCache`](../../../exercises/ch04/WeakCache.cs) 用 `ConditionalWeakTable`。
键还在时能取到值。
测试把键留在一个不会内联的方法里，只把 `WeakReference` 交出来，然后强制回收。
回收之后键必须不在。
表不能把键留活。

基准在 [`benchmarks/ch04`](../../../benchmarks/ch04/ParseBench.cs)。
它对照 `Split` 和 `TryParse`。
CI 不跑它。
正确性在这一章的测试里。

## 热身，按课

| 课 | 练习 |
| --- | --- |
| 放置和代 | [Heaps](../../../exercises/ch04/Heaps.cs) |
| GC 模式 | [GcModes](../../../exercises/ch04/GcModes.cs) |
| 释放 | [Resources](../../../exercises/ch04/Resources.cs) |
| Span | [Spans](../../../exercises/ch04/Spans.cs) |
| stackalloc | [StackAlloc](../../../exercises/ch04/StackAlloc.cs) |
| 池 | [PooledBuffer](../../../exercises/ch04/PooledBuffer.cs) |
| 字符串 | [TextFormat](../../../exercises/ch04/TextFormat.cs) |
| 布局 | [Layouts](../../../exercises/ch04/Layouts.cs) |
| 测量 | [benchmarks/ch04](../../../benchmarks/ch04/ParseBench.cs) |
| 行解析 | [LineParser](../../../exercises/ch04/LineParser.cs) |
| 弱缓存 | [WeakCache](../../../exercises/ch04/WeakCache.cs) |
| 报表 | [ReportText](../../../exercises/ch04/ReportText.cs) |
