# 加载和 N+1

三篇日志，每篇一个标签。先把日志查出来，再对每一篇 `Collection(...).LoadAsync`，命令计数是 4。一条取日志，三条按编号取标签。`DataDemo` 打印的前两条是：

```text
NPLUS1 commands=4
SELECT "e"."Id", "e"."Archived", "e"."Day", "e"."Owner", "e"."Tag", "e"."Title", "e"."Version", "e"."Tone_Name", "e"."Tone_Rank", "e"."Origin_Source", "e"."Origin_WrittenAt"
FROM "Entries" AS "e"
WHERE NOT ("e"."Archived")
ORDER BY "e"."Id"
SELECT "e"."Id", "e"."EntryId", "e"."Name"
FROM "EntryLabels" AS "e"
WHERE "e"."EntryId" = @p
```

第三、第四条和第一条标签查询同形，只是 `@p` 换成下一篇的编号。篇数变成 N 时，命令数是 1+N。`EdgeTests` 用 1、2、4 三档锁住这个式子。空库只有第一条，命令数是 1，因为没有实体可再加载。没有标签的那一篇仍然会发标签查询，命令数是 2：EF 不知道集合是空的，直到问过数据库。

`Include` 把这 4 条收成 1 条：

```text
INCLUDE commands=1
SELECT "e"."Id", ... , "e0"."Id", "e0"."EntryId", "e0"."Name"
FROM "Entries" AS "e"
LEFT JOIN "EntryLabels" AS "e0" ON "e"."Id" = "e0"."EntryId"
WHERE NOT ("e"."Archived")
ORDER BY "e"."Id"
```

`LEFT JOIN` 是因为标签可以没有。一篇日志配三个标签时，日志的列会在结果里重复三行，EF 再折叠回一个实体。标签很多、列很宽时，这一张笛卡尔积会变大。

`AsSplitQuery` 在有数据时是 2 条命令：先日志，再一条 `INNER JOIN` 把所有标签一次取回，而不是每篇一条。空库时第二条不发，命令数是 1。这是这次提供程序上的实测，不是「拆分就永远两条」。测试把空库和三篇分开断言。

投影更窄。只要标题时：

```text
SELECT "e"."Title"
FROM "Entries" AS "e"
WHERE NOT ("e"."Archived") AND "e"."Owner" = @owner
ORDER BY "e"."Id"
```

一条命令，没有 `JOIN`，也没有 `Origin_Source`。实体没被跟踪，因为根本没有实体。归档的 `secret` 不会出现在这个列表里，过滤器和投影叠在一起。

修 N+1 不是把循环留着再缓存。循环就是额外的往返。要么 `Include`，要么拆分查询，要么投影成你真正要的列。`CommandCounter` 在 `ReaderExecuting` 和它的异步版本里加一，测试断言的是命令条数，不是耗时。

## 计数器数的是哪一次

`CommandCounter` 在 `ReaderExecuting`、`NonQueryExecuting`、`ScalarExecuting` 以及三者的 `Async` 版本里加一。
加在 `Executing` 上，所以失败的命令也会计入。
这一课的查询都成功了。
`Reset` 把条数和文本清零，建表和插入不混进 4 和 1。
`DataDemo` 在 `SaveChanges` 之后、加载之前重置，所以 `NPLUS1 commands=4` 不含那 6 条插入。

拆分查询有数据时的第二条不是 `LEFT JOIN`。
它是 `INNER JOIN`：父行已经在第一条里，第二条只取对得上的标签。
空库没有父行，第二条不发。
`Split_of_an_empty_store_is_two_commands` 这个名字容易让人期待 2。
实测是 1。
测试把期望写成 1，名字留着提醒「不要凭名字猜条数」。

`Include` 的空库仍是 1。
一条 `LEFT JOIN` 可以合法地返回零行。
没有「父行不存在就省略连接」的优化，和拆分不一样。
两种写法的空库行为不要互相抄断言。

投影的 `WHERE` 里还有主人和归档条件。
`secret` 被归档、`ship` 没有，同一主人的投影只有 `ship`。
这同时检查了过滤器和列清单。
如果有人去掉过滤器，这条测试会多出 `secret`。
如果有人改成 `Include` 再在内存里挑标题，命令文本里会出现 `JOIN` 或 `Origin_Source`，断言会失败。

1、2、4 篇的命令数是 2、3、5。
式子是 1+N，N 是日志篇数，不是标签个数。
一篇日志三个标签时，循环加载仍是每篇一条标签查询，标签在那一条里返回多行。
这一章的工厂每篇只放一个标签，所以行数和查询数看起来一样。
不要把「三行标签」读成「三条查询」。

## 练习

`EntryReader` 的四个加载方法在练习里都抛出。
解答里 N+1 必须真的对每篇调用 `LoadAsync`，否则命令数会停在 1，测试认为你没写出那个缺陷。
`Include` 必须是一条 `LEFT JOIN`。
拆分必须 `AsSplitQuery`。
投影必须 `Select` 标题，不能先载入实体再挑字符串。

计数器要包住这次调用，并且事先 `Reset`。
断言写在调用之后。
不要断言「小于 10」这种上限。
4、1、2 是精确的。

## 常见错误

- 只看第一页很快，标签一多就成了 1+N。用计数器把条数钉死。
- 空库上断言拆分查询一定是 2。没有父行时这里是 1。
- 用 `Include` 把整行日志和所有列都拉回来，调用方只读标题。投影更小。
- 把 `LEFT JOIN` 读成「标签一定存在」。左连接留得住没有标签的日志。

## 可运行的例子

`DataDemo` 依次打印 `NPLUS1`、`INCLUDE` 和 `SPLIT commands=2`。三段用的是同一批三篇日志。

## 检查点

1. 三篇日志的 N+1 是几条命令？
2. `Include` 的连接是哪一种？
3. 空库的拆分查询为什么不是 2？
4. 投影为什么不含 `Origin_Source`？
5. 没有标签的一篇日志，N+1 仍会发标签查询吗？

<details>
<summary>答案</summary>

1. 4。1 条日志加 3 条标签。
2. `LEFT JOIN`。
3. 第一条已经返回零行，提供程序不再发第二条。
4. `Select` 只写了标题。
5. 会。命令数是 2。

</details>
