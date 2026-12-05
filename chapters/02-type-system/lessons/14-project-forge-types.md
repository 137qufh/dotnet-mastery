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
| 复制和 ref struct | [Copies](../../../exercises/ch02/Copies.cs)、[StructDrills](../../../exercises/ch02/StructDrills.cs)、[SpanSums](../../../exercises/ch02/SpanSums.cs) |
| 装箱 | [Boxes](../../../exercises/ch02/Boxes.cs) |
| 虚调用和隐藏 | [Dispatch](../../../exercises/ch02/Dispatch.cs)、[Rectangle](../../../exercises/ch02/Shapes.cs) |
| 接口、默认实现、变体 | [Contracts](../../../exercises/ch02/Contracts.cs) |
| 记录 | [RecordDrills](../../../exercises/ch02/RecordDrills.cs)、[Money](../../../exercises/ch02/Money.cs) |
| 泛型 | [GenericDrills](../../../exercises/ch02/GenericDrills.cs)、[Generics](../../../exercises/ch02/Generics.cs) |
| 可空 | [NullAnnotations](../../../exercises/ch02/NullAnnotations.cs)、[NullFlow](../../../exercises/ch02/NullFlow.cs) |
| 模式 | [PatternDrills](../../../exercises/ch02/PatternDrills.cs)、[Matchers](../../../exercises/ch02/Matchers.cs) |
| 标志 | [AccessRights](../../../exercises/ch02/Permissions.cs) |
| 相等 | [Quantity](../../../exercises/ch02/Quantity.cs)、[Label](../../../exercises/ch02/Label.cs) |
| 运算符 | [Percent](../../../exercises/ch02/Percent.cs)、[Meters](../../../exercises/ch02/Meters.cs) |
| 联合 | [Signals](../../../exercises/ch02/Signals.cs)、[Outcomes](../../../exercises/ch02/Outcomes.cs) |

## 星号

三题都要把这一章的合同写完，而不是只让一组测试变绿。

**泛型统计。
** [`NumberStats`](../../../exercises/ch02/NumberStats.cs) 在 `INumber<T>` 上做 `Sum`、`Min`、`Max`、`MeanTruncating`、`Median`、`PopulationVariance`。
同一份循环服务 `int`、`long`、`decimal`、`double`。
加法和差值的平方放在 `checked` 里，装不下就抛 `OverflowException`。
`MeanTruncating` 和偶数中位数都是 `T` 自己的除法：`[1, 2, 4]` 的平均是 2，`[-5, -2]` 是 -3，`1m` 和 `2m` 的平均是 1.5。
`double` 的 `[0.1, 0.2]` 不是 0.15。
总体方差除以 `n`，不是 `n - 1`。
`[1, 2, 3]` 的 `int` 方差是 0，`decimal` 方差是 `2/3`。
中位数先复制再排序，不改调用者的数组。
空数组抛 `ArgumentException`。
`null` 抛 `ArgumentNullException`。
`Min` 不能从 `T.Zero` 起步。

**零装箱的值对象。
** [`Quantity`](../../../exercises/ch02/Quantity.cs) 和 [`Label`](../../../exercises/ch02/Label.cs) 是只读结构体。
构造时 Trim，空白和 null 拒绝。
相等和哈希用 `Ordinal`。
`Quantity` 先比单位，再比数量，这不是单位换算。
`==`、`!=`、`<`、`>`、`Equals(T)`、`Equals(object)`、`GetHashCode`、`CompareTo` 必须一致：相等当且仅当比较结果是 0，相等则哈希相同。
字典能用 Trim 之后的另一份取回。
预热之后，`EqualityComparer<T>.Default` 和 `Comparer<T>.Default` 的分配少于把值装箱再调用接口。

**穷尽的结果。
** [`Outcomes`](../../../exercises/ch02/Outcomes.cs) 是 `union Outcome<T>(Success<T>, Failure)`。
`Fail` 拒绝 null 和空白消息。
`Map` 和 `Bind` 在失败上不调用函数，并保留原来的消息。
`Match` 只调用对应的那一臂。
`Ensure` 可以把成功变成失败，但已经失败时不改消息、也不调用谓词。
[`Signals`](../../../exercises/ch02/Signals.cs) 用同一个写法覆盖 `union Traffic` 和 `closed` 的开关状态。
`Describe` 不要加默认臂。

多步题把这些合在一起：[Checkout](../../../exercises/ch02/Checkout.cs) 按货币合计，[Quotes](../../../exercises/ch02/Quotes.cs) 用数量和百分比计价，[AccessPolicy](../../../exercises/ch02/AccessPolicy.cs) 在条目合法之后还要求 `Write`。
空白标题仍然是 `blank-title`，不会被缺权限盖掉。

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
