# 10 数据：EF Core、Dapper 与事务

状态：**已完成**。

日志进 SQLite。EF Core 负责模型、跟踪、迁移和发件箱。Dapper 负责一条手写的报表，并故意留下拼接版本来证明注入。测试在进程内的 SQLite 上跑，不依赖 SQL Server。和 SQL Server、PostgreSQL 不同的地方写在课文里：没有序列、没有幂等迁移脚本、延迟事务是快照而不是非重复读。

示例 [`DataDemo`](examples/DataDemo/Program.cs) 打印筛选 SQL、N+1 和 `Include`、`length`、翻译失败、并发异常、合并结果、WAL 上的四次读取、注入行数和查询计划。最后一行是 `DataDemo: ok`。

## 阅读顺序

1. [关系模型](lessons/01-relational.md)
2. [DbContext 的寿命和池](lessons/02-context.md)
3. [建模](lessons/03-modeling.md)
4. [加载和 N+1](lessons/04-loading.md)
5. [变更跟踪](lessons/05-tracking.md)
6. [查询](lessons/06-queries.md)
7. [批量更新和删除](lessons/07-bulk.md)
8. [迁移](lessons/08-migrations.md)
9. [乐观并发](lessons/09-concurrency.md)
10. [事务和隔离](lessons/10-transactions.md)
11. [Dapper](lessons/11-dapper.md)
12. [拦截器和发件箱](lessons/12-outbox.md)
13. [索引和查询计划](lessons/13-plans.md)
14. [检查点](lessons/14-checkpoint.md)
15. [项目：日志的持久化](lessons/15-project-journal.md)

## 动手

```bash
dotnet run --project chapters/10-data/examples/DataDemo
dotnet test --project chapters/10-data/tests/Ch10.Tests.csproj -c Release -p:CourseMode=Solution
```

不传 `CourseMode` 时测试引用练习。练习在 [`exercises/ch10`](../../exercises/ch10)。解答在 [`solutions/ch10`](../../solutions/ch10)。

## 交给锻坊的一层

用 EF Core 保存日志，迁移文件入库。一条报表查询用 Dapper，参数化，不拼接。隔离上写明：SQLite 的延迟事务防的不是丢失更新，版本列才防。发件箱和日志同一次提交。
