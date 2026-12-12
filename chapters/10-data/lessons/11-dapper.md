# Dapper

Dapper 执行你写的 SQL，把列填进对象。它不跟踪实体，也不知道 `HasQueryFilter`。归档的 `hid` / `secret`，EF 数出来是 0，同一条连接上的 `COUNT(*)` 是 1。报表要和屏幕上的列表一致，手写语句就得自己写 `Archived = 0`。

参数化查询把值留在参数里：

```sql
SELECT Title FROM Entries WHERE Owner = @owner ORDER BY Id
```

主人是 `x' OR '1'='1` 时，这句返回 0 行。没有一篇日志的主人等于这串字符。

把同一个字符串拼进 SQL：

```csharp
"SELECT Title FROM Entries WHERE Owner = '" + owner + "' ORDER BY Id"
```

引号提前结束，剩下的 `OR '1'='1'` 恒为真。`DataDemo` 在三篇日志都在的库上打印 `DAPPER safe=0 unsafe=3`。三篇的标题都被交出来，包括后来合并成的 `alpha|beta`。这就是注入。`ConcatenatedTitles` 留在解答里，是为了让测试锁住「拼进去会返回两行或三行」。它不是可以搬进应用的写法。

`CountOwner` 用的是 `ExecuteScalar<int>` 和 `@owner`。空主人、不存在的主人都是 0。`ada` 和 `bea` 各是 1。引号、分号、注释都进不了语句结构，因为它们是参数值。测试用了 `x' OR '1'='1`、`' OR '1'='1` 和 `nope' OR '1'='1`，参数化的计数都是 0，拼出来的列表长度都是 2。

Dapper 和 EF 可以共用 `SqliteConnection`。EF 的事务还没提交时，不要从另一条连接去读「已经保存」的行。同一条连接、同一个事务里，Dapper 才看得见 EF 尚未提交的写入。这一章的报表读的是已提交的行，用的是测试握住的那条连接，不另开一条去赌隔离。

## 拼接实际变成了哪一句

主人参数是 `x' OR '1'='1` 时，拼接结果是：

```sql
SELECT Title FROM Entries WHERE Owner = 'x' OR '1'='1' ORDER BY Id
```

`Owner = 'x'` 为假。
`'1'='1'` 为真。
`OR` 让整句为真。
`ORDER BY Id` 还在，所以返回的是全部标题，按插入顺序。
示例里此时有三篇，都是 `ada` 起头的那批，其中一篇标题已经合并成 `alpha|beta`。
所以 `unsafe=3`。
两篇的测试里，同样的拼接返回 2。
行数跟着库里的可见行走，不跟着「恶意字符串的长度」走。

`ada' --` 这种写法会把后面的 `ORDER BY` 注释掉，并且只匹配 `ada`。
它不是恒真。
测试不用它来断言「一定两行」。
恒真的三串是 `x' OR '1'='1`、`' OR '1'='1` 和 `nope' OR '1'='1`。
参数化对这三串的 `CountOwner` 都是 0，`Titles` 都是空。
拼接的列表长度都是 2，因为那个测试只插了两篇。

参数化的 SQL 里没有这些引号。
值走 `@owner`。
Dapper 的 `new { owner }` 按名字绑定。
换一个名字，SQLite 会说找不到参数，而不是悄悄返回全部行。
这是绑定失败，比注入好发现。

归档行的证明用的是计数，不是标题列表。
`hid` 的 EF `CountAsync` 是 0。
`CountOwner` 是 1。
标题方法 `Titles` 也会把 `secret` 查出来，因为那句 SQL 没有 `Archived` 条件。
报表如果只要未归档的标题，得写成 `AND Archived = 0`。
这一章的 `Titles` 故意没有这句，好让测试能看见差异。
接到 HTTP 之前要加上，或者改用 EF 的投影。

`ConcatenatedTitles` 和 `Titles` 的签名一样，都是连接加主人。
调用方从名字上就能分开。
测试拒绝 null 连接和 null 主人。
空字符串主人的参数化计数是 0，库里没有主人是空的行。
空字符串拼进 SQL 会变成 `Owner = ''`，在这个种子上仍是 0 行。
空字符串不是注入。
注入需要引号把字面量提前结束。

## 练习

`DapperReport.Titles` 必须使用 `@owner`。
`ConcatenatedTitles` 必须拼接。
两条都要留着。
只留安全的那条，注入测试会编译失败或者返回 0 行，合同就没了。
只留拼接的那条，参数化测试会多出行。

`CountOwner` 用 `ExecuteScalar<int>`。
不要 `Query` 再 `Count()`，那是把行拉回来数。
标量是一条命令，一个整数。

连接由调用方打开。
方法不 `Open`，也不 `Dispose`。
测试的 `MemoryDb` 握住连接，EF 和 Dapper 共用它。
你在方法里另开一条 `Data Source=:memory:`，会看到一个空库，计数永远是 0，连 `ada` 也对不上。

## 常见错误

- 用字符串拼接拼 `Owner`。测试已经证明三行都会回来。
- 以为 EF 的归档过滤器会保护 Dapper。不会。
- 把 `ConcatenatedTitles` 当成推荐 API。它的名字和测试都在说明它是漏洞。
- 在另一条连接上读一个还没提交的 EF 事务。SQLite 给你的是锁，不是那一行。

## 可运行的例子

`DataDemo` 的 `DAPPER safe=0 unsafe=3` 来自同一次进程里的三篇日志。参数化的单主人读取在 `DapperTests`。

## 检查点

1. 参数化查询对 `x' OR '1'='1` 返回几行？
2. 拼进 SQL 之后为什么会返回多行？
3. 归档行在 EF 和 Dapper 里各是多少？
4. 为什么报表要自己写 `Archived = 0`？
5. `ConcatenatedTitles` 为什么还留在解答里？

<details>
<summary>答案</summary>

1. 0。
2. 引号把条件截断，`OR '1'='1'` 恒真。示例里因此是 3 行。
3. EF 是 0，Dapper 的计数是 1。
4. 查询过滤器不会改写手写 SQL。
5. 测试要锁住注入的结果，避免有人把拼接改回去还以为更安全。

</details>
