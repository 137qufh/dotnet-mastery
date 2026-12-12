# 建模：约定、拥有类型和强类型编号

约定能做的，EF 已经做了：公开的 `DbSet` 变成表，名为 `Id` 的整数变成主键。这一章仍把形状写在 `JournalModel.Configure` 里。约定改了的时候，索引名和列名不要跟着漂。

`EntryId` 是 `readonly record struct`，包着一个 `int`。列仍然是整数。转换写在属性上：

```csharp
.HasConversion(id => id.Value, value => new EntryId(value))
.ValueGeneratedOnAdd()
.HasSentinel(default(EntryId))
```

没有 `HasSentinel` 时，两篇新日志的编号都是 `default`，也就是 0。跟踪器认为键已经有了，第二篇 `Add` 会因为键冲突失败，根本走不到数据库。哨兵告诉 EF：0 表示「还没编号」。数据库返回的 1、2 才是真键。

`JournalOrigin` 是拥有类型，`OwnsOne`。它没有自己的表，列名是 `Origin_Source` 和 `Origin_WrittenAt`。`EntryTone` 是复杂类型，`ComplexProperty`。列名是 `Tone_Name` 和 `Tone_Rank`。两者都出现在同一条 `SELECT` 里，但模型地位不同：拥有类型可以改成单独的表，复杂类型不行，它也没有自己的键。池那一课数到的额外跟踪条目是拥有类型，不是复杂类型。

查询过滤器 `!Archived` 会进 EF 生成的每条语句，包括 `UPDATE` 和 `DELETE`。`DataDemo` 打印的筛选是：

```text
.param set @owner 'ada'
.param set @day '2026-12-05'

SELECT "e"."Id", "e"."Archived", "e"."Day", "e"."Owner", "e"."Tag", "e"."Title", "e"."Version", "e"."Tone_Name", "e"."Tone_Rank", "e"."Origin_Source", "e"."Origin_WrittenAt"
FROM "Entries" AS "e"
WHERE NOT ("e"."Archived") AND "e"."Owner" = @owner AND "e"."Day" = @day
```

参数形式来自 `ToQueryString`。值在 `.param set` 行里，不在 `WHERE` 的字面量里。日期是 `DateOnly`，SQLite 把它存成 `TEXT`，形状是 `'2026-12-05'`。

`HasIndex(e => e.Owner)` 的数据库名是 `IX_Entries_Owner`。`HasMaxLength(40)` 和 `HasMaxLength(80)` 写在主人和标题上。上一课已经测过：SQLite 仍会存 41 个字符的主人和 81 个字符的标题。索引和最大长度都在 `GenerateCreateScript()` 的建表脚本里，脚本含 `CREATE TABLE "Entries"` 和 `IX_Entries_Owner`。

Dapper 看不到这个过滤器。同一条连接上 `SELECT COUNT(*) ... WHERE Owner = 'hid'` 能数到已归档的行，EF 的 `CountAsync` 是 0。手写 SQL 必须自己写上 `Archived = 0`，否则报表会把藏起来的日志算进去。

## 列是怎么落下去的

`Day` 的 CLR 类型是 `DateOnly`。
SQLite 没有日期类型，存成 `TEXT`。
往返测试用了 `2026-12-05`、`2026-01-01`、`2024-02-29` 和 `2026-12-31`。
读回来的 `DateOnly` 和写入的相等。
闰日能过，是因为值在进数据库之前已经是合法的日期，不是因为 SQLite 会检查日历。

`Archived` 是 `bool`，列类型在迁移里写成 `INTEGER`。
种子插入用 `0`，不是 `false` 这个词。
过滤器写的是 `NOT ("e"."Archived")`。
EF 负责两边的转换。
手写 `INSERT` 如果写了字符串 `false`，类型对不上。

拥有类型的默认列名是导航名加下划线加属性名。
`Origin.Source` 变成 `Origin_Source`。
复杂类型同样带前缀 `Tone_`。
差别不在列名，而在模型：拥有类型在跟踪器里占一条，复杂类型不占。
池那一课的 2 就是这个差别的计数。
不要为了「看起来一样」把复杂类型也 `OwnsOne`。
`OwnsOne` 可以再 `ToTable` 拆出去。
复杂类型不能拆成自己的表，也没有键。

索引名写死成 `IX_Entries_Owner`。
不写名字时，EF 也会生成一个，但脚本和 `EXPLAIN` 里的字符串要以你写下的为准。
`PlanReader` 断言的就是这个名字。
改了 fluent 却没改断言，测试会红，这是故意的。

`GenerateCreateScript` 含 `CREATE TABLE "Entries"`、`EntryLabels`、`Outbox`、`Deliveries` 和索引名。
它不是迁移脚本。
它不建 `__EFMigrationsHistory`，也不跑回填。
测试用它核对模型想要的表。
应用用 `Migrate`。

强类型编号的转换是双向的。
写出时取 `Value`，读入时 `new EntryId(value)`。
查询参数如果已经是 `EntryId`，转换器把参数写成整数。
在表达式树里再 `new EntryId(某个整数)`，这次 SDK 翻译失败。
查询课给出那句异常。
这里只记住：哨兵解决的是「还没保存」，参数类型解决的是「按编号查」。

## 练习

`JournalModel.Configure` 在练习里抛出。
解答里要同时写上转换、哨兵、`OwnsOne`、`ComplexProperty`、过滤器和索引名。
漏掉哨兵时，两篇 `Add` 在保存前就抛跟踪冲突，测试走不到 `RETURNING`。
漏掉过滤器时，归档的 `hid` 会被 EF 数到，和 Dapper 的 1 分不开。
漏掉索引名时，`EXPLAIN` 里的字符串对不上 `IX_Entries_Owner`。

`EntryFactory.Create` 把来源设成 `journal`，语气设成 `plain`，并放一个与标签同名的 `EntryLabel`。
这些值是测试的夹具，不是数据库默认值。
你改了夹具，圆行程、N+1 和投影会一起变。

## 常见错误

- 强类型编号不设哨兵。两篇新实体在保存前就键冲突。
- 在查询里写 `new EntryId(id)`。这棵表达式翻译失败。参数本身是 `EntryId` 时才能翻译，见查询那一课。
- 以为拥有类型和复杂类型都会多一张表。这里两者都是列前缀。
- 归档之后只用 EF 检查「删干净了」。Dapper 仍能读到那一行。

## 可运行的例子

`DataDemo` 开头的 `FILTER:` 就是上面那段 `ToQueryString`。列名单同时证明了拥有类型和复杂类型的列前缀。

## 检查点

1. 为什么新实体的 `EntryId` 必须把 0 当成哨兵？
2. `Origin_Source` 和 `Tone_Name` 各来自哪种映射？
3. 筛选语句里的日期写在哪一行？
4. 查询过滤器会不会进入 `ExecuteUpdate`？
5. 最大长度在 SQLite 上约束了谁？

<details>
<summary>答案</summary>

1. 否则两篇日志的键都是 0，跟踪器拒绝第二篇。
2. `Origin_Source` 是拥有类型。`Tone_Name` 是复杂类型。
3. `.param set @day '2026-12-05'`。`WHERE` 里是 `@day`。
4. 会。更新语句的 `WHERE` 里有 `NOT ("e"."Archived")`。
5. 没有约束存储。超长字符串能写进去。它约束的是迁移脚本里的列声明，那份声明对 SQL Server 才是硬限制。

</details>
