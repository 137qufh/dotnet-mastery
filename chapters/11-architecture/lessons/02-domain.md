# 聚合、不变量和领域事件

第 2 章把非法输入收成封闭的类型。
这一章把同一件事放回日志：标题不是任意字符串，主人不是空白。

聚合是一组必须一起保持不变量的对象。
这里的聚合很瘦：一篇 `JournalEntry`。
编号、主人、标题在 `Create` 里一起检查。
编号小于等于 0，结果是 `Id must be positive.`，不会抛异常。
主人空白，结果是 `Owner is required.`。
标题走 `EntryTitle.Parse`。

值对象是没有身份的值。
`EntryTitle` 只有 `Text`。
两篇日志可以有相同的标题文本，它们仍是两篇，因为身份在 `Id` 上。
解析会去掉两端空白。
`" ada "` 存成 `ada`。
80 个字符可以通过。
81 个字符失败，消息是 `Title must be 1..80 characters.`。
含换行失败，消息是 `Title must not contain a newline.`。
这些失败是预期输入，不是缺陷。
所以它们是 `Result`，不是异常。
`Results.Failure` 若收到空白错误文本，仍抛 `ArgumentException`。
那是调用错误，不是用户输入。

领域事件表示「已经发生」。
`Create` 成功时，`DomainEvents` 里有一条 `EntryAdded`，带编号、主人和标题。
`Rename` 成功再追加一条。
失败的重命名不追加，标题保持 `ship`。
事件是聚合上的列表，不是已经发出去的消息。
发出去是应用层或基础设施的事。
第 10 章的发件箱是「发出去」的一种做法。
这里先让事件出现在对象上，测试数得清。

不变量要在聚合的方法里，不要在处理器里复制一遍再在聚合里复制一遍。
`EntryCommands.Add` 只调用 `JournalEntry.Create`。
标题规则只有 `EntryTitle.Parse` 一处。

## 解析的几条具体结果

`EntryTitle.Parse("  ")` 失败，因为空白在去掉之后没有剩下字符。
`Parse("\n")` 同样先被看成空白，错误仍是 `Title is required.`。
`Parse("a\nb")` 去掉两端空白后仍含换行，错误才是换行那一句。
`Parse("a\rb")` 也是换行那一句。
80 个 `b` 成功。
81 个 `b` 失败。
这些字符串在 `DomainTests` 和 `TableTests` 里，不是文档里的想象。

`JournalEntry.Create(1, " ada ", "ship")` 的主人是 `ada`，标题是 `ship`，事件一条。
`Create(0, "ada", "ship")` 和 `Create(-3, "ada", "ship")` 都是 `Id must be positive.`。
不会先去解析标题。
编号不合法时，后面的规则不必再跑。

`Rename("ship")` 即使文本没变，也会再追加一条 `EntryAdded`。
事件表示这次调用认为发生了一次命名，不是「标题字符串变了」。
如果产品要忽略无变化，那是另一条规则，现在的测试锁的是「再追加一条」。

领域事件的列表是公开的，测试能数。
不要在 `Create` 里清空它。
调用方如果要发布，读完再决定。
发布失败不应该让 `Create` 变成失败。
行已经在内存里建好了。
发出去是下一步。

`EntryAdded` 是只读记录。
它带 `Id`、`Owner`、`Title`。
`Create(6, "bea", "note")` 的那一条，主人是 `bea`，标题是 `note`。
事件不带时间戳。
这一章用假时钟测熔断和缓存，领域事件本身不看时钟。

聚合的构造函数是私有的。
外面不能 `new JournalEntry(...)` 绕过检查。
`Create` 是唯一的入口。
`Rename` 是唯一改标题的入口。
`Title` 的 setter 是私有的，列表测试读得到，外面写不进去。

## 常见错误

- 用异常表示空标题。调用方分不清「用户没填」和「空引用」。
- 把 `EntryAdded` 直接写成已投递。列表里有事件，只说明聚合认为它发生了。
- 重命名失败仍改 `Title`。失败路径必须保持原值。
- 在命令里再写一套长度判断，和 `EntryTitle` 各说各的。
- 公开构造函数，让测试或基础设施直接塞一个空标题。

## 练习

`EntryTitle.Parse` 先看空白，再看长度，再看换行。
顺序变了，`"\n"` 会从「必填」变成「换行」。
`TableTests` 把 `""`、空格、制表符和单独的换行都锁成必填。
`a\nb` 和 `a\rb` 才是换行那一句。

`JournalEntry` 的构造函数是私有的。
外面只能 `Create`。
练习里私有构造函数也是 `throw new NotImplementedException();`。
解答里它只赋值。
公开的 `Create` 做检查，再调用它。

事件列表在创建之后就能读。
不要等到 `Rename` 才追加第一条。
`events=1` 是示例对 `Create` 的断言。

`DomainEvents` 是自动属性，初始化成空列表。
自检不允许练习的访问器带方法体。
追加发生在 `Create` 和 `Rename` 里，不在 getter 里。

## 可运行的例子

`ArchitectureDemo` 打印 `entry=ship events=1`。
那条事件来自 `JournalEntry.Create(1, "ada", "ship")`。

## 检查点

1. 80 和 81 个字符分别怎样？
2. 主人 `" ada "` 存成什么？
3. 失败的重命名会追加事件吗？
4. 值对象和实体的身份差在哪？
5. 空白的 `Failure` 消息为什么仍是异常？
6. 标题没变的 `Rename` 会追加事件吗？

<details>
<summary>答案</summary>

1. 80 通过。81 失败，消息是 `Title must be 1..80 characters.`。
2. `ada`。两端空白被去掉。
3. 不会。事件仍是创建时的那一条，标题仍是 `ship`。
4. 标题文本可以重复。`Id` 才区分两篇日志。
5. 那是编程错误。`Results.Failure` 拒绝空白说明。
6. 会。测试锁的是调用成功就追加，不是字符串变了才追加。

</details>
