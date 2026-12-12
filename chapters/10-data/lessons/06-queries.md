# 查询：翻译、客户端计算和编译查询

能翻译的表达式变成 SQL。`Title.Length` 是 SQLite 的 `length`：

```text
LENGTH:
SELECT "e"."Title"
FROM "Entries" AS "e"
WHERE NOT ("e"."Archived") AND length("e"."Title") > @length
ORDER BY "e"."Id"
```

`@length` 是方法参数。写死在 lambda 里的 `3` 会变成字面量 `> 3`。两种都翻译。`ship` 长 4，`no` 长 2，阈值 3 只留下 `ship`。

翻译不了的方法不会悄悄在客户端跑。EF Core 3 之后的默认是抛异常。`TitleRules.OddLength` 是普通的 C# 方法，`CountOddTitles` 得到 `InvalidOperationException`。`DataDemo` 打出的那一行是：

```text
.Count(j => TitleRules.OddLength(j.Title))' could not be translated. Additional information: Translation of method 'DotNetMastery.Chapter10.TitleRules.OddLength' failed.
```

完整消息还指向自定义函数的文档，并建议 `AsEnumerable`。`AsEnumerable` 会把整表拉进进程再过滤。日志表一大，这就是把数据库当成文件读。这一章不那么写。奇数长度如果真的要在库里算，就写成 `length("Title") % 2`，让它留在 SQL 里。

编译查询把翻译做一次。签名里的参数是 `EntryId`，不是在树里 `new EntryId(整数)`。后一种形状在这次 SDK 上翻译失败，异常同样是「could not be translated」。成功的形状是 `entry.Id == id`，`id` 的类型已经是 `EntryId`。转换器把这个参数写成整数。找不到时返回 null，不会抛。

每条 EF 查询都带着 `NOT ("e"."Archived")`。这不是你在 `Where` 里写的，是模型上的过滤器。忽略它去对照手写 SQL，行数会对不上。

## 参数和常量不是同一种 SQL

`TitlesLongerThan` 的阈值是参数，所以文本里是 `@length`。
`DataDemo` 传入 1。
`ship` 长 4，大于 1，会留下。
`no` 长 2，阈值 3 时留下 `ship`、丢掉 `no`。
阈值 0、1、2、3 对单独一篇 `ship` 都返回一行。
阈值 4 及更大返回空。
`Length` 的比较在数据库里做，测试看的是返回个数，也看命令文本里有 `length("e"."Title")`。
没有这个函数名，就说明被拉回内存算了。

`FilterSql` 的主人和日期也是变量。
`ToQueryString` 因此先打印：

```text
.param set @owner 'ada'
.param set @day '2026-12-05'
```

再打印 `WHERE ... = @owner AND ... = @day`。
早先把 `"ada"` 直接写进 lambda 时，字面会进 `WHERE`。
两种都能执行。
课文引用示例，示例用的是参数形式。
测试只要求整段文本里同时出现 `'ada'`、`'2026-12-05'` 和 `NOT ("e"."Archived")`。
它们现在在 `.param set` 行和 `WHERE` 行里，断言仍然成立。

编译查询找不到 `EntryId(9)` 时返回 null。
找到 `1` 时标题是 `ship`，除非这个上下文已经把该实例改脏，上一课说过。
取消标记如果已经取消，`FindCompiled` 在调用编译委托之前抛 `OperationCanceledException`。
它不把取消标记传进 EF 的编译委托。
这次的重载没有把标记放进查询树。
取消只挡住「还没开始的查找」，挡不住已经在数据库里跑的那条。
长查询要取消，得用带标记的 `ToListAsync`，而不是这条编译路径。

`CountOddTitles` 的异常文本里，方法的全名是 `DotNetMastery.Chapter10.TitleRules.OddLength`。
测试用 `Contains` 锁住 `could not be translated` 和 `TitleRules.OddLength`。
不锁整段，因为提供程序会附上文档链接。
链接变了，合同还在。

## 练习

`TitleRules.OddLength` 是普通方法，按字符数的奇偶返回。
`ship` 长 4，是偶数。
`a` 长 1，是奇数。
它被放进 `CountAsync` 的表达式里才会变成翻译失败。
单独调用它不会抛。
`Odd_length_matches_the_remainder` 用十几个字符串锁住这个函数本身。

`JournalQueries.CountOddTitles` 在解答里必须把这个方法放进表达式树。
如果你改成 `e.Title.Length % 2 == 1`，它会翻译成功，异常测试失败。
那是另一条合法的 SQL，但不是这一课要你看见的失败。

## 常见错误

- 捕获翻译异常之后改成 `AsEnumerable`，把整表载入内存。
- 在表达式树里 `new EntryId(n)`。参数直接用 `EntryId`。
- 以为编译查询绕过了跟踪器。上一课已经看到它交还跟踪中的实例。
- 用客户端方法「先能跑起来」。测试锁的是异常类型和 `TitleRules.OddLength` 这段文字，不是一个算出来的奇数个数。

`length` 对 Unicode 标量的处理和 C# `string.Length` 不完全是同一件事。
这一章的夹具全是 ASCII。
`ship` 是 4，两边一致，所以测试能把函数名和返回行数放在一起。
真要按符文计数，先在 SQLite 里单独量，再决定要不要翻译。
不要把 `TitleRules.OddLength` 改成对 `Rune` 的调用还期待它变成 SQL。

## 可运行的例子

`DataDemo` 的 `LENGTH:` 和 `CLIENT:` 两段就是上面的语句和异常第一处关键行。

## 检查点

1. `Title.Length` 在 SQLite 里变成什么函数？
2. 为什么奇数判断抛异常而不是返回个数？
3. 编译查询的参数类型必须是什么？
4. 过滤器里的 `Archived` 是谁加上的？
5. 把 `3` 写成变量和写成常量，SQL 差在哪？

<details>
<summary>答案</summary>

1. `length`。
2. `TitleRules.OddLength` 不能翻译，默认禁止客户端计算。
3. `EntryId`。在树里构造一个新的 `EntryId` 翻译失败。
4. `HasQueryFilter`。
5. 变量是 `@length`。常量可以变成 `> 3`。

</details>
