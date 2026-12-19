# Result 和异常

预期失败用 `Result<T>`。
缺陷和调用错误用异常。

`Result<T>` 有 `IsSuccess`、`Value`、`Error`。
成功时 `Error` 是 null。
失败时 `IsSuccess` 是 false，`Error` 是一句给人看的说明。
`EntryTitle.Parse("  ")` 的错误是 `Title is required.`。
调用方看 `IsSuccess`，不抓异常。

跨层的约定是：

- 领域和命令返回 `Result`。空标题、缺主人、找不到编号，都是结果。
- `ArgumentNullException` 留给 null 参数。`EntryCommands.Add(null!, ...)` 抛这个，因为没有商店可写。
- `InvalidOperationException` 留给依赖坏了。熔断器把这种异常算作失败。
- `ArgumentException` 不算熔断失败。四次 `ArgumentException` 之后，下一次调用仍然成功。断路器只统计它声明要处理的异常。

不要在应用层把 `Result` 再包成异常，然后在接口层把异常拆回 `Result`。
那一来一回只增加栈。
HTTP 那一层如果要 400，读 `Error` 再映射。
这一章不启动 Kestrel。
映射留在边界，规则留在领域。

`EntryCommands.Rename` 找不到编号时返回 `Entry was not found.`。
它不抛 `KeyNotFoundException`。
找不到是预期的。
调用方可以把它变成 404。
那是第 9 章的选择，不是领域的选择。

`Result<T>` 是只读记录结构。
静态工厂不放在泛型类型上。
`Results.Success` 和 `Results.Failure` 在非泛型的 `Results` 里。
分析器把泛型类型上的静态成员当成 CA1000。
调用方写 `Results.Success(3)`，不写 `Result<int>.Success(3)`。

## 四条路径不要混

空标题：`IsSuccess` 为 false，`Error` 是 `Title is required.`。
不抛。
null 商店：`Add` 在用商店之前抛 `ArgumentNullException`。
不返回 `Result`。
依赖失败：动作抛 `InvalidOperationException`。
熔断器记下这一次。
编程错误：`ArgumentException` 穿过熔断器，不改变电路。

`Results.Success(3)` 的 `Error` 是 null，`Value` 是 3。
`Results.Failure<string>("nope")` 的 `IsSuccess` 是 false。
`Failure(" ")` 抛 `ArgumentException`。
错误说明本身不能是空白，否则调用方没有句子可以显示。

命令把领域的 `Error` 原样交出去。
`Add` 失败时不调用 `store.Add`。
所以失败结果和空列表是一起出现的。
不要在失败分支里塞一条编号为 0 的占位。
`Id must be positive` 就是为了挡住那个占位。

应用层不捕获 `InvalidOperationException` 来改成 `Result`。
那是基础设施的失败，交给熔断和重试。
领域的 `Result` 到不了那一层，因为标题在进商店之前已经检查完了。

失败的 `Result` 不要读 `Value`。
`JournalEntry.Create` 失败时 `Value` 是 null。
`Add` 先看 `IsSuccess`，再取 `Value.Id`。
成功的标题解析之后，`Value.Text` 才是去掉空白的文本。

重命名失败时，`Error` 仍是标题规则那一句。
81 个 `z` 的消息是 `Title must be 1..80 characters.`。
聚合上的标题不变。
这和「找不到编号」是两种失败，消息不同，调用方可以分开处理。

## 常见错误

- 所有失败都抛异常。测试只能 `Throws`，调用方很难组合。
- 所有失败都是 `Result`，包括 null 参数。null 是缺陷，应该响。
- 熔断器把 `ArgumentException` 也算失败。编程错误会把电路打开。
- 失败的 `Result` 仍使用 `Value`。先看 `IsSuccess`。
- 在 `Result<T>` 上放静态 `Success`。警告会当成错误。

## 练习

`Result<T>`、`Results`、`EntryTitle`、`JournalEntry` 在 `exercises/ch11/Domain.cs`。
练习里的方法只有 `throw new NotImplementedException();`。
`IsSuccess` 是自动属性。
不要在 getter 里写判断。
自检不允许访问器有方法体。

`EntryCommands` 在应用层文件里。
它把领域的错误原样返回。
你如果在命令里把失败改成抛 `InvalidOperationException`，`CqrsTests` 的失败添加会变成异常，列表测试也走不到。

熔断那一侧不要捕获 `Result`。
`IGate` 只看见动作抛出的异常。
领域失败根本不会调用那个动作。

`Results.Failure` 先检查错误文本。
空白说明是调用方的错，所以抛，不返回一个「失败的失败」。

## 可运行的例子

示例只走成功路径，打印 `entry=ship events=1`。
失败路径在 `DomainTests` 和 `CqrsTests`，消息是固定字符串。

## 检查点

1. 空标题是异常还是 `Result`？
2. null 商店是哪一种？
3. 找不到编号的重命名返回什么？
4. 哪一种异常会计入熔断？
5. 为什么不在领域里返回 400？
6. 为什么工厂在 `Results` 上，不在 `Result<T>` 上？

<details>
<summary>答案</summary>

1. `Result`，错误是 `Title is required.`。
2. `ArgumentNullException`。
3. `Entry was not found.`。
4. `InvalidOperationException`。`ArgumentException` 不计。
5. 状态码是 HTTP 边界的事。领域只说明为什么不行。
6. 泛型类型上的静态成员会触发 CA1000。非泛型的 `Results` 避开它。

</details>
