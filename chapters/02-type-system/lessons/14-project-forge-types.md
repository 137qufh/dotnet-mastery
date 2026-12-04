# 本章项目：锻坊的封闭决定

第 1 章的日志内核用异常拒绝坏标题和坏标签。
异常适合程序员错误。
用户输入的空白、超长、重复，是可以展示的结果，不是控制流的意外。
这一章把「接受」和「拒绝」收成一个联合。
调用者必须分支。
漏掉一种结果时，编译器会叫。

## 热身，按课

| 课 | 练习 |
| --- | --- |
| 复制和 ref struct | [StructDrills](../../../exercises/ch02/StructDrills.cs)、[SpanSums](../../../exercises/ch02/SpanSums.cs) |
| 虚调用 | [Rectangle](../../../exercises/ch02/Shapes.cs) |
| 记录 | [Money](../../../exercises/ch02/Money.cs) |
| 泛型和 INumber&lt;T&gt; | [Generics](../../../exercises/ch02/Generics.cs)、[NumberStats](../../../exercises/ch02/NumberStats.cs) |
| 可空 | [NullFlow](../../../exercises/ch02/NullFlow.cs) |
| 模式 | [Matchers](../../../exercises/ch02/Matchers.cs) |
| 标志 | [AccessRights](../../../exercises/ch02/Permissions.cs) |
| 相等 | [Quantity](../../../exercises/ch02/Quantity.cs) |
| 运算符 | [Meters](../../../exercises/ch02/Meters.cs) |
| 联合 | [Outcomes](../../../exercises/ch02/Outcomes.cs) |

## 星号

三题都要把这一章的合同写完，而不是只让一组测试变绿。

**泛型统计。
** [`NumberStats`](../../../exercises/ch02/NumberStats.cs) 在 `INumber<T>` 上做 `Sum`、`Min`、`Max`、`MeanTruncating`。
一份循环同时服务 `int` 和 `double`。
`MeanTruncating` 是 `Sum / T.CreateChecked(length)`。
`[1, 2, 4]` 的平均是 2，不是 2.333。
`[1.0, 2.0, 3.0]` 的平均是 2。
空数组抛 `ArgumentException`。
`null` 抛 `ArgumentNullException`。
`Min` 不能从 `T.Zero` 起步，否则全负数会得到 0。

**零装箱的值对象。
** [`Quantity`](../../../exercises/ch02/Quantity.cs) 是只读结构体。
单位 Trim，空白和 null 在构造时拒绝。
相等看数量和单位，单位用 `Ordinal`。
`kg` 和 `KG` 不相等。
`==`、`!=`、`Equals(Quantity)`、`Equals(object)`、`GetHashCode` 五份必须一致。
哈希用 `HashCode.Combine`。
字典用一份 `10 kg` 当键，另一份 `10 kg` 必须能取回。
预热之后，`EqualityComparer<Quantity>.Default.Equals` 的分配必须少于把值装箱再调用 `Equals(object)`。

**穷尽的结果。
** [`Outcomes`](../../../exercises/ch02/Outcomes.cs) 是 `union Outcome<T>(Success<T>, Failure)`。
`Fail` 拒绝 null 和空白消息。
`TryGet` 在成功时写出值并返回 true，失败时写出 default 并返回 false。
`Describe` 用 switch 表达式，成功是 `ok:` 加值的文本，失败是 `err:` 加消息。
不要加默认臂。
表达式形式在这份 SDK 上已经穷尽。

## 项目：EntryRules

[`EntryRules.Decide`](../../../exercises/ch02/EntryRules.cs) 返回 `EntryDecision`，也就是 `AcceptedEntry` 或 `RejectedEntry`。
`Describe` 把它们印成 `accepted:{title}:{count}` 或 `rejected:{code}`。
个数用不变文化。

null 标题或 null 标签数组抛 `ArgumentNullException`。
这是调用者的合同被破坏。
其余坏输入返回拒绝，代码是：

| 条件 | 代码 |
| --- | --- |
| Trim 后标题为空 | `blank-title` |
| 标题长于 80 | `title-length` |
| 标题含 `\n` 或 `\r` | `title-newline` |
| 没有标签 | `missing-tag` |
| 标签为 null、空白、长于 20，或含有字母、数字、`_`、`-` 以外的字符 | `bad-tag` |
| 两个标签在 Trim 之后按序数相等 | `duplicate-tag` |

80 个字符的标题可以接受。
`A` 和 `a` 是两个标签。
`"bug"` 和 `"修复"` 都合法。
全角数字 `５` 是数字，合法。
`"bad tag"` 因为空格而拒绝。
接受时标题是 Trim 之后的文本，个数是标签数组的长度。
`" fix parser "` 加上那两个标签，描述是 `accepted:fix parser:2`。

标签规则和第 1 章相同：`char.IsLetter` 或 `char.IsDigit`，再加 `_` 和 `-`。
比较用 `Ordinal`。
不要用当前文化，也不要在这里抛异常来代替拒绝码。
后面的章会查询和保存这个决定。
决定的形状如果现在是散落的字符串异常，后面每一层都得再解析一遍。

## 不要混进这一层的东西

不要用 `HasFlag` 检查标签，标签不是位。
不要把标签数组放进 `AcceptedEntry`。
数组的相等是引用相等，两次数组内容相同也会被记录判成不同。
不要为了通过可空警告写 `!`。
标签元素的类型是 `string?`，null 元素是 `bad-tag`，不是异常。
只有数组本身为 null 才抛。
不要在 `Decide` 里格式化文化相关的数字。
个数的文本在 `Describe` 里用 `InvariantCulture`。
第 3 章才把这些决定收成可以查询的集合。
这一章停在「一次输入，一个联合值」。
