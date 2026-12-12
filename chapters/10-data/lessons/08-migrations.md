# 迁移

`EnsureCreated` 按模型建表。`sqlite_master` 里有 `Entries`、`EntryLabels`、`Outbox`、`Deliveries`，没有 `__EFMigrationsHistory`。它适合测试里的一次性内存库。它不是迁移。库一旦这样建好，以后的 `Migrate` 不会补上你后来加的列，因为它不认历史。

`JournalMigrator.Migrate` 应用两个迁移。`InitialJournal` 建表，并插入一行：主人 `ada`，标题 `ship`，`Origin_Source` 是空字符串。`BackfillOrigin` 执行：

```sql
UPDATE "Entries" SET "Origin_Source" = 'backfill' WHERE "Origin_Source" = '';
```

迁完之后，这篇日志的来源是 `backfill`。历史表有 2 行。再调用一次 `Migrate`，仍然是 2 行。已经应用的迁移不会再插一行。这是运行时的幂等，不是脚本里的 `IF`。

`IMigrator.GenerateScript(..., MigrationsSqlGenerationOptions.Script)` 能生成脚本。历史表是：

```text
CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory"
```

`Entries` 是普通的 `CREATE TABLE "Entries"`，没有 `IF NOT EXISTS`。脚本里能找到 `backfill`、`20261212000000_InitialJournal` 和 `20261212000100_BackfillOrigin`。

把选项换成 `Idempotent`，SQLite 提供程序直接拒绝：

```text
NotSupportedException
Generating idempotent scripts for migrations is not currently supported for SQLite.
```

SQL Server 和 PostgreSQL 可以给每个迁移包上「历史表里没有这条才执行」。SQLite 这一版没有。要在 SQLite 上安全地再跑一遍，调用 `Migrate()`，不要手写一份假的幂等脚本。插入种子时用了显式的 `Id = 1`，并写了 `sqlite_sequence`，这样下一篇日志不会再要编号 1。`InsertData` 在没有模型快照时会说表没有对应的实体，所以种子是一条 `migrationBuilder.Sql`。

迁移文件进仓库。新环境执行 `Migrate`，而不是在某台机器上 `EnsureCreated` 之后把数据库文件拷来拷去。

## 脚本里哪一句是幂等的

普通脚本仍然会建历史表，而且这一句带 `IF NOT EXISTS`。
历史表可以反复执行「确保它在」。
业务表不行。
`Entries` 的 `CREATE TABLE` 没有 `IF NOT EXISTS`。
把整份脚本再执行一遍，第二遍会在 `Entries` 上失败，因为表已经在了。
`Migrate()` 不会这么做。
它先读历史表里的 `MigrationId`。
两行分别是 `20261212000000_InitialJournal` 和 `20261212000100_BackfillOrigin`。
已有的 id 不会再跑 `Up`。

所以「SQLite 不能生成幂等脚本」和「可以安全地再调用 Migrate」是两件不同的事。
前者是 `MigrationsSqlGenerationOptions.Idempotent` 抛 `NotSupportedException`。
消息是：

```text
Generating idempotent scripts for migrations is not currently supported for SQLite.
```

链接指向提供程序的说明。
SQL Server 和 PostgreSQL 能给每个迁移包上 `IF NOT EXISTS` 风格的历史判断。
这一章不假装 SQLite 也能。
部署脚本如果必须是一份可以重跑的 SQL，就不要在 SQLite 上要这个选项。
让进程调用 `Migrate`。

种子不用 `InsertData`。
没有设计时快照时，生成器说：没有实体映射到数据操作使用的表 `Entries`。
`migrationBuilder.Sql` 绕开这个查找，代价是列名要和 `Up` 里的建表一致。
写错一个 `Origin_Source`，迁移在应用时失败，而不是在编译时失败。
回填的 `Down` 把 `backfill` 改回空字符串。
测试不调用 `Down`。
它存在，是为了迁移可以往回走，而不是为了让示例去降级。

迁完之后再插入 `bea`，总行数是 2。
种子占了 id 1，`sqlite_sequence` 让下一篇从 2 开始。
如果第二篇也是 1，唯一约束会失败。
那就是种子和自增没对齐，不是 `EntryId` 转换坏了。

## 练习

`InitialJournal.Up` 和 `BackfillOrigin.Up` 在练习里抛出。
解答里建表、种子、回填都要在。
`JournalMigrator.Migrate` 调用 `Database.Migrate`。
`HasHistory` 查 `sqlite_master`，不是查 EF 的模型。
历史表不存在时返回 false，不能抛「no such table」给测试。
`HistoryRows` 在表已经存在之后数行。
`EnsureCreated` 的测试不调用 `HistoryRows`。

`Script` 用 `MigrationsSqlGenerationOptions.Script`。
`IdempotentScript` 用 `Idempotent`，并让异常冒出去。
不要捕获之后返回空字符串。
测试要的是 `NotSupportedException`。

## 常见错误

- 生产库用 `EnsureCreated`。后面的迁移无处落脚。
- 在 SQLite 上调用幂等脚本 API，没接住 `NotSupportedException`。
- 用 `InsertData` 而没有快照。生成器找不到实体到表的映射。
- 显式插入 `Id = 1` 却不更新 `sqlite_sequence`。下一篇插入撞主键。

## 可运行的例子

`DataDemo` 的 `IDEMPOTENT:` 就是上面那句拒绝。建表和回填在 `MigrationTests`，示例用的是 `EnsureCreated`，免得和迁移种子抢同一批行。

## 检查点

1. `EnsureCreated` 之后，历史表在不在？
2. 两次 `Migrate` 之后，历史行数是多少？
3. 空的 `Origin_Source` 被改成什么？
4. 幂等脚本选项在 SQLite 上抛什么？
5. 普通脚本里，哪一张表用了 `IF NOT EXISTS`？

<details>
<summary>答案</summary>

1. 不在。
2. 2。第二次不会再增加。
3. `backfill`。
4. `NotSupportedException`，消息含 `not currently supported for SQLite`。
5. `__EFMigrationsHistory`。`Entries` 没有。

</details>
