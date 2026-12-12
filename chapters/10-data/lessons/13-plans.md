# 索引、查询计划和批量

`IX_Entries_Owner` 建在 `Owner` 上。对主人的过滤，`EXPLAIN QUERY PLAN` 的 `detail` 列是：

```text
PLAN SEARCH Entries USING INDEX IX_Entries_Owner (Owner=?)
```

对标题的过滤没有索引：

```text
TITLE-PLAN SCAN Entries
```

`detail` 是结果集的第 4 列，读取时下标是 3。前三列是 id、parent、notused。只读第一列会得到一个数字，看起来像计划坏了。`PlanReader` 固定读第 4 列。查询文本是枚举选出来的两条常量，不把调用方的字符串拼进 `EXPLAIN`。

有索引不等于每条过滤都用它。标题上的 `SCAN` 说明优化器没有可用的索引，只能看整张表。日志变大之后，按标题搜索要另建索引，或者改成你已经索引过的列。这一课不猜成本，只读计划文本。SQLite 的 `EXPLAIN QUERY PLAN` 不是 SQL Server 的图形计划，也没有 PostgreSQL 的 `EXPLAIN ANALYZE` 那种实际耗时。

批量在插入这一侧已经测过：三篇日志是 6 条 `INSERT ... RETURNING "Id"`，不是一条多值插入。`ExecuteUpdate` 和 `ExecuteDelete` 才是一条语句覆盖多行。读路径上的批量是拆分查询的第二条，把所有标签一次取回，避免 N+1。三件事不要合成「EF 会自动批量」：

- 插入：这个 SQLite 提供程序一条实体一次往返。
- 集合加载：`AsSplitQuery` 在有父行时是两条，不是 N 条。
- 按条件更新：一条 `UPDATE`，但不更新跟踪器和版本。

SQL Server 的插入批量会把多行放进同一次 RPC。把这里的 6 当成所有数据库的合同，会在换提供程序时测错。合同是这条 SQLite 路径的命令条数。

## 计划文本从哪一列来

`EXPLAIN QUERY PLAN` 返回四列。
SQLite 的文档把它们叫 id、parent、notused、detail。
`SqliteDataReader.GetString(3)` 取的是 detail。
`GetString(0)` 会失败或者拿到不该拿的值，因为第一列是整数。
早先用 `SqlQueryRaw<string>` 去接整行时，映出来的是第一列的数字 `3` 和 `2`。
那不是计划。
`PlanReader` 因此不用 EF 的原始查询去映射字符串，而是自己读阅读器。

主人计划的完整 detail 是 `SEARCH Entries USING INDEX IX_Entries_Owner (Owner=?)`。
问号是参数占位，不是字面量 `ada`。
`EXPLAIN` 的语句本身把 `'ada'` 写进了 SQL，优化器仍打印 `Owner=?`。
这是计划的写法，不是绑定失败。
标题计划是 `SCAN Entries`，同一条语句里没有索引名。
`The_owner_plan_is_not_a_scan` 断言主人计划不含 `SCAN Entries`。
`The_title_plan_does_not_use_the_owner_index` 断言标题计划含 `SCAN Entries` 且不含 `IX_Entries_Owner`。
两条一起，才说明索引被用在它覆盖的那一列上。

未知的枚举值抛 `ArgumentOutOfRangeException`。
方法不接受任意 SQL。
否则调用方可以把第二条语句拼进来。
`EXPLAIN` 虽然通常不改数据，但这一章不把「调用方给的字符串」当成安全的。

插入的 6 条和计划无关。
计划描述的是 `SELECT`。
`INSERT ... RETURNING` 不经过 `EXPLAIN QUERY PLAN` 的这两条断言。
读路径的「批量」是拆分查询：三篇时 2 条命令，而不是 4 条。
写路径的「批量」是 `ExecuteUpdate` 的一条 `UPDATE`。
插入路径没有批量。
三句话对应三组测试，不要用一个数字概括。

PostgreSQL 的 `EXPLAIN` 会输出代价和节点类型，和这四列不一样。
容器测试不跑 `EXPLAIN`。
它只证明序列存在。
计划的合同全部在 SQLite 的 detail 文本上。

## 练习

`PlanReader.Explain` 只接受 `PlanQuery.Owner` 和 `PlanQuery.Title`。
其它值 `ArgumentOutOfRangeException`。
连接必须已经有表和索引。
在 `EnsureCreated` 之前解释，会说没有这张表。
测试先插入再解释，插入同时也保证索引已经建好。
空表也能解释，计划文本一样。
插入是为了和加载课共用一个已经打开的库，不是因为优化器要看行数。
SQLite 的这个计划不随三行还是零行改变那句 `SEARCH` 或 `SCAN`。
不要写成「行数够多才用索引」。
那是另一个引擎上的成本模型，这里没有测。

## 常见错误

- 读 `EXPLAIN` 的第一列，把 `3` 当成计划。
- 给标题过滤断言 `SEARCH`。测到的是 `SCAN Entries`。
- 用索引名判断标题查询。标题计划里没有 `IX_Entries_Owner`。
- 把 6 条插入说成提供程序已经批量了。

索引建在 `EnsureCreated` 或迁移的 `CreateIndex` 里，名字都是 `IX_Entries_Owner`。
两条路径都要有这个名字，否则一种库上 `SEARCH`，另一种库上变成自动生成的名字。
`DataDemo` 用 `EnsureCreated`。
迁移测试用 `Migrate`。
计划测试用的是 `EnsureCreated` 之后的那条连接，所以它看见的是模型上的索引，不是迁移脚本里手写的那句。
两处名字必须一致。
改 fluent 时一起改迁移，否则新环境的计划和测试的计划会分叉。

`Owner=?` 里的问号不是泄漏。
它表示这一列用了参数比较，优化器可以选择索引。
标题上的 `SCAN` 表示没有可用索引，不管你把 `'ship'` 写成字面量还是参数。
给标题也建索引之后，这句会变成 `SEARCH`。
那是以后的事。
现在的合同是标题走扫描。

## 可运行的例子

`DataDemo` 的 `PLAN` 和 `TITLE-PLAN` 两行就是上面的两句。插入的 6 写在示例前半，`NPLUS1 commands=4` 的前面。

## 检查点

1. 主人过滤的计划文本是什么？
2. 标题过滤的计划文本是什么？
3. `detail` 在第几列？
4. 三篇带标签的插入是几条命令？
5. 拆分查询和 N+1 在命令数上差在哪？

<details>
<summary>答案</summary>

1. `SEARCH Entries USING INDEX IX_Entries_Owner (Owner=?)`。
2. `SCAN Entries`。
3. 第 4 列，下标 3。
4. 6。
5. 三篇时 N+1 是 4，拆分是 2。拆分的第二条把标签一次取回。

</details>
