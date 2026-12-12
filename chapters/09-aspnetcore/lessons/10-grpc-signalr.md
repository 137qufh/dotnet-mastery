# gRPC 和 SignalR

HTTP JSON 不是这一个宿主上的唯一表面。
`JournalApplication` 还映射了 `JournalBridge` 和 `JournalHub`。
三者调用同一个 `JournalStore`。
id 仍然从 1 递增。
gRPC 加一条，再 `Watch`，流里的 id 和标题就是刚才那条。
SignalR 的 `Add` 广播之后，`GET /entries` 也能看到 `ship`。

## gRPC：一元和服务器流

协议在 `Protos/journal.proto`。
`Add` 是一元：一个 `AddRequest`，一个 `AddReply`。
`Watch` 是服务器流：一个空的 `WatchRequest`，然后若干 `WatchReply`。
实现写完当前列表就结束，不是永远挂着的订阅。
空存储时客户端的 `MoveNext` 立刻是 false。
`day` 不是日期时，状态是 `InvalidArgument`。
空白标题同样是 `InvalidArgument`，detail 含 `Title is required.`
规则没有为 gRPC 重写一遍。

传输用 HTTP/2。
测试通过 `WebApplicationFactory` 的 `Server.CreateHandler()` 建 `GrpcChannel`，不另开端口。
示例进程的 Kestrel 听 `Http1AndHttp2`，但 `ApiDemo` 只打了 HTTP/1.1 的 JSON。
gRPC 的实测在 `EdgeTests` 和 `DrillTests`，避免演示进程再处理一套 HTTP/2 明文协商。

`MapGrpcService<JournalBridgeService>().AllowAnonymous()` 是缺口，不是疏忽被忘掉的注解。
回退策略本来要求登录。
这行把 RPC 从那条策略里摘出去。
`owner` 来自 protobuf 字段。
谁都能声称自己是 `ada`。
HTTP 那一侧的 `sub` 没有应用到这里。
要补的是拦截器里检查元数据中的令牌，而不是在 `.proto` 里再加一个可选字符串就当认证。

## SignalR

`JournalHub.Add` 带 `[Authorize]`。
没有令牌时 `StartAsync` 失败，测试只断言抛异常，不锁某一种内部异常类型的全名。
有令牌时用长轮询，不依赖测试主机的 WebSocket。
`AccessTokenProvider` 交还同一张 JWT。
`InvokeAsync("Add", "ship", "work")` 之后，客户端收到 `added`，参数是 `"1"`。
Hub 里的主人是 `Context.User` 的 `sub`，日期用的是 UTC 的今天，不是请求体里的 `day`。
所以 SignalR 这条和 HTTP 的 `CreateBody.Day` 不是同一个合同。
HTTP 测试锁 `2026-12-05`。
Hub 测试只锁 id 被广播、列表里能看见标题。

广播走 `Clients.All`。
任何已连接的客户端都会收到，包括不是这条条目主人的人。
这和 HTTP 的 404 策略不是一回事。
Hub 是「有人添加了」的通知，不是「把条目正文只发给主人」。
如果通知里放上标题以外的私有字段，就绕过了 HTTP 那套门。
现在载荷只有 id。

## 测试里读到的值

`Add` 的回复 id 是 `1`。
紧接着的 `Watch` 当前消息 id 是 `1`，标题是 `ship`，再 `MoveNext` 为 false。
空存储的 `Watch` 第一次 `MoveNext` 就是 false。
`Day` 为 `tomorrow` 时状态码是 `InvalidArgument`，没有 HTTP 的 problem JSON。
SignalR 收到的 `added` 参数是 `"1"`。
同一条添加之后，带 `ada` 令牌的 `GET /entries` 正文里有 `ship`。
没有令牌的 `StartAsync` 抛异常。
测试用 `ThrowsAnyAsync<Exception>`，因为长轮询失败时的包装类型不是我们要锁的合同。
Hub 方法的日期是 `DateOnly.FromDateTime(DateTime.UtcNow)`，所以不要断言 Hub 创建的条目一定是 `2026-12-05`。
那一天只属于 HTTP 请求体。
`.proto` 里的服务名是 `JournalBridge`。
`Add` 的字段是 `owner`、`day`、`title`、`tag`，回复只有 `id`。
`Watch` 的回复是 `id` 和 `title`。
C# 命名空间是 `DotNetMastery.Chapter09`，生成的客户端是 `JournalBridge.JournalBridgeClient`。
通道用工厂的 `CreateHandler()`，地址字符串只是 `http://localhost`，真正的传输是测试服务器的处理器，不会去连本机的 80 端口。
Hub 的路径是 `/hubs/journal`，方法名 `Add`，事件名 `added`。
这些字符串要和 `MapHub`、`SendAsync`、`connection.On` 一致。
改一个而不改另外两个，测试会在调用或订阅处失败，而不是在存储里失败。

## 常见错误

- 三套表面各写一个列表。id 会分叉。
- 把 `AllowAnonymous` 的 gRPC 说成已经和 JWT 对齐。
- SignalR 测试硬开 WebSocket。TestServer 上长轮询更稳。
- 断言 `StartAsync` 的异常类型全名。主机版本一换，包装类型会变。
- 在 `added` 里推整份条目。没有通过 `EntryGate` 的连接也会看见。

## 练习

`JournalBridgeService.Add` 和 `Watch` 是生成基类上的重写，练习里抛出。
`JournalHub.Add` 同样抛出。
`.proto` 在练习和解答里是同一份，生成代码不参与签名比较。
公开签名比的是你手写的那两个重写和 Hub 方法。
把 `Watch` 改成 `async` 而练习不是，自检会认为签名不一致，因为 `async` 是修饰符。
所以解答的公开方法返回 `Task`，等待放在私有的 `WatchCore` 里。
`Add` 的公开重写不是 `async`，它 `return Task.FromResult`。
这样练习和解答的修饰符一致，自检才能通过。
`Watch` 的公开重写同理：它返回私有方法的 `Task`，自己不标 `async`。
生成的 `JournalBridgeBase` 上的签名本身也不是 `async`。
客户端类型和这两个重写在同一个程序集里，因为 proto 的 `GrpcServices` 设成 `Both`。
测试不必再生成一份客户端。

## 可运行的例子

`ApiDemo` 不调用这两条。
它证明的是同一宿主的 HTTP。
gRPC 和 Hub 的断言在测试里，用的是工厂的测试服务器，不是第二个进程。

## 检查点

1. `Add` 和 `Watch` 各是哪种 RPC？
2. 空存储的 `Watch` 怎样结束？
3. 为什么 gRPC 现在不验证 JWT？
4. SignalR 测试为什么用长轮询？
5. `added` 的载荷为什么只有 id？

<details>
<summary>答案</summary>

1. `Add` 一元，`Watch` 服务器流。
2. 不写消息，`MoveNext` 为 false。
3. 映射上写了 `AllowAnonymous`，主人来自请求体。
4. 不依赖测试服务器的 WebSocket。连接仍然带 JWT。
5. 广播发给所有连接。正文应走已经做了门的 HTTP。

</details>
