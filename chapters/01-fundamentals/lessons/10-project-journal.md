# 本章项目：锻坊日志内核

内存里的工作日志。没有文件，没有网络。第 3 章给它查询，第 5 章给它并发，第 10 章才把它放进数据库。现在的不变量如果是错的，后面每一层都在保存错误。

练习：

- 热身：[`Integers`](../../../exercises/ch01/Integers.cs)、[`Text`](../../../exercises/ch01/Text.cs)、[`Sequences`](../../../exercises/ch01/Sequences.cs)、[`Decisions`](../../../exercises/ch01/Decisions.cs)、[`Guards`](../../../exercises/ch01/Guards.cs)
- 项目：[`JournalEntry`](../../../exercises/ch01/JournalEntry.cs)、[`JournalSummary`](../../../exercises/ch01/JournalSummary.cs)、[`WorkJournal`](../../../exercises/ch01/WorkJournal.cs)、[`LineParser`](../../../exercises/ch01/LineParser.cs)

测试：[`FundamentalsTests.cs`](../tests/FundamentalsTests.cs)、[`JournalTests.cs`](../tests/JournalTests.cs)。

热身的契约在前面各课里。下面是项目的契约。

## 条目

`JournalEntry(DateOnly day, string title, string[] tags)`

- `title` 或 `tags` 为 `null`：`ArgumentNullException`。
- 标题 Trim 之后长度为 0、大于 80，或含 `\n` / `\r`：`ArgumentException`，`ParamName` 是 `title`。80 个字符可以，81 个不行。
- 数组里的某个标签为 `null`：`ArgumentException`（不是 `ArgumentNullException`），`ParamName` 是 `tags`。
- 标签 Trim 之后长度为 0 或大于 20，或含有不是字母、数字、`_`、`-` 的字符：`ArgumentException`。
- 字母和数字用 `char.IsLetter` / `char.IsDigit`，看的是 Unicode 类别。`修复`、`a-b_c`、全角数字 `５` 合法。空格和 `😀` 不合法。
- 同一条目里 Trim 之后按序数比较重复的标签：`ArgumentException`。`a` 和 `A` 不重复。
- 保存的是 Trim 之后的标题和标签。
- `Tags` 每次返回新的数组。两次取出的引用不同。

`Add` 允许标题里出现 `|`。行格式才用 `|` 当分栏，直接调用 `Add` 不受那条文本限制。

## 日志

`new WorkJournal()` 是空的。

`Add` 用条目的构造函数做校验。同一天、Trim 之后序数相同的标题视为重复，抛 `ArgumentException`，消息包含 `already exists`，并且**不**留下半条记录。不同的一天可以同名。调用者之后修改传入的标签数组，不影响已经收下的条目。

`Entries` 按添加顺序返回快照。快照之后再 `Add`，旧列表的数量不变。

`FindByTag`：

- `null` 抛 `ArgumentNullException`。
- Trim 之后为空（`""` 或 `"   "`）抛 `ArgumentException`。
- 查询字符串本身不再 Trim。`" bug "` 匹配不到标签 `bug`。
- 比较是序数、区分大小写。`Bug` 匹配不到 `bug`。
- 命中的条目按添加顺序返回。没有命中时返回空列表，不是 `null`。

`Summarize`：

- 空日志：数量 0，`BusiestDay` 为 `null`，不同标签数 0。
- 最忙的一天是条目最多的那天。数量相同取更早的日期。`2026-11-30` 和 `2026-12-04` 各两条时，结果是 11 月 30 日。某一天变成三条之后，结果换成那一天。
- 不同标签按序数、跨条目去重。`a,b` 和 `b,c` 合计 3 个。`A` 和 `a` 是两个标签。

`JournalSummary` 自己也拒绝「数量是 0 却带着一个最忙日」以及负的计数。

`Rename`（星号）：

- `currentTitle` 为 `null` 抛 `ArgumentNullException`。查找前对它 Trim。找不到抛 `ArgumentException`。
- 新标题走和 `Add` 一样的校验。
- 新标题和自己原来的标题按序数相同：成功，标签和位置都不变。
- 新标题和其他条目在同一天冲突：抛 `ArgumentException`，原标题还在。
- 成功时条目留在原下标，标签不变。

这个类型不是线程安全的。两个调用同时 `Add` 会丢更新。第 5 章再处理共享，现在不要加一把锁来假装已经解决。

## 一行文本

`yyyy-MM-dd|title|tag,tag`，恰好三个 `|` 字段。

- `line` 为 `null`：`ArgumentNullException`。
- 字段数不是 3：`FormatException`。
- 每个字段先 Trim。日期用 `DateOnly.ParseExact`，格式 `yyyy-MM-dd`，文化 `InvariantCulture`。`2026-13-01` 和 `2026-02-31` 是 `FormatException`，不要吞掉再换一种异常。
- 第三个字段 Trim 之后为空：没有标签。`|` 和 `|   ` 都是这种。
- 有逗号时按逗号切开，每一段交给条目构造函数。`a,` 会产生空标签，从而是 `ArgumentException`。`a,a` 是重复标签。
- 标题规则失败同样是 `ArgumentException`，不是 `FormatException`。形状和日期归格式，字段内容归参数。

## 做完的标准

`dotnet test --project chapters/01-fundamentals/tests/Ch01.Tests.csproj` 全部通过，并且你能指出最忙日平局、输入数组被隔离、`throw` 的精确类型这三处分别在防什么。解答在 [`solutions/ch01`](../../../solutions/ch01)。先让测试红着把契约读完，再写。红是测试在工作。
