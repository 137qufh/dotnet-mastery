# 锻坊设计备忘

这份备忘只回答 [README](README.md) 里的四个问题。每个答案都指向仓库里已经存在的符号。

## 1. 哪一条不变量是第 1 章就定下的，后面没有改口？

同一位作者不能有两条相同的标题。第 1 章把标题收成非空、去掉首尾空白、长度有上限。锻坊把这条规则放在 [`TitleRules.Validate`](../solutions/capstone/Domain.cs) 和 [`TitleRules.Normalize`](../solutions/capstone/Domain.cs)。持久化再用唯一索引 `IX_Entries_Owner_Title` 守住同一条规则，见 [`InitialForge.Up`](../solutions/capstone/Migrations.cs)。[`ForgeStore.CreateCoreAsync`](../solutions/capstone/Store.cs) 在插入前按 `Owner` 和规范化后的 `Title` 查找；重复时返回 `Title already exists.`，HTTP 层把它变成 409，而不是 500。

## 2. 你拒绝了哪种扩展？在什么负载下你会收回这个拒绝？

拒绝把按标签列出做成全文索引。[`ForgeStore.ListByTagCoreAsync`](../solutions/capstone/Store.cs) 只按 `Owner` 和 `Tag` 做相等比较，[`GET /entries`](../solutions/capstone/ForgeApp.cs) 也只接受一个 `tag` 查询参数。个人日志的标签是短词，SQLite 的相等过滤足够。如果单库条目到了需要按标题片段检索、而且一次查询要扫过几十万行的负载，再加 FTS。在那之前，全文索引会引入第 10 章没有讲过的查询机制。

## 3. 发布物是 JIT 还是 AOT？反射或源生成器留在哪一侧，为什么？

发布物是 JIT。容器用 [`capstone/Dockerfile`](Dockerfile) 发布 `solutions/capstone/Capstone.Solutions.csproj`，运行时仍是普通的 `dotnet DotNetMastery.Capstone.dll`。第 7 章已经记下：ASP.NET Core 宿主、EF Core 和 JWT 校验依赖运行时反射，和 Native AOT 冲突。源生成器留在编译一侧：[`AuditGenerator`](audit-gen/AuditGenerator.cs) 生成 [`AuditCatalog.Describe`](audit-gen/AuditGenerator.cs)，运行时不再反射审计类型。报表热路径也不靠反射，[`ReportText.Format`](../solutions/capstone/Report.cs) 用 `string.Create` 把一天的标题写进一段连续文本。

## 4. 至少一次投递如果重复，哪一个操作是幂等的，哪一个不是？

带同一个 `Idempotency-Key` 的创建是幂等的。[`ForgeStore.CreateCoreAsync`](../solutions/capstone/Store.cs) 先查 `Idempotency` 表；键已经存在时返回原来的条目，HTTP 状态是 200，不再插入第二行，也不再写第二条 `entry.added` 发件箱。改标题不是幂等的。[`ForgeStore.RenameCoreAsync`](../solutions/capstone/Store.cs) 每次成功都会把 `Version` 加一，并再写一条 `entry.renamed` 发件箱。重复投递同一次改名，版本和发件箱都会再走一步。

## 事务边界

改标题和它的发件箱在同一个事务里。[`RenameCoreAsync`](../solutions/capstone/Store.cs) 调用 `BeginTransactionAsync`，更新 `Entries`，插入 `Outbox`，然后 `CommitAsync`。创建也一样：条目、发件箱和幂等记录一次提交。报表查询在这个写事务之外。[`ReportTitlesCoreAsync`](../solutions/capstone/Store.cs) 用 Dapper 执行 `SELECT Title FROM Entries WHERE Owner = @owner AND Day = @day ORDER BY Title`，只读已经提交的行。

## 卡住时先采哪一种

见 [runbook.md](runbook.md)。进程还在但变慢时，先采 `dotnet-counters`。已经知道卡在出站或线程池时，再采 `dotnet-trace`，在追踪里找 `forge.http`、`forge.db`、`forge.outbound`。
