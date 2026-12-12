# ExecuteUpdate 和 ExecuteDelete

要改很多行的标签时，不必先把实体载入跟踪器。`ExecuteUpdate` 发一条语句：

```text
UPDATE "Entries" AS "e"
SET "Tag" = @p
WHERE NOT ("e"."Archived") AND "e"."Owner" = @owner
```

返回值是受影响的行数。主人 `ada` 有一行可见日志时，返回 1。归档行不在 `WHERE` 里，返回 0，库里的标签仍是原来的 `work`。这是过滤器，不是 `ExecuteUpdate` 自己会跳过归档。

跟踪器不知道这件事。已经载入的实体状态保持 `Unchanged`，`Tag` 保持 `work`，直到 `Reload`。版本号保持 0。并发令牌的递增写在 `SaveChanges` 里，批量语句不走那里。如果你之后用同一个跟踪实例再 `SaveChanges`，它可能用旧版本去更新，和另一个上下文冲突，或者把 `Tag` 写回 `work`。批量更新之后，要么丢掉这个上下文，要么重新加载你还要改的行。

`ExecuteDelete` 同样是一条 `DELETE`，`WHERE` 里仍有归档条件。删掉主人时，标签因为外键级联一起没了，`EntryLabels` 的计数是 0。没有这个主人时返回 0，不抛异常。

插入不是批量的。三篇日志、三个标签，`SaveChanges` 是 6 条命令，每条 `INSERT ... RETURNING "Id"`。SQL Server 上 EF 可以把多行放进一次往返。这次 SQLite 提供程序没有那么做。数命令的测试把 6 钉死，避免以后有人以为「一次 SaveChanges 就是一条往返」在这里也成立。

## 语句里有什么，内存里留着什么

更新语句的 `SET` 只碰 `Tag`。
标题、版本、来源都不在 `SET` 里。
所以批量改标签不会把 `alpha` 写回去，也不会把版本加成 1。
`Version_stays_zero_when_execute_update_changes_the_tag` 用一个新的上下文再读，避免跟踪器把旧值递给你。
新上下文里的标签是 `later`，版本是 0。
这比在原上下文上 `Reload` 多证明一件事：库里的版本确实没变，不是 `Reload` 忘了拷贝。

归档行的更新返回 0。
Dapper 如果去读 `Title`，读到的是 `secret`，不是标签。
标签仍是 `work`。
测试用 `SELECT Tag` 而不是 `Titles`，就是因为列选错会把「没更新」读成「标题变了」。
批量语句不返回实体。
你要哪一列，就选哪一列。

删除语句同样不加载行。
主人不存在时返回 0。
主人存在时，`Entries` 的可见行变成 0，`EntryLabels` 的原始计数也是 0。
级联发生在数据库里。
跟踪器里如果还握着那篇日志，它不会自动变成 `Detached`。
这一课的删除测试在删除前没有长期握着实例去做后续保存。
握着再保存，会把已经删掉的行又插回去，或者在并发令牌上失败。
批量删除之后，这个上下文只适合丢掉。

六条插入的文本里是 `@p0` 这种参数，不是 `'ship'`。
敏感日志默认关闭，命令文本不带参数值。
示例和测试因此不断言标题出现在插入 SQL 里。
要看值，用 `ToQueryString` 或打开敏感日志。
打开敏感日志会把主人写进日志文件，这一章不打开。

SQL Server 上同一次 `SaveChanges` 往往把多行插入打成一次往返。
这里每条 `INSERT` 都单独 `RETURNING`。
换提供程序时要重测条数，不能把 6 抄进 SQL Server 的测试。

## 练习

`BulkEdits.Retag` 和 `DeleteOwner` 返回受影响行数，不返回实体。
主人不存在时两个都返回 0。
归档主人的 `Retag` 也返回 0，因为过滤器在语句里。
不要在解答里先 `ToList` 再逐行改。
那会让命令文本里出现 `SELECT`，而测试要看到 `UPDATE "Entries"`。

插入的 6 条不是 `BulkEdits` 的事。
它是 `SaveChanges` 对 SQLite 的行为。
你改不了提供程序的批大小时，就不要写一个测试说「必须是 1 条」。
合同是现在这条路径的 6。

`ExecuteUpdate` 的 `SetProperty` 只设 `Tag`。
不要顺手把 `Version` 也设成 `Version + 1`，除非你改测试。
现在的合同是版本停留在 0。
并发课的递增留在 `SaveChanges`。

## 常见错误

- 批量更新之后继续用内存里的 `Tag`。那是旧的。
- 指望批量更新推进 `Version`。它不推进。
- 用批量删除清理归档行。过滤器把归档行排除在语句之外，它们还在。
- 用插入命令的条数评估 SQL Server。这里一条实体一次往返。

归档和未归档可以同属一个主人。
可见的那篇被 `Retag` 改掉，归档的那篇原地不动。
返回值只数可见行。
你不能用返回值判断归档行还在不在。
要看归档行，用不带过滤器的 SQL，选 `Tag` 列。
选 `Title` 会看到 `secret`，那是另一列，不能拿来证明标签没变。

`DeleteOwner` 的级联不经过 `Remove`。
跟踪器里如果没有那些标签，EF 不会逐条发 `DELETE`。
数据库按外键删。
`SELECT COUNT(*) FROM EntryLabels` 是 0。
这句不经过过滤器，所以 0 就是表空了，不是「被藏起来了」。

## 可运行的例子

`DataDemo` 在加载之前插入三篇，断言命令数是 6。更新语句的形状在 `BulkTests`，示例不重复打印那条 `UPDATE`。

## 检查点

1. `ExecuteUpdate` 的返回值是什么？
2. 为什么归档行的标签没变？
3. 更新之后内存里的状态是哪一种？
4. 三篇带标签的日志，`SaveChanges` 几条命令？
5. 删除不存在的主人时发生什么？

<details>
<summary>答案</summary>

1. 受影响的行数。
2. 语句的 `WHERE` 含 `NOT ("e"."Archived")`。
3. `Unchanged`。属性仍是更新前的值。
4. 6。三篇日志加三个标签，各一条 `INSERT`。
5. 返回 0。

</details>
