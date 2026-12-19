# 结构化日志

这一课要做的决定是：日志写什么、什么时候才格式化、哪些值不能进日志。

`LoggerMessage` 源生成器把模板和参数分开。
`JournalLog.WriteAdded` 调用生成的 `Added`。
模板是 `Added entry {EntryId} for {Owner}`。
`DiagnosticsDemo` 在 Information 打开时打印：

```text
log=Added entry 1 for ada
```

参数 `1` 和 `ada` 留在结构化字段里。
后面的收集器可以按 `Owner` 过滤，而不用解析一整句中文或英文。

作用域用 `BeginScope`。
`LoggingTests` 先写入 `scope:entry-4`，再写添加日志。
作用域说明这一条日志属于哪一次操作。
它不是另一套日志框架。

级别是开关。
`ListLogger` 的最低级别是 Warning 时，`WriteAdded` 不留下任何行。
`WriteRejected` 是 Warning，所以仍会写下原因。
`IsEnabled(Information)` 在最低级别为 Warning 时是 false。
`None` 永远不算启用。

插值字符串在这次测量里不会因为级别关闭而跳过。
探针把最低级别设成 Warning，`IsEnabled(Information)` 是 false。
然后执行 `logger.LogInformation($"added {NextInterpolated()}")`。
`NextInterpolated` 仍被调用了一次。
结构化写法 `LogInformation("added {Title}", NextStructured())` 也调用了一次。
`LoggerMessage` 的参数同样由调用方先算出来，计数也是 1。
所以「级别关了就不会求值」在这套 .NET 11 日志扩展上不成立。
插值的真正损失是：洞先被格式化成一整句，结构化字段没了。
`FormatInterpolated` 把这件事写成可测的函数。
示例打印 `interpolated=added ship x holes=1`。

机密不能进日志。
`SecretRedactor.Mask` 把非空值收成 `***`。
null 和空字符串收成空。
名字里带 `token`、`password`、`secret`、`authorization` 的，算敏感，大小写不敏感。
`Owner` 和 `Title` 不是敏感名。
日志可以写主人，不能写令牌。

## 这次测到的求值

最低级别 Warning。
插值洞调用次数 1。
结构化参数调用次数 1。
`LoggerMessage` 参数调用次数 1。
三条路径都在级别关闭时求了值。
差别在留下的文本：插值只剩一句话，另外两条还能带字段名。
生成器仍然值得用，因为它固定事件编号、级别和模板。
它不替调用方跳过昂贵的参数计算。
昂贵的参数要先看 `IsEnabled`，再决定算不算。

`WriteAdded` 拒绝空白主人。
`WriteRejected` 拒绝空白原因。
null 日志器抛 `ArgumentNullException`。
这些是调用错误，不是业务上的「这条日志被级别滤掉」。

## 模板和字段

`WriteAdded` 的模板固定，调用方只传编号和主人。
换一个调用点，事件编号仍是 1201。
收集器可以按事件编号统计，而不靠句子是否被翻译过。
`WriteRejected` 的事件编号是 1202，级别是 Warning。
两条日志不要共用一个模板。
拒绝的原因和添加的主人不是同一种字段。

`ListLogger` 把格式化后的句子留下来，供测试断言。
它不是生产日志提供者。
生产用控制台或 JSON 提供者。
这一课锁的是：级别过滤、作用域行、敏感值被遮住。

空白的敏感名会抛出。
`IsSensitiveName` 不接受空字符串。

## 常见错误

- 用 `$"..."` 当日志模板。字段名消失，级别关闭时洞仍会求值。
- 把令牌写进 `Owner` 旁边的同一行。
- 最低级别已经是 Warning，却假设 Information 的参数不会被计算。
- 作用域里放密码。作用域也会被写出去。
- 每个调用点手写一句不同的模板。事件编号对不上。

## 练习

`SecretRedactor`、`JournalLog`、`ListLogger` 在 `exercises/ch12/Logging.cs`。
`Added` 和 `Rejected` 是 `LoggerMessage` 分部方法，没有方法体。
包装方法 `WriteAdded` 和 `WriteRejected` 在练习里只抛出。
`ListLogger` 的 `Lines` 是自动属性。
不要在 getter 里拼字符串。

## 可运行的例子

```bash
dotnet run --project chapters/12-diagnostics-deploy/examples/DiagnosticsDemo -c Release
```

成功时能看到 `log=Added entry 1 for ada` 和 `interpolated=added ship x holes=1`。
最后一行是 `DiagnosticsDemo: ok`。

## 检查点

1. 示例里添加日志的那一行是什么？
2. 最低级别是 Warning 时，`WriteAdded` 会留下行吗？
3. 这次测量里，级别关闭后插值洞调用了几次？
4. `Mask("secret-token")` 返回什么？
5. 为什么还要用 `LoggerMessage`？

<details>
<summary>答案</summary>

1. `Added entry 1 for ada`。
2. 不会。Information 低于 Warning。
3. 1 次。洞在调用日志方法之前就求值了。
4. `***`。
5. 它固定事件编号、级别和带字段名的模板。它不负责跳过参数求值。

</details>
