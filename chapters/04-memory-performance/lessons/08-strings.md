# 字符串分配

字符串不可变。
每次看起来像修改的操作都是新字符串。
插值 `$"..."` 在普通调用里会分配这个结果。
示例对 `$"v={42}"` 断言分配大于 0，结果是 `v=42`。
它不把某一次测到的字节数写成永恒的合同。
分配器一变，字节数就变。
「有分配」和「没有分配」才是要分开的两件事。

## 写进调用方的缓冲区

`int.TryFormat` 把数字写进 `Span<char>`。
示例在 `stackalloc char[8]` 上格式化 42，预热并不需要，这一次调用的分配差是 0，写出的文本是 `42`。
[`TextFormat.TryWritePair`](../../../exercises/ch04/TextFormat.cs) 用两次 `TryFormat` 和一个冒号，写成 `left:right`。
`-1` 和 `20` 得到 `-1:20`。
`3` 和 `-4` 得到 `3:-4`。
目标连冒号都放不下时返回 false，`written` 是 0。
不写出半截结果再假装成功。

[`TextFormat.Pair`](../../../exercises/ch04/TextFormat.cs) 用 `string.Create` 和不变文化。
它会分配。
测试把 100 次 `TryWritePair` 和 100 次 `Pair` 放在预热之后比较。
`Pair` 的分配必须更多。
数字用不变文化，避免当前文化把负号换成别的字符。

## 哪里该分配

把结果交给字典的键、交给界面、交给另一层只接受 `string` 的 API，分配一次是边界。
在解析每一行时分配，是循环。
[`LineParser.TryParse`](../../../exercises/ch04/LineParser.cs) 把标题和标签写进调用方的 `Span<char>`。
解析本身在预热之后对同一行调用 200 次，分配差是 0。
`string.Split` 做不到这一点：它要分配数组和子字符串。
基准项目 [`benchmarks/ch04`](../../../benchmarks/ch04/ParseBench.cs) 把这两条路放在一起，而且 CI 不跑它。

插值处理程序可以把字面量和格式化写进一块已有的缓冲区。
一旦调用 `ToString`，结果字符串仍然要分配。
想要零分配，就停在 span 上，不要要回 `string`。

## 检查点

1. 为什么课文不把插值的字节数写成断言？
2. `TryFormat` 进 `stackalloc` 的分配差是多少？
3. `TryWritePair` 在空间不够时为什么把 `written` 设为 0？
4. 解析循环里为什么不调用 `Pair` 或 `Split`？

<details>
<summary>答案</summary>

1. 字节数会随运行时变。示例只断言插值分配了，而 `TryFormat` 没有。
2. 0。写进的是栈上的 span。
3. 失败的调用不留下一个看起来像成功的长度。
4. 它们每次都会分配字符串或数组。解析要留在调用方的缓冲区里。

</details>

练习：[TextFormat](../../../exercises/ch04/TextFormat.cs)、[LineParser](../../../exercises/ch04/LineParser.cs)。
