# 关系模型，短的一课

这一章把日志放进表里。
先把表、键和外键说清楚，后面的 EF 和 Dapper 才有东西可指。
这一课停在关系上，不讲跟踪器。

一行是一条记录。
一列是一个字段。
`Entries` 的一行是一篇日志。
`DataDemo` 的筛选语句把列名单摊开了：

```text
SELECT "e"."Id", "e"."Archived", "e"."Day", "e"."Owner", "e"."Tag", "e"."Title", "e"."Version", "e"."Tone_Name", "e"."Tone_Rank", "e"."Origin_Source", "e"."Origin_WrittenAt"
FROM "Entries" AS "e"
```

`Id` 是主键。
`Owner`、`Day`、`Title`、`Tag` 是这篇日志的业务列。
`Version` 是乐观并发的整数，不是数据库自动生成的时间戳。
`Archived` 是软删除标记。
`Tone_*` 和 `Origin_*` 是嵌在同一行里的值，下一课的模型才解释它们为什么不是两张表。

`EntryLabels` 的一行是挂在某篇日志上的一个名字。
两行之间靠 `EntryId` 对上 `Entries.Id`。
这就是外键。
删掉日志时，模型把删除行为设成级联，标签跟着消失。
`Removing_an_entry_removes_its_label` 用跟踪器删除，`Execute_delete_removes_the_label_as_well` 用一条 `DELETE`。
两边数 `EntryLabels` 都是 0。
没有级联的话，第二种会留下孤儿行，或者在外键打开时直接失败。

主键是这一行的身份。
`Entries.Id` 是整数，数据库用 `INTEGER PRIMARY KEY AUTOINCREMENT` 自己编号。
插入语句的结尾是 `RETURNING "Id"`。
EF 把返回的数字填回 `EntryId`。
第一行是 1，第二行是 2。
`sqlite_sequence` 记下已经发过的号。
迁移里如果用手写 `INSERT` 放进 `Id = 1`，就要同时写 `sqlite_sequence`，否则下一篇还想要 1。

SQLite 没有 `CREATE SEQUENCE`。
对一个空文件执行这句，得到：

```text
SQLite Error 1: near "SEQUENCE": syntax error
```

SQL Server 和 PostgreSQL 有序列对象。
`PostgresTests` 在 Linux 上的 Docker 里执行 `CREATE SEQUENCE entry_seq` 再 `SELECT nextval('entry_seq')`。
标准输出里有 `1`。
守护进程不是 Linux 时这条跳过，和上一章的容器测试同一条门。
内存库和 Windows 容器都不靠它才算绿。
主路径的编号只依赖 `RETURNING`。

空和缺省不是一回事。
`Owner` 在模型里是必需的。
把当前值设成 null 再保存，抛的是 `DbUpdateException`。
空字符串 `""` 能存进去。
SQLite 的 `TEXT` 不觉得它非法。
`HasMaxLength(80)` 同样不在 SQLite 里变成检查约束。
81 个字符的标题保存成功，读回来长度是 81。
41 个字符的主人也一样。
SQL Server 上 `nvarchar(80)` 会在写入时拒绝超长值。
长度规则如果要在这一章生效，得写在保存之前，或者写成显式的 `CHECK`。
不要以为特性上的最大长度已经由数据库执行了。

事务是「这几行一起成功，或一起消失」。
显式事务里保存一篇主人是 `nope` 的日志再回滚，按这个主人计数是 0。
提交则留下。
后面的保存点、隔离和发件箱都用这一条边界。
隔离级别决定另一个连接能看见未提交的行还是只能看见已提交的行。
SQLite 在这一点上和 SQL Server 不一样。
事务那一课用测到的四次读取说明，这里只记住：关系模型保证的是键和外键，不是「两个连接一定看见同一行」。

## 一行在三个引擎里不完全一样

SQLite 把日期、布尔和字符串都放得很宽。
`Day` 是 `TEXT`。
`Archived` 在迁移脚本里是 `INTEGER`。
SQL Server 会把日期做成 `date`，把布尔做成 `bit`，把标题做成有长度的 `nvarchar`。
PostgreSQL 用 `date`、`boolean` 和 `text` 或 `varchar`。
EF 的模型是同一份，迁移脚本的类型名跟着提供程序走。
这一章的迁移是 SQLite 类型。
换引擎要重新生成，不能把 `INTEGER` 主键脚本原样拿到 PostgreSQL。

序列是最明显的缺口。
PostgreSQL 的 `nextval('entry_seq')` 返回 1。
SQLite 用 `RETURNING "Id"` 和 `sqlite_sequence`。
SQL Server 用 `IDENTITY` 或 `SEQUENCE`。
日志编号在三个引擎上都可以是递增整数，产生编号的语句不是同一句。

外键默认是否执行也不一样。
EF 的 SQLite 提供程序在打开连接时会打开外键。
裸的 `sqlite3` 命令行默认可能是关的。
用命令行手工插一行孤儿标签，和用 EF 删一篇日志，看到的约束不一样。
课文的级联以 EF 打开的连接为准。

## 常见错误

- 把 `HasMaxLength` 当成 SQLite 会拒绝超长字符串。它不会。
- 用 `CREATE SEQUENCE` 写 SQLite 脚本。语法直接错误。
- 把空字符串和 null 当成同一种失败。null 主人保存失败，空标题可以留下。
- 删日志之后还假设标签表里留着旧行。级联已经把它们删了。
- 手写 `INSERT` 指定了 `Id`，却不更新 `sqlite_sequence`。

## 可运行的例子

`DataDemo` 插入三篇日志。
计数器记下 6 条命令：每篇日志一条 `INSERT ... RETURNING "Id"`，每个标签再一条。
这就是编号从数据库回来的方式。
示例不创建序列。

## 检查点

1. 外键把哪两列对在一起？
2. SQLite 怎样把新行的编号交回 EF？
3. 为什么 81 个字符的标题能保存？
4. `CREATE SEQUENCE` 在 SQLite 上是什么结果？
5. 空标题和 null 主人，哪一个会在保存时失败？

<details>
<summary>答案</summary>

1. `EntryLabels.EntryId` 对 `Entries.Id`。
2. `INSERT` 带 `RETURNING "Id"`。第一行是 1，第二行是 2。
3. `TEXT` 不执行模型上的最大长度。`HasMaxLength(80)` 是给 SQL Server 那类提供程序的列定义。
4. `near "SEQUENCE": syntax error`。PostgreSQL 的 `nextval` 只在 Linux 容器测试里出现。
5. null 主人。空标题作为 `TEXT` 可以留下。

</details>
