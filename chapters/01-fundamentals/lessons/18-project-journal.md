# 本章项目：锻坊日志内核

内存里的工作日志。
没有文件，没有网络。
后面的章会给它查询、并发和数据库。
现在的不变量如果是错的，后面每一层都在保存错误。

## 热身，按课

| 课 | 练习 |
| --- | --- |
| 运算符 | [Operators](../../../exercises/ch01/Operators.cs) |
| 整数 | [Integers](../../../exercises/ch01/Integers.cs)、[CheckedOps](../../../exercises/ch01/CheckedOps.cs) |
| 模式 | [Patterns](../../../exercises/ch01/Patterns.cs) |
| 方法与参数 | [Calls](../../../exercises/ch01/Calls.cs) |
| 字符串与拼接 | [Text](../../../exercises/ch01/Text.cs)、[TextMore](../../../exercises/ch01/TextMore.cs) |
| 数组 | [Sequences](../../../exercises/ch01/Sequences.cs)、[Grids](../../../exercises/ch01/Grids.cs) |
| 类 | [Interval](../../../exercises/ch01/Interval.cs)、[Guards](../../../exercises/ch01/Guards.cs) |

## 星号

三题都是多步的，而且每题卡一种本章专门讲过的失败。

**表达式。
** [`ExpressionEvaluator.TryEvaluate`](../../../exercises/ch01/ExpressionEvaluator.cs) 做 `+ - * /` 和括号，算术是检查过的 `int`。
`2+3*4` 是 14，`(2+3)*4` 是 20，`-7/2` 是 `-3`。
`2147483647+1-1` 失败，因为中间溢出。
`"-2147483648"` 成功，等于 `int.MinValue`。
`"2147483648"`、`"--2147483648"`、除以零、`MinValue / -1` 都失败，`out` 为 0。
`null` 抛 `ArgumentNullException`。
空白可以出现在记号之间。
不要用 `long` 把中间结果救回来。

**不变格式。
** [`InvariantFormat.FormatScaled`](../../../exercises/ch01/InvariantFormat.cs) 把 `scaled / 10^fractionDigits` 印成文本。
`fractionDigits` 是 0 到 8。
小数点是 `.`，分组逗号只在整数部分，负号是 ASCII `-`。
`-5` 配 2 位小数是 `-0.05`。
`long.MinValue` 不能先取反，幅度用 `ulong`。
走当前文化的 `N` 格式不算做完。

**Unicode。
** [`UnicodeText`](../../../exercises/ch01/UnicodeText.cs) 分别数字素和 Rune，并按字素反转。
家庭 ZWJ 序列是 11 个 `char`、7 个 Rune、1 个字素。
反转不能把这个序列拆开。
用 `StringInfo`，不要按 `char` 交换。

## 日志契约

`JournalEntry` 在构造时检查。
标题 Trim 后长度 1 到 80，不能含换行。
标签 Trim 后长度 1 到 20，字符只能是字母、数字、`_`、`-`。
`char.IsLetter` 和 `char.IsDigit` 看 Unicode 类别，所以 `修复`、`a-b_c`、全角数字 `５` 合法，空格和 emoji 不合法。
同一条目里按序数重复的标签拒绝。
`A` 和 `a` 不重复。
`Tags` 每次返回新数组。

`Add` 允许标题里出现 `|`。
行格式才用 `|` 分栏。
同一天、Trim 之后序数相同的标题是重复，消息包含 `already exists`，并且不留下半条记录。
不同的一天可以同名。
调用者之后修改传入的数组，不影响已收下的条目。

`Entries` 是按添加顺序的快照。
`FindByTag` 不 Trim 查询。
`" bug "` 匹配不到 `bug`。
比较区分大小写。
没有命中时返回空列表，不是 `null`。

`Summarize`：空日志的最忙日是 `null`。
数量相同取更早的日期。
不同标签按序数跨条目去重，所以 `A` 和 `a` 算两个。

`Rename`：查找前 Trim 当前标题。
新标题走和 `Add` 一样的校验。
改成自己的原标题算成功。
和其他条目冲突则抛异常，原标题还在。
成功时下标和标签不变。

这个类型不是线程安全的。
不要加锁假装已经解决。

## 一行文本

`yyyy-MM-dd|title|tag,tag`，恰好三个字段。
日期用 `ParseExact` 和不变文化。
`2026-02-31` 是 `FormatException`。
第三个字段 Trim 之后为空表示没有标签。
`a,` 是空标签，`ArgumentException`。
形状和日期归 `FormatException`，字段内容归 `ArgumentException`。

## 做完的标准

```bash
dotnet test --project chapters/01-fundamentals/tests/Ch01.Tests.csproj
```

全部通过，并且你能指出：最忙日的平局、输入数组被隔离、求值器的中间溢出、字素反转，各自在防什么。
解答在 [`solutions/ch01`](../../../solutions/ch01)。
先让测试红着把契约读完。
红是测试在工作。

## 检查点

1. 为什么求值器不能用 `long` 计算再转回 `int`？
2. `FormatScaled` 的分组逗号为什么不能出现在小数部分？
3. 家庭 emoji 反转若按 `char` 做，测试会在哪一个断言上失败？
4. 重复标题的异常为什么必须发生在条目进入数组之前？

<details>
<summary>答案</summary>

1. 那样会把中间溢出抹掉。契约是检查过的 `int`。
2. 分组是整数的可读性习惯。小数部分的长度由 `fractionDigits` 固定，不再分组。
3. 序列被拆开之后，反转结果不再等于「x 在后、整段家庭在前」那种期望。
4. 否则日志里会留下一条调用者认为没有添加成功的记录。测试检查添加失败后数量不变。

</details>
