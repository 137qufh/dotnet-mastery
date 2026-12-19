# CQRS，没有口号

CQRS 是命令和查询分开。
命令改变状态。
查询只读。
它不是两个数据库，也不是事件溯源。

这一章的命令是 `EntryCommands.Add` 和 `EntryCommands.Rename`。
查询是 `EntryQueries.ListTitles`。
两边用同一个 `IEntryStore`。
`Add` 写入之后，`ListTitles` 立刻看见新标题。
`Commands_and_queries_share_one_store` 插入 `ship` 和 `note`，列表就是这两行。
没有投影库要追平，所以没有「读模型延迟」。

分开的好处是签名。
`ListTitles` 返回 `IReadOnlyList<string>`，不能借这个方法去改标题。
`Add` 返回 `Result<int>`，调用方拿到编号或错误。
读方法不返回 `Result`，空列表就是没有行。

什么时候才值得两套存储。
写模型和读模型的形状差很多，而且读可以接受过期。
报表要的列和聚合要守的不变量不是同一组时，再谈同步。
在那之前，两套存储只是两份要一起改的代码。
这一章不建第二份。

命令失败不写存储。
`Add` 收到空白标题时，`ListTitles` 仍是空的。
查询不能用来「修正」一个失败的命令。

CQRS 也不要求消息总线。
命令在进程里调用商店。
查询在同一个进程里读商店。
第 5 章的通道和第 10 章的发件箱是「把已经发生的事交出去」。
那是下一跳，不是把读写拆开的前提。

## 一次往返的具体值

空的 `MemoryEntryStore`，`ListTitles` 是空列表。
`Add(store, "ada", "ship")` 返回编号 1。
再 `Add(store, "bea", "note")` 返回编号 2。
`ListTitles` 是 `["ship", "note"]`，顺序是插入顺序。
`Find(2)` 的标题是 `note`，`Find(1)` 是 `ship`。
两个商店互不影响。
往第一个商店添加，第二个商店的列表仍是空的。
没有静态列表。

`Rename(store, 1, "shipped")` 之后，列表变成 `["shipped"]`。
`Rename(store, 9, "ship")` 的错误是 `Entry was not found.`。
商店里仍然没有编号 9。

查询不分配编号。
`NextId` 只在命令里调用。
如果查询也调用 `NextId`，编号会无故增加。
现在的 `ListTitles` 只读 `Titles()`。

这就是这一章的 CQRS：两个静态类，一个接口，一个实现。
读和写的方法没有共享一个「既能改又能列」的上帝服务。
以后若读模型要预计算，新的查询类型可以不碰 `JournalEntry` 的事件列表。
在那一天到来之前，不要建第二份数据。

`Find` 返回的是商店里的同一个实例。
`Rename` 改的就是这个实例的 `Title`。
列表再读，标题已经是新的。
没有第二份副本要同步。
这是内存商店的性质。
换成数据库之后，命令提交、查询再读，中间才可能有延迟。
这一章还没有那一步。

`Add` 的主人会去掉两端空白。
`" ada "` 存成 `ada`。
标题规则仍走 `EntryTitle`。
命令不自己 Trim 标题，否则和领域各做一次。

## 常见错误

- 把 CQRS 说成必须上消息总线。
- 查询方法里调用 `Rename`。
- 为了演示再做一个永远追不上的读库。
- 命令失败后仍往列表里塞一条占位标题。
- 用静态列表让两个商店看见同一批日志。

## 练习

`IEntryStore` 的四个方法是 `Add`、`Find`、`Titles`、`NextId`。
`MemoryEntryStore` 用列表和从 1 开始的计数器。
不要用静态字段记住上一篇。
两个商店的测试会失败。

`EntryQueries.ListTitles` 不调用 `NextId`。
`EntryCommands.Add` 在创建成功之后才 `Add`。
失败时编号已经从 `NextId` 取走了。
这是当前实现：失败的添加仍消耗一个编号。
测试没有锁「失败不消耗编号」。
它锁的是列表仍为空。
如果你把 `NextId` 挪到成功之后，现有测试仍绿。
那是更好的位置。
不要为了消耗编号而在失败路径写入一篇空日志。

`Rename` 先 `Find`。
找不到就返回结果，不调用领域方法。
找到之后把领域的 `Rename` 结果原样交出去。

## 可运行的例子

示例创建领域对象，不经过命令。
命令和查询的往返在 `CqrsTests`：添加 `ship`，列表是 `["ship"]`，重命名后是 `["shipped"]`。

## 检查点

1. 这一章有几个存储？
2. `ListTitles` 为什么不返回 `Result`？
3. 失败的 `Add` 之后列表里有什么？
4. 什么时候才拆读模型？
5. `Rename` 改的是存储里的哪一个实例？
6. 查询能不能调用 `NextId`？

<details>
<summary>答案</summary>

1. 一个。`MemoryEntryStore`。
2. 没有行就是空列表，不是失败。
3. 什么都没有。
4. 读写形状差很多，而且读可以接受过期。
5. `Find` 返回的那个。`Rename` 改它的 `Title`，列表再读就是新值。
6. 不能。编号只在命令里分配。查询调用它会让编号无故增加。

</details>
