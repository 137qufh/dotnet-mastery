# 乐观并发

两个上下文读到同一篇日志，版本都是 0。第一个把标题改成 `alpha` 并保存。`SaveChanges` 先把版本改成 1，再发更新：`WHERE` 里的版本是读到的 0，`SET` 里的版本是 1。第二个上下文仍握着版本 0，标题想写成 `beta`。它也把内存里的版本改成 1，但数据库里的行已经是版本 1，`WHERE Version = 0` 匹配 0 行。异常是：

```text
DbUpdateConcurrencyException
The database operation was expected to affect 1 row(s), but actually affected 0 row(s); data may have been modified or deleted since entities were loaded.
```

这不是数据库锁。SQLite 上这个整数令牌是我们自己的列，`IsConcurrencyToken` 让 EF 把它放进 `WHERE`。没有人在 `SaveChanges` 里递增的话，两边的版本都停留在 0，第二次保存会成功，第一个标题被悄悄盖掉。那才是丢失更新。递增必须发生在保存之前，并且用的是原始值做条件。

`EntryWriter.Merge` 接住这个异常，`Reload` 把库里的 `alpha` 和版本 1 读回来，再把标题写成 `alpha|beta`，第二次保存把版本推到 2。两个上下文没有用线程去抢。顺序是确定的：先保存赢家，再让输家保存并合并。测试不睡眠。

输家想写的标题如果和库里已经一样，是 `alpha` 对 `alpha`，就不追加竖线，结果仍是 `alpha`。没有冲突时，合并就是一次普通保存，标题变成传入值，版本从 0 到 1。

`ExecuteUpdate` 不改版本。批量改过标签之后，跟踪器里的版本仍是 0，和库一致，直到有人用 `SaveChanges` 改别的列。不要在批量语句里假设令牌已经前进。SQL Server 的 `rowversion` 会在任何更新时由数据库改写，包括你没经过 EF 的更新。这里的整数没有那种行为。

## 版本在哪一刻变化

读到的版本是 0。
这是插入时留下的，不是并发失败之后的值。
第一个上下文赋值 `alpha`。
`SaveChanges` 里 `BumpVersions` 先把实体的 `Version` 改成 1，再把原始值 0 放进 `WHERE`，把当前值 1 放进 `SET`。
数据库里的行变成标题 `alpha`、版本 1。
第二个上下文的原始值仍是它加载时的 0。
它也把内存版本改成 1，但条件对不上。
异常抛出时，第二个上下文里的标题还是你赋的 `beta`，库里仍是 `alpha`。
`Reload` 用库里的行覆盖内存：标题回到 `alpha`，原始版本变成 1。
这时再把标题设成 `alpha|beta` 并保存，条件是版本 1，`SET` 里的版本是 2。

竖线是这一章的合并规则，不是框架的。
换一种产品规则，就换 `Merge` 里那一行拼接。
测试锁的是这个规则：不同标题拼起来，相同标题不拼。
没有冲突的保存不进 `catch`，标题就是传入的 `shipped`，版本是 1。

两个上下文共用内存库的连接字符串，各自 `Create`。
它们不是池里的同一个实例。
如果是同一个实例，第二次读取会因为标识映射直接拿到已经改成 `alpha` 的对象，根本不会带着版本 0 去更新。
竞态要两个跟踪器。
池那一课的复用不能拿来做这个测试。

线程会把 SQLite 的锁卷进来。
写者持有事务时，另一个连接是错误 5 或错误 6，而不是这条 0 行异常。
0 行异常只有在两边都成功读到旧版本、又先后提交时出现。
测试把这个顺序写死。
`DbUpdateConcurrencyException` 的消息用 `Contains` 锁住 `expected to affect 1 row(s), but actually affected 0 row(s)`。
后面的文档链接不锁。

## 练习

`EntryWriter.Merge` 先把传入标题赋上，再 `SaveChanges`。
只有 `DbUpdateConcurrencyException` 才 `Reload` 并可能拼接。
别的异常继续抛。
数据库没了、连接断了，不应该被合并逻辑吞掉。

拼接用序号比较，`StringComparison.Ordinal`。
`Alpha` 和 `alpha` 是不同的标题，会变成 `Alpha|alpha`。
这一章的测试用小写，没有做文化比较。
不要换成 `CurrentCulture`。
CI 的文化不是合同的一部分。

赢家和输家必须是两个 `JournalContext`。
同一个实例上改两次标题再保存，第二次不是冲突，版本只是继续加。
`Merge_without_a_conflict_stores_the_incoming_title` 就是这条路径。

## 常见错误

- 捕获 `DbUpdateConcurrencyException` 之后什么都不做就返回成功。输家的标题没写上，调用方却以为写上了。
- 冲突后不 `Reload` 就再保存。原始版本仍是 0，更新还是匹配 0 行。
- 用两个线程同时 `SaveChanges` 来「制造竞态」。SQLite 会把其中一个堵在锁上，测试就开始跟超时走。确定的交错已经能证明令牌。
- 把批量更新当成也会递增版本。它不会。

`ExecuteUpdate` 改标签时版本停在 0。
随后若有人用跟踪器保存标题，`WHERE` 里的版本仍从 0 起步，和库里的 0 对得上，保存会成功并把版本加成 1。
这不是冲突。
冲突只出现在另一个上下文已经把版本写成 1 之后。
批量语句和令牌是两条时间线。
测试把它们拆开，避免一条断言同时要求「标签变了」和「第二次保存必须失败」。

消息里的「1 row(s)」来自 EF 期望更新一行。
如果 `WHERE` 匹配到多行，数字会变。
主键保证这里是一行。
不要把消息改成只比较异常类型而丢掉「0 row(s)」。
类型对了、原因错了（比如外键失败被包进别的异常）时，这段文字能把它们分开。

## 可运行的例子

`DataDemo` 打印：

```text
CONFLICT:
The database operation was expected to affect 1 row(s), but actually affected 0 row(s); data may have been modified or deleted since entities were loaded.
MERGED alpha|beta
```

## 检查点

1. 第二次保存为什么影响 0 行？
2. 合并之后的标题和版本是什么？
3. 两边想写的标题相同时，结果是什么？
4. 为什么不用两个线程？
5. 令牌和 SQL Server 的 `rowversion` 差在哪？

<details>
<summary>答案</summary>

1. 第一个保存已经把版本改成 1，第二个的 `WHERE` 仍要求 0。
2. `alpha|beta`，版本 2。
3. 保持 `alpha`，不追加。
4. 锁会把时间拉进来。先保存再合并，结果是确定的。
5. 这里要自己在 `SaveChanges` 里加一。`rowversion` 由数据库在更新时改写。批量更新也不会推动这个整数。

</details>
