# 检查点

这一章把日志放进一个宿主。
管道的顺序、令牌、问题文档和两种缓存是不同的决定，不要合成「把服务跑起来」。

## 宿主和选项

`ValidateScopes` 在解析 `CaptiveSingleton` 时抛出，文本里同时有 `RequestClock` 和 `CaptiveSingleton`。
关掉检查时，单例留着根上的 clock。
`JournalLimits` 在启动时验证。
短密钥是 `OptionsValidationException`，句子是 `SigningKey must be at least 32 bytes.`
监视器要等配置 `Reload` 才从 40 变成 12。
存储每次 `Add` 读 `CurrentValue`，不把上限抄进字段。

1. 为什么 captive dependency 在生产环境关掉检查之后仍然是错的？

## 管道和端点

CORS 在认证之前，预检是 204，带来源和允许的头，没有 `WWW-Authenticate`。
幂等中间件在授权之后，所以 401 不会被重放。
同一主体的同一把键得到同一个 `Location`，并发时工厂只跑一次。
`TypedResults.Created` 写下 `/entries/1`。
`owner` 来自 `sub`。
组上的过滤器和标题规则不是同一件事。

2. 陌生人用空白标题去改别人的条目，为什么必须是 404 而不是 400？

## 失败的形状

空白标题的 HTTP 正文是 `application/problem+json`，`type` 指向 RFC 9110 的 400 那一节，`detail` 是 `Title is required.`
401 的正文是空的，头是 Bearer 挑战。
Hidden 和 Missing 都是 404。
gRPC 把同一条标题规则收成 `InvalidArgument`。

3. 为什么不把 401 也包成 Problem 文档？

## 限流、缓存、文档、流

`FixedWindowRateLimiterOptions` 没有 `TimeProvider`。
`ClockWindowLimiter` 在 59 秒时仍然拒绝，满一分钟才重新计数。
`/catalog` 两次调用，计数是 1。
`/stats` 的工厂也只跑一次。
OpenAPI 在 `/openapi/v1.json`，匿名，含 `/entries` 和 `/legacy/entries/{id}`。
`Idempotency-Key` 不在这份文档里。
SSE 在间隔为 0 时写出三帧；客户端取消后停在第一帧。

4. 输出缓存和混合缓存各证明了哪一个计数器？

## 另外两条表面和停机

gRPC `Add` 一元，`Watch` 是有限的服务器流，映射是 `AllowAnonymous`。
SignalR 要 JWT，广播的载荷是 id。
停机把还停在 `HoldGate` 上的请求结束掉，异常类型不锁死。
`HttpContext` 不能交给另一条线程。
等待之后在同一次请求上继续写响应是可以的。

5. `AllowAnonymous` 的 gRPC 和 HTTP 的 JWT 是不是同一套认证？

## 一条 404 要能对上原因

`bea` 对 `/entries/1` 的 `PUT` 是 404，正文长度 0。
`ada` 对 `/entries/9` 的 `GET` 也是 404。
`bea` 对已存在的 id 提交空白标题，仍是 404，不是 400。
三趟的状态码相同，原因不同：Hidden、Missing、还没走到标题规则。
`EntryGate.StatusCode` 把前两档都映射成 404，第三档是因为端点在决定不是 `Allowed` 时直接返回，不再调用 `TitleRules`。
只断言一次 404 不能区分这三趟。
`HttpTests.A_stranger_cannot_tell_a_missing_entry_from_someone_elses` 把它们放在一起。
再往下，同一把幂等键的第二次 `Location` 仍是 `/entries/1`，未登录的那次 401 不会占用这把键。
`/catalog` 的计数停在 1，`/events` 在窗口未满时是 429。
OpenAPI 同时含组路由和 `/legacy/entries/{id}`。
gRPC 的 `Watch` 在空存储上立刻结束，SignalR 没有令牌时连不上。
这些断言分布在不同的测试类里。
检查点只要求你能指出哪一条合同被哪一种状态码或头代表，而不把整章重述成第二份机制说明。

## 常见错误

- 用 403 区分「没有这条」和「这条是别人的」。
- 把 401 存进幂等槽。
- 缓存带主人的列表。
- 示例调用 `Run`，自检不返回。

## 练习

从 `TitleRules` 和 `EntryGate` 开始，这两处没有宿主。
然后是 `JournalStore`，再是 `JournalApplication.Build` 里的顺序。
幂等、限流和 SSE 依赖宿主已经能 201 和 200。
gRPC 和 Hub 放在 HTTP 的门已经测过之后，避免三套表面同时红，分不清是存储坏了还是传输坏了。
`dotnet test` 不传 `CourseMode` 时期望整套失败。
传 `Solution` 时期望通过。
示例的最后一行是 `ApiDemo: ok`。
在那之前应能看到 200、401、201、404、200、204 和 OpenAPI 的 200。
少任何一段，都说明宿主的某一层没有接到 `Build` 里。
练习模式的失败应当是 `NotImplementedException`，而不是签名对不上导致的编译错误。
编译失败说明练习和解答的公开方法不再是同一份。
自检会先抓住那个，测试项目还没运行。
通过的解答套件是 180 条，没有跳过。
这一章不依赖 Docker，Windows 上也不该因为容器模式少跑一条。
180 条里没有跳过。
第 8 章那条容器测试在没有 Linux 守护进程时会跳过，本章没有对应的门。
两边的 CI 都应看到同样的 180 条通过。
没有跳过，也没有按操作系统分叉的断言。

## 可运行的例子

```bash
dotnet run --project chapters/09-aspnetcore/examples/ApiDemo -c Release
dotnet test --project chapters/09-aspnetcore/tests/Ch09.Tests.csproj -c Release -p:CourseMode=Solution
```

<details>
<summary>答案</summary>

1. 单例仍会抓住第一次的 scoped 实例。检查只是把这件事变成启动或解析时的异常。
2. 400 说明 id 已经走进标题验证，陌生人就知道条目存在。
3. 挑战要保留 `WWW-Authenticate`。问题文档是标题不合法时的信封。
4. `/catalog` 的 `CatalogCounter` 是输出缓存。`/stats` 的 `StatsCounter` 是混合缓存。
5. 不是。RPC 相信请求体里的 `owner`。HTTP 相信令牌的 `sub`。

</details>
