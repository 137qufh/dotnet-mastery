# 检查点

这一章的合同都在测试和 `DataDemo` 的输出里。下面只问决定，不把前面的语句再抄一遍。

1. 新的 `EntryId` 为什么不能把 0 当成已经分配的键？
2. 三篇日志各有一个标签时，不用 `Include` 会有几条命令？改成 `Include` 之后呢？
3. `ExecuteUpdate` 之后，跟踪器里的标签为什么还是旧的？
4. 两个上下文先后保存不同标题时，第二次为什么是 0 行？合并后的字符串是什么？
5. 延迟事务里，对方已经提交之后，下一次读取为什么仍是 `ship`？
6. 参数化查询和拼接查询，对 `x' OR '1'='1` 各返回几行？
7. 发件箱在确认前崩溃，为什么应用次数仍是 1？
8. SQLite 为什么不能生成幂等迁移脚本？两次 `Migrate` 为什么仍然安全？

<details>
<summary>答案</summary>

1. 0 是哨兵。两篇新日志都会被当成键 0，第二篇在进数据库之前就冲突。
2. 4 条。`Include` 是 1 条 `LEFT JOIN`。
3. 批量语句不经过跟踪器，也不调用递增版本的 `SaveChanges`。
4. 第一份保存已经把版本写成 1，第二份的条件仍是 0。合并结果是 `alpha|beta`。
5. 这次测到的 WAL 延迟事务是事务级快照。读者自己的 `COMMIT` 之后才看见 `changed`。
6. 参数化是 0。示例里拼接是 3，因为三篇日志的 `OR '1'='1'` 都成立。
7. `ApplyOnce` 在第一次已经写下幂等键。第二次调用处理程序时返回 false，副作用不再做。
8. `MigrationsSqlGenerationOptions.Idempotent` 抛出 `NotSupportedException`。`Migrate()` 看历史表，已有的两行不会再插入。

</details>

## 这一章故意不证明的事

不证明 SQLite 上的脏读。
共享缓存上另一个连接得到的是锁，文件库的延迟事务看见的仍是 `ship`。
不把「有时是 `changed`」写成通过。

不证明 SQL Server 的 `rowversion`。
版本是整数，只在 `SaveChanges` 里加一。
批量更新之后用新上下文读到的版本是 0。

不证明插入会被打成一次往返。
三篇带标签是 6 条 `INSERT ... RETURNING "Id"`。
换提供程序要重测。

不证明幂等迁移脚本。
`Idempotent` 选项抛 `NotSupportedException`。
能重跑的是 `Migrate()`，历史行停在 2。

不证明 Dapper 会遵守归档过滤器。
EF 计数 0，手写计数 1。
不证明拼接是安全的。
`unsafe=3` 就是不安全。

不证明空库的拆分查询是两条。
有数据是 2，没数据是 1。

不证明编译查询绕过跟踪器。
同一上下文里已跟踪的实例会被交回去，标题可以是还没保存的 `local`。

这些否定是为了挡住放宽断言。
测试把上面每一条写成精确的数、异常类型或字符串。

## 失败时先看哪一行

命令数不对时，先看有没有在插入之后 `Reset`。
建表和 `INSERT` 会把 4 变成更大的数。
`NPLUS1 commands=4` 是重置之后的数。

翻译异常如果变成了返回值，说明有人加了 `AsEnumerable`。
合同是 `InvalidOperationException`，消息里有 `TitleRules.OddLength`。

并发测试如果变成锁错误，说明两个上下文叠在了同一个未提交事务上。
合同是 0 行的 `DbUpdateConcurrencyException`，然后合并成 `alpha|beta`。

隔离测试如果挂住，超时不是 1 秒，或者文件库没清连接池。
合同是四次读取 `ship`、`ship`、`ship`、`changed`，并且临时文件被删掉。

注入测试如果参数化也返回多行，绑定没有生效。
合同是 `safe=0`。
拼接返回的行数等于当时库里的行数。

迁移测试如果幂等脚本返回了 SQL，那是提供程序变了。
现在的合同是 `NotSupportedException`。
普通脚本里历史表有 `IF NOT EXISTS`，`Entries` 没有。

发件箱如果第二次应用也加一，`ApplyOnce` 的条件反了。
合同是调用可以两次，应用只有一次。

命令条数、异常类型和那四次读取是这一章的尺。
放宽成「大于 0」或「有时锁、有时 0 行」会把回归藏起来。
SQLite 和 SQL Server 的差别写在对应的课里，不写进一个「两种都算对」的断言。

做完练习再对一下示例。
`DataDemo` 的退出码是 0，最后一行是 `DataDemo: ok`。
中间任何一行 `Expect` 失败都会把名字打到标准错误并返回 1。
自检跑的是这一次 `dotnet run`，不是把课文里的 SQL 再解析一遍。
课文和示例不一致时，先改到和程序输出一致。

## 可运行的例子

```bash
dotnet run --project chapters/10-data/examples/DataDemo -c Release
dotnet test --project chapters/10-data/tests/Ch10.Tests.csproj -c Release -p:CourseMode=Solution
```

示例的最后一行是 `DataDemo: ok`。不传 `CourseMode` 时测试引用练习，桩抛出 `NotImplementedException`。
