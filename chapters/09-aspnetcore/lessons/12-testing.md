# 用 WebApplicationFactory 做集成测试

单元测试直接 new `JournalStore` 和 `EntryGate`。
它们不监听端口。
管道、JWT、CORS 和 OpenAPI 必须走宿主。
`WebApplicationFactory<Program>` 执行解决方案（或练习）里的 `Main` 所建成的应用，并把 Kestrel 换成 TestServer。
`JournalFactory` 在这之上加上测试要改的配置：签名密钥、标题上限、事件间隔、假时钟、`HoldGate`。

`ConfigureAppConfiguration` 把内存键加在最后，所以它们盖过默认值。
`ConfigureTestServices` 在应用自己的 `AddSingleton` 之后运行。
替换 `TimeProvider` 时要先 `RemoveAll<TimeProvider>()`，否则限流器仍可能解析到 `TimeProvider.System`。
`HoldGate` 只在需要把第一个 `POST` 停住时注册。
生产的 `Build` 不注册它，端点里 `GetService` 得到 null，创建不会等待。

## 令牌怎么放进客户端

`JournalTokens.Create` 用和宿主相同的密钥签名。
`ClientFor("ada")` 把 `Authorization: Bearer` 设成默认头。
这是真实验证路径：坏串是 401，`sub` 变成 `owner`。
另一条路径是测试里替换认证方案，让处理器直接摆一个 `ClaimsPrincipal`。
本章没有那样做。
密钥是测试常量，签一张真令牌比假方案少一个只在测试里存在的认证处理器。
假方案适合密钥根本不该出现在测试进程的时候。
这里密钥本来就是测试配置的一部分。

`CreateClient()` 会启动宿主，用来发请求。
选项不合法时不要靠它取异常。
`DeferredHost.StartAsync` 可能在 `Run` 释放宿主之后再解析服务，把 `OptionsValidationException` 换成 `ObjectDisposedException`。
那几条测试对 `Build` 的结果调用 `StartAsync`。

## 不要把集成测试写成睡眠

假时钟、`HoldGate`、`StreamProbe.First` 和 `WaitForJoiner` 都是为了让等待变成可观察的信号。
取消用的是 `CancellationToken`，不是一段时间之后「大概写完了」。
gRPC 和 SignalR 走 `Server.CreateHandler()`，和 HTTP 客户端同一个 TestServer。
SignalR 限定长轮询。
全套在本机大约三秒，没有一条 `Thread.Sleep`。

练习模式引用 `exercises/ch09`。
`Build`、`EntryGate` 和存储的方法体都是 `NotImplementedException`。
套件因此失败，自检脚本要的就是非零退出码。
工厂类型在测试项目里，不在练习里，所以练习模式仍能编译测试，只是一调用产品代码就失败。

`ApiDemo` 不使用工厂。
它 `StartAsync` 一个真实的 Kestrel，打印状态行，再 `StopAsync`。
两种入口共用 `JournalApplication.Build`。
工厂测试锁状态码和 JSON 片段。
示例锁进程退出码，并把同一批状态行留给人读。

## 工厂实际盖住的键

`JournalFactory` 的默认是：

- `Journal:SigningKey` = `0123456789abcdef0123456789abcdef`
- `Journal:MaxTitleLength` = `80`
- `Journal:EventInterval` = `00:00:00`

短密钥、上限 0、负间隔各自改一项，用来触发 `ValidateOnStart`。
断开测试把间隔改成 `01:00:00` 并换上 `FakeTimeProvider`，起点 `2026-12-05T08:00:00Z`。
限流测试用同一个假时钟，但是间隔保持 0，这样每次 `GET /events` 自己会结束，许可仍按请求计数。
两套配置不能合成一个工厂实例。
一个要停在 `Delay` 上等取消，一个要连续打完三次请求。

`ClientFor` 只给需要登录的调用设置默认头。
`/health`、预检、目录、事件和 OpenAPI 用没有默认头的 `CreateClient()`。
如果所有客户端都带令牌，匿名分支就没有被测到。
`CourseMode=Solution` 引用 `solutions/ch09`。
不传时引用 `exercises/ch09`，`Build` 抛 `NotImplementedException`，套件非零退出。
两条项目的程序集名都是 `DotNetMastery.Chapter09`，公开签名一致，练习的方法体只有抛出。
自检比较的是源文件上的签名，不是测试项目此刻引用了哪一边。
因此可以在不改测试的情况下切换。
工厂类住在测试项目里，练习和解答都不必知道 `WebApplicationFactory`。

## 常见错误

- 在 `ConfigureServices` 里再 `AddSingleton<TimeProvider>`，不移除原来的注册。解析到哪一个不确定。
- 集成测试绑定固定端口，和示例或另一个测试类抢。
- 用假认证方案通过之后，就不再测一张签名错误的 JWT。两条都要有。
- 把 `CreateClient` 的启动异常吃掉，再断言响应是 500。`ValidateOnStart` 的失败不是一条响应。
- 在练习项目里把方法写成空实现让测试变绿。桩必须抛，套件必须失败。

## 练习

测试项目 `Ch09.Tests.csproj` 用 `CourseMode` 在两个 `ProjectReference` 之间切换。
`JournalFactory` 只存在于测试程序集。
你在练习里实现 `EntryGate` 和 `TitleRules` 时，可以先跑 `GateTests` 和 `TitleTests`，它们不启动宿主。
管道测试会调用 `Build`。
在 `Build` 仍抛出时，那些测试失败是正常的，不要把断言改成接受 `NotImplementedException`。
`xunit.runner.json` 只放了架构声明。
测试名里的下划线靠仓库对测试目录关闭 CA1707，测试项目再显式 `NoWarn` 了 CA1707 和 CA1711。
`xunit.runner.json` 没有关闭并行。
每个测试自己 `new JournalFactory`，不共享可变的静态存储。
练习模式下仍有个别不调用产品方法的断言可以通过，例如只读 `JournalTokens` 的常量。
套件整体仍然非零退出。
不要为了让那几条也失败而把常量比较改掉。

## 可运行的例子

```bash
dotnet test --project chapters/09-aspnetcore/tests/Ch09.Tests.csproj -c Release -p:CourseMode=Solution
dotnet run --project chapters/09-aspnetcore/examples/ApiDemo -c Release
```

不传 `CourseMode` 时测试引用练习，套件失败。

## 检查点

1. 工厂替换了服务器的哪一部分？
2. 为什么替换时钟要先 `RemoveAll`？
3. 本章的令牌是假方案还是真签名？
4. `ValidateOnStart` 失败时客户端存在吗？
5. 练习模式怎样仍然编译测试？

<details>
<summary>答案</summary>

1. 用 TestServer 代替 Kestrel。管道仍是 `JournalApplication` 的那条。
2. 否则容器里有两个 `TimeProvider`，限流器可能还是系统时钟。
3. 真签名。密钥是测试配置，坏令牌另有一条 401。
4. 这些测试不调用 `CreateClient`。`StartAsync` 直接抛 `OptionsValidationException`。
5. 测试项目始终编译。产品方法在练习里抛 `NotImplementedException`。

</details>
