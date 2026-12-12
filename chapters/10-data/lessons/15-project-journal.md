# 项目：日志的持久化

第 9 章的日志还在内存里。这一章换成 `JournalContext`：一篇 `JournalEntry`，零个或多个 `EntryLabel`，拥有的 `JournalOrigin`，复杂类型 `EntryTone`，整数 `Version`。编号是 `EntryId`。归档行对 EF 不可见，对 Dapper 可见，报表语句要自己过滤。

迁移进仓库。`InitialJournal` 建四张表并种下 `ada` / `ship`。`BackfillOrigin` 把空的来源写成 `backfill`。新环境调用 `Migrate`。`EnsureCreated` 只留在测试的内存库里。SQLite 上不要要幂等脚本，那个 API 会拒绝。再跑一次 `Migrate` 是安全的，历史表停在 2 行。

写入走 EF。改标题走 `SaveChanges`，让版本递增。两个上下文交错时，后写的那个得到 `DbUpdateConcurrencyException`，再 `Reload` 并合并。这一章的合并是 `alpha|beta`。批量改标签用 `ExecuteUpdate`，然后丢掉或重新加载跟踪器，因为版本不会跟着变。

读列表如果只要标题，用投影，一条命令。要实体加标签，用 `Include` 或 `AsSplitQuery`，不要先查日志再循环 `LoadAsync`。三篇的循环是 4 条命令，连接是 1 条。

报表用 Dapper，参数是 `@owner`。拼接主人的方法只为了证明注入，不接到 HTTP。发件箱和日志同一次提交。派发至少一次，`ApplyOnce` 让同一把键的副作用只发生一次。确认前崩溃是抛出，不是睡眠。

隔离用一句话写死：SQLite 的延迟事务在自己提交之前继续看见 `ship`，不提供 SQL Server 那种脏读或非重复读。丢失更新靠版本列，不靠把隔离级别调高。PostgreSQL 的序列只在 Linux 容器测试里出现，主路径不依赖它。

## 锻坊上要写明的那一句

持久化这一层交出去时，用一句话写隔离，避免以后有人把教材上的异常套进来。

SQLite 的延迟事务在读者提交之前继续看见 `ship`，不提供脏读，也不提供已提交读下的非重复读。
丢失更新靠 `Version`。
两个上下文先后保存不同标题，第二个得到 `DbUpdateConcurrencyException`，合并规则是 `alpha|beta`。
报表查询用 Dapper 的 `@owner`，并且自己写 `Archived = 0`。
发件箱和日志同一次 `SaveChanges`。
派发可以重复调用，同一把键只在 `Deliveries` 里出现一行。

迁移文件在仓库里。
部署调用 `Migrate`。
不调用 `EnsureCreated`，也不要 SQLite 的幂等脚本。
编号来自 `RETURNING "Id"`，不来自 `CREATE SEQUENCE`。

HTTP 那一层仍决定 401 和 404。
这一层只决定行在不在、版本冲不冲突、消息有没有和行一起提交。
冲突不是 404。
404 是没有这行，或者这行不属于这个主人。
版本冲突是 409 一类的结果，由上一章的问题文档去表达。
这一章的测试停在异常类型和合并后的字符串，不启动 Kestrel。

## 和前几章接上的那一层

第 1 章的日志不变量仍在标题和主人身上。
数据库不替你执行 80 个字符的上限。
保存前还是要检查，超长字符串在 SQLite 里存得下。

第 3 章的延迟执行在这里变成「翻译成 SQL 才执行」。
`ToQueryString` 不打数据库。
`ToListAsync` 才打。
数命令要包在真正枚举的那一次外面。

第 5 章不许用睡眠等并发。
两个上下文的先后保存就是并发冲突的确定形状。
隔离演示的超时是 1 秒的失败上限，不是等对方先跑完。

第 9 章的 HTTP 仍可以把这一章的上下文放进一个请求作用域。
请求结束释放上下文。
不要把 `JournalContext` 注进单例。
池可以开，跟踪器在归还时是空的，但引用不能留到下一个请求。
报表端点如果用 Dapper，语句里写上归档条件，不要假设 EF 的过滤器还在。
改标题的端点走 `SaveChanges` 和版本列。
别人已经改过时返回冲突，而不是把对方的标题盖掉。
发件箱和这篇日志同一次保存。
派发器在请求之外跑，崩溃后能再跑，同一把键只应用一次。

## 练习

这一章的公开类型都在 `exercises/ch10`。
练习的每个方法体只有 `throw new NotImplementedException();`。
属性保持自动属性，和解答同一套名字。
`DataDemo` 引用解答，所以示例不用来验证练习桩。
验证练习的是不带 `CourseMode` 的测试：套件失败，因为桩抛出。
带 `-p:CourseMode=Solution` 时同一套测试通过。

你改公开签名时，练习和解答要一起改。
自检比较的是修饰符、种类、名字和参数。
`async` 也是修饰符。
公共方法返回 `Task`，但不标 `async`。
否则练习里的桩没有 `await`，会触发 CS1998，而警告是错误。
真正的 `await` 在解答的私有方法里。
私有方法在练习里同样只有 `throw new NotImplementedException();`。

## 常见错误

- 生产环境 `EnsureCreated`，迁移历史永远是空的。
- 循环加载标签，再用一个只断言「标题对了」的测试。命令数才抓得住 N+1。
- 把拼接 SQL 留在报表接口上。参数化的计数必须是 0。
- 发件箱单独提交。崩溃窗口里会丢掉消息，或者把副作用做两遍。

## 可运行的例子

```bash
dotnet run --project chapters/10-data/examples/DataDemo -c Release
dotnet test --project chapters/10-data/tests/Ch10.Tests.csproj -c Release -p:CourseMode=Solution
```

`DataDemo` 打印筛选 SQL、4 条对 1 条的加载、`length`、翻译失败、并发异常、`alpha|beta`、四次 `ship`/`changed`、`safe=0 unsafe=3`、索引计划和 SQLite 拒绝幂等脚本。最后一行是 `DataDemo: ok`。

## 检查点

1. 测试库用 `EnsureCreated`，应用库用什么？
2. 防丢失更新的是隔离级别还是版本列？
3. 报表为什么不能假设归档过滤器还在？
4. 三篇日志的错误加载和正确加载，命令数各是多少？
5. 幂等键挡住的是哪一次副作用？

<details>
<summary>答案</summary>

1. `Migrate`。
2. 版本列。延迟事务看不见对方已提交的标题，但两个上下文仍会先后覆盖。
3. Dapper 不执行 `HasQueryFilter`。
4. 4 和 1。
5. 同一把键的第二次应用。处理程序仍可能被调用两次。

</details>
