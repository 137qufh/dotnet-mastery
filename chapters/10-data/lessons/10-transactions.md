# 事务、隔离和保存点

`SaveChanges` 自己会包一层事务：日志和标签要么都在，要么都不在。你再显式 `BeginTransaction` 时，可以把这次保存留在未提交状态。回滚之后，主人 `nope` 的行数是 0。提交之后，行留着。

保存点在同一个事务里多一个标记。先写入标题 `one` 并 `CreateSavepoint("mark")`，再写入 `two`，然后 `RollbackToSavepoint`。提交之后只剩 `one`。`two` 没有变成一次独立的提交。这是撤销事务后半段，不是开第二个事务。

隔离要看 SQLite 实际允许什么。内存库的 `journal_mode` 是 `memory`，不是 WAL。共享缓存上，一个连接的写事务还没结束时，另一个连接按任何常见隔离级别去读，得到的都不是脏数据，而是：

```text
SQLite Error 6: database table is locked
```

`IsolationLevel.Snapshot` 更直接：`ArgumentException`，消息里有 `Snapshot`。这个提供程序不实现它。

文件库、`journal_mode=wal`、读者 `BEGIN DEFERRED`、写者 `BEGIN IMMEDIATE`，四次读取是：

```text
SNAPSHOT first=ship during=ship inside=ship after=changed
```

未提交的 `changed` 看不见，仍是 `ship`。写者提交之后，读者还停在原来的延迟事务里，第二次读仍是 `ship`。读者自己 `COMMIT` 之后，下一条语句才是 `changed`。没有脏读，也没有「同一事务里第二次语句看见别人刚提交的行」。SQL Server 的已提交读会在后一种情况下给你非重复读。PostgreSQL 的默认已提交读也是语句级快照，后一条语句能看见已提交的新值。SQLite 这次测到的延迟事务是事务级快照。不要把教材上的非重复读写进 SQLite 的断言里。

`Microsoft.Data.Sqlite` 的 `BeginTransaction` 会去拿立即锁。读者已经开着事务时，写者再 `BeginTransaction`，一秒超时后是 `database is locked`（错误 5），WAL 和 delete 日志模式都一样。所以 EF 的 `BeginTransaction` 不能用来演示上面的四次读取。那四次用的是原始的 `BEGIN DEFERRED` 和 `BEGIN IMMEDIATE`，超时设成 1 秒，结束时 `ClearAllPools` 再删文件。挂住测试的是默认的长超时，不是隔离级别本身。

PostgreSQL 有序列，SQLite 没有。可选的容器测试在 Linux Docker 里执行 `nextval`。那是差异的另一半，不是这条快照的替代品。

## 四次读取各自证明什么

`first=ship` 是写者还没改之前，延迟事务里的第一句 `SELECT`。
`during=ship` 是写者已经 `UPDATE` 但还没 `COMMIT`。
如果这里变成 `changed`，那就是脏读。
SQLite 没有给出来。
`inside=ship` 是写者已经提交，读者的延迟事务还开着。
如果这里变成 `changed`，那就是语句级已提交读，SQL Server 和 PostgreSQL 的默认更接近这种。
这次不是。
`after=changed` 是读者 `COMMIT` 之后的新语句。
快照只活在那个事务里。
事务结束，下一次读取看见最新提交。

这四次要求日志模式是 `wal`。
`PRAGMA journal_mode=wal` 的返回值就是 `wal`。
内存库上同一句返回 `memory`，设不进 WAL。
所以演示用临时文件，连接字符串带 `Default Timeout=1`。
超时是 1 秒，不是为了等竞态成功，而是为了锁冲突时尽快失败，而不是挂到 CI 超时。
文件在 `finally` 里删除，包括 `-wal` 和 `-shm`。

`IsolationLab.RejectSnapshot` 对一条打开的连接调用 `BeginTransaction(IsolationLevel.Snapshot)`。
异常类型是 `ArgumentException`，消息含 `Snapshot`。
不要写成 `NotSupportedException`。
那是幂等脚本的类型，不是隔离级别的类型。

共享缓存的内存库走的是另一条失败。
写事务未提交时，另一个连接 `BeginTransaction` 再查询，五种级别里四种是 SQLite 错误 6，`database table is locked`。
`Snapshot` 在发到 SQLite 之前就被提供程序拒绝。
错误 6 和文件库上的错误 5 不要写成同一个断言。
一个是表锁，一个是 `database is locked`。
课文把它们分开，测试只锁文件库上的四次读取和 `Snapshot` 的异常。
错误 6 是探测时记下的，不放进会在负载下变慢的套件。

保存点的标记名是 `mark`。
回滚到标记不会结束事务。
还要 `Commit`，`one` 才算提交。
只回滚到标记就释放上下文，未提交的 `one` 也会丢掉。
测试在 `Commit` 之后读 `cy` 的标题，列表是 `["one"]`。

## 练习

`SavepointLab.KeepTheMark` 要在同一个事务里完成写入、标记、再写入、回滚到标记、提交。
少了最后的提交，`one` 也不见了。
标记名是 `mark`。
换一个名字，只要回滚用的是同一个名字，行为不变。
测试不锁名字，锁留下的标题列表 `["one"]`。

`IsolationLab.ReadAcrossACommittedWrite` 用临时文件。
路径由调用方传入。
空白路径抛 `ArgumentException`。
方法自己 `ClearAllPools` 并删除文件。
测试再断言文件不存在。
不要把文件留在临时目录里给下一个测试。

`RejectSnapshot` 不捕获异常。
调用方用 `Assert.Throws<ArgumentException>`。
你如果在方法里吞掉异常，测试会失败在「没有抛出」。

## 常见错误

- 用 `BeginTransaction` 去等另一个连接的脏读。你等到的是锁，或者超时。
- 断言 SQLite 上的非重复读。延迟事务在提交前一直看见 `ship`。
- 内存库上设置 WAL 再讨论检查点。内存库的日志模式就是 `memory`。
- 保存点回滚之后还认为 `two` 已经提交。提交的是标记之前的状态。

## 可运行的例子

`DataDemo` 的 `SNAPSHOT` 行就是那四次读取。保存点和回滚在 `TransactionTests`。

## 检查点

1. 回滚之后，`nope` 还有几行？
2. 保存点留下哪个标题？
3. 写者提交之后、读者尚未提交时，标题是什么？
4. `BeginTransaction` 在对方还开着事务时通常得到什么？
5. `Snapshot` 隔离级别在这个提供程序上是什么结果？

<details>
<summary>答案</summary>

1. 0。
2. `one`。
3. 仍是 `ship`。读者提交之后才是 `changed`。
4. `database is locked`，错误 5。共享缓存的内存库则是错误 6，表被锁住。
5. `ArgumentException`。

</details>
