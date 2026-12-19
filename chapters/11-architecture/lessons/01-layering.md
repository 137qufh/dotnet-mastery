# 分层和依赖方向

这一章要做的决定是：谁可以调用谁。
方向错了，领域模型会认识数据库、HTTP 和 Polly。
换存储就要改领域。
测试领域就要把这些依赖一起拉起来。

三种常见形状，差别在边界划在哪，不在名字。

整洁架构把领域放在中心。
用例（应用层）向内依赖领域。
基础设施在最外，实现应用层的端口，例如 `IEntryStore`。
依赖箭头只指向中心。
`MemoryEntryStore` 实现端口。
`JournalEntry` 不知道这个类存在。

六边形是同一件事的另一个说法。
端口是接口。
适配器是实现。
入站适配器是命令和查询。
出站适配器是内存存储。
没有第二个数据库，所以不必为「六边形」再拆一个进程。

垂直切片按功能切，而不是按技术层切。
`Add` 和 `ListTitles` 可以各自带上自己的类型，而不是所有命令进一个巨型服务。
这一章的 `EntryCommands` 和 `EntryQueries` 就是两条切片，共用同一个端口。
切片多了以后，仍要守住「领域不引用基础设施」。
切片不是许可证。

什么时候这些名字是多余的。
一个进程、三四个类型、没有第二种存储时，硬套四层文件夹只会增加跳转。
仍要守住的是方向：领域不引用外层。
类型少，可以放在同一程序集的不同命名空间里。
`ArchitectureTests` 用 NetArchTest 检查命名空间，不要求四个项目。
多项目在依赖已经乱了之后才有价值，它让编译器拒绝错误的引用。
命名空间测试是同一条规则的轻量形式。
规则先写进测试，再考虑要不要拆项目。

这一章的命名空间是：

- `DotNetMastery.Chapter11.Domain`
- `DotNetMastery.Chapter11.Application`
- `DotNetMastery.Chapter11.Infrastructure`

领域里是 `JournalEntry`、`EntryTitle`、`Result<T>`。
应用里是 `IEntryStore`、`EntryCommands`、`EntryQueries`。
基础设施里是 `MemoryEntryStore`。
熔断、缓存、追踪不在领域里。
它们是出站调用失败之后才需要的机制。
`JournalBreaker` 在 `Resilience` 命名空间。
`StampedeCache` 在 `Caching`。
`TraceHop` 在 `Telemetry`。
领域创建一篇日志时，不打开电路，也不写缓存。

## 一次添加走过的类型

`EntryCommands.Add` 在应用层。
它向商店要 `NextId`，得到 1。
然后调用 `JournalEntry.Create`。
创建成功才 `store.Add`。
`MemoryEntryStore` 把对象放进列表。
`EntryQueries.ListTitles` 再把标题抄出来。
这条路径上，领域方法的参数只有整数和字符串。
没有 `HttpClient`，没有 `ResiliencePipeline`，没有 `DbContext`。

如果有人在 `JournalEntry` 上加一个 `MemoryEntryStore` 字段，NetArchTest 会失败。
失败消息里会出现 `JournalEntry`。
修法是把字段挪走，不是把测试改成 `IsSuccessful` 可以为 false。

整洁架构在这里的代价是多一个接口。
好处是 `CqrsTests` 不用数据库。
六边形的「端口」就是这个接口。
垂直切片如果以后把添加和列表拆成两个文件夹，接口仍只有一个，否则两套商店会各写各的标题。

类型少的时候，三个命名空间已经够用。
等基础设施出现第二种实现（SQLite 和内存同时要测），再把基础设施放进单独的项目。
那时编译器会替 NetArchTest 拒绝领域对它的引用。
现在先让测试红，再谈项目文件。

对照三种切法，这一章实际选的是：

| 说法 | 这一章落在哪 | 没有做的事 |
| --- | --- | --- |
| 整洁架构 | 领域在中心，端口在应用层 | 没有单独的领域项目 |
| 六边形 | `IEntryStore` 是出站端口 | 没有第二个适配器进程 |
| 垂直切片 | `EntryCommands` 和 `EntryQueries` | 没有按功能拆程序集 |

三种说法可以同时成立。
冲突只发生在有人用其中一个名字去跳过方向。
「我们是垂直切片」不能成为领域引用 `MemoryEntryStore` 的理由。

## 常见错误

- 为了「看起来像整洁架构」把三个类型拆成三个进程。
- 领域项目引用 EF 或 Polly，然后说端口在应用层。
- 垂直切片里每个切片都直接 new 一个 `HttpClient`。
- 只有命名空间、没有测试。重命名一次，方向就没了。
- 把熔断器放进 `JournalEntry.Create`。创建失败是 `Result`，不是出站故障。

## 练习

先读 `solutions/ch11` 里三个命名空间的文件，再写 `exercises/ch11`。
`Domain.cs` 不要 `using` 应用层或基础设施。
`Application.cs` 可以看见领域，不能看见 `MemoryEntryStore`。
`Infrastructure.cs` 实现 `IEntryStore`，所以必须看见应用层。

`ArchitectureTests` 在练习模式也会跑。
桩的方法体是抛出，类型引用仍在签名和字段上。
`MemoryEntryStore` 仍实现 `IEntryStore`。
所以「基础设施依赖应用层」在练习编译成功之后就成立。
领域文件若为了少写全名而加上基础设施的 using，测试会红。

## 可运行的例子

`ArchitectureDemo` 创建一条领域日志，打印 `entry=ship events=1`。
它不启动基础设施。
依赖方向的失败会让 `ArchitectureTests` 变红，不靠示例的退出码。

```bash
dotnet run --project chapters/11-architecture/examples/ArchitectureDemo -c Release
dotnet test --project chapters/11-architecture/tests/Ch11.Tests.csproj -c Release -p:CourseMode=Solution
```

## 检查点

1. 领域可以引用 `IEntryStore` 吗？
2. 垂直切片和分层冲突吗？
3. 什么时候不值得拆项目？
4. 谁实现 `IEntryStore`？
5. 规则靠什么保持？
6. 熔断器属于哪一层？

<details>
<summary>答案</summary>

1. 不可以。端口在应用层。领域只知道自己的类型。
2. 不冲突。切片是功能的切法，方向仍是向内。
3. 类型很少、只有一种存储时。命名空间加测试就够。
4. `MemoryEntryStore`，在基础设施命名空间。
5. NetArchTest 检查命名空间依赖。失败的类型名会进断言消息。
6. 出站弹性，不在领域里。领域失败走 `Result`。

</details>
