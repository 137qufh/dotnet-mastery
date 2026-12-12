# 本章项目：日志的 HTTP、gRPC 和 SignalR

第 1 章的条目有日期、标题和标签。
标题修剪后 1 到 80 个字符，不能有换行。
这一章不把那套类型再实现一遍，而是让 HTTP 使用同一条长度和换行规则，上限改由 `JournalLimits.MaxTitleLength` 给出，默认仍是 80。
主人不是请求体里的字段，是 JWT 的 `sub`。
id 从 1 递增，测试和示例都不抽 `Guid`。

## HTTP

`POST /entries` 创建。
没有令牌是 401，`WWW-Authenticate: Bearer`。
成功是 201，`Location: /entries/1`，JSON 里 `owner` 是 `ada`，`day` 是 `2026-12-05`。
空白标题是 400，`Content-Type: application/problem+json`，`detail` 为 `Title is required.`
`PUT` 先做 `EntryGate`。
别人的条目、没有的条目、陌生人提交的坏标题，都是 404。
主人的坏标题才是 400，主人的新标题是 200，id 不变。
`GET /entries?tag=work` 用序号比较过滤。
`GET /legacy/entries/{id}` 走控制器，状态码和 Minimal API 相同。

`Idempotency-Key` 只对已经登录的 `POST` 生效。
同一主体的同一把键重放第一次的状态、正文和 `Location`，并加上 `Idempotency-Replayed: true`。
并发的第二次不等到再执行一次 `Add`。
未登录的 401 不进槽，后来的令牌仍能创建。

## 另外两条表面

gRPC `Add` 一元，`Watch` 把当前条目标题流完就结束。
服务映射是 `AllowAnonymous`，`owner` 在 protobuf 里。
这和 HTTP 的令牌不是同一道门。
锻坊如果要把 RPC 暴露到进程外面，要先加拦截器，而不是把这行匿名留下来。

SignalR `JournalHub.Add` 要求 JWT。
成功时所有连接收到 `added` 和 id。
载荷没有标题和标签。
那些字段走已经做了 404 门的 HTTP。
Hub 用 UTC 的今天当日期，不接收 `CreateBody.Day`。

## 宿主上的其余合同

预检来源 `https://journal.example` 得到 204 和允许的方法、头、凭据。
其他来源没有 `Access-Control-Allow-Origin`。
`/catalog` 输出缓存，`/stats` 混合缓存，两次调用工厂或处理器只跑一次。
`/events` 在间隔为 0 时写三帧；客户端取消后停在第一帧；一分钟两个许可，未满窗口是 429。
`/openapi/v1.json` 匿名，包含 `/entries` 和 `/legacy/entries/{id}`。
短签名密钥让宿主在 `StartAsync` 或 `CreateClient` 时抛 `OptionsValidationException`。

持久化仍是进程里的字典。
下一章可以换掉 `JournalStore` 的内部，而不改这些状态码。

## 示例打印的交换

同一进程、环回 Kestrel、然后退出。节选：

```text
> GET /health HTTP/1.1
< 200 OK
< Server: Kestrel
< ok

> POST /entries HTTP/1.1
< 401 Unauthorized
< WWW-Authenticate: Bearer

> POST /entries HTTP/1.1
> Authorization: Bearer <jwt>
< 201 Created
< Location: /entries/1
< {"id":"1","owner":"ada","day":"2026-12-05","title":"ship","tag":"work"}

> PUT /entries/1 HTTP/1.1
< 404 Not Found

> PUT /entries/1 HTTP/1.1
< 200 OK
< {"id":"1","owner":"ada","title":"shipped","tag":"work"}

> OPTIONS /entries HTTP/1.1
> Origin: https://journal.example
< 204
< Access-Control-Allow-Origin: https://journal.example

> GET /openapi/v1.json HTTP/1.1
< 200 bytes=3561
ApiDemo: ok
```

字节数不是合同。
`Date` 头会变，示例也不比较它。
gRPC 和 SignalR 不在这段输出里。它们的 id `1` 和 `added` 在测试服务器上断言，避免演示进程再协商 HTTP/2。

## 常见错误

- 在三种表面上各放一个存储。
- 把 gRPC 的匿名映射当成已经完成的认证。
- 用 403 报告别人的日志条目。
- 幂等键不算主体。
- 示例 `Run` 不返回，自检挂住。

## 可运行的例子

```bash
dotnet run --project chapters/09-aspnetcore/examples/ApiDemo -c Release
dotnet test --project chapters/09-aspnetcore/tests/Ch09.Tests.csproj -c Release -p:CourseMode=Solution
```

示例以 `ApiDemo: ok` 结束。
它打印健康检查、401、201、404、200、CORS 的 204，以及 OpenAPI 的 200。

## 检查点

1. 创建成功时 `Location` 和 `owner` 各是什么？
2. 哪三种 `PUT` 都是 404？
3. 幂等重放多了哪个响应头？
4. gRPC 和 HTTP 的主人各从哪来？
5. 下一章替换存储时，哪些状态码不应该变？

<details>
<summary>答案</summary>

1. `Location` 是 `/entries/1`。`owner` 是令牌的 `sub`，例如 `ada`。
2. 没有这条、这条是别人的、陌生人提交了坏标题。
3. `Idempotency-Replayed: true`。状态码和正文与第一次相同。
4. HTTP 来自 JWT 的 `sub`。gRPC 来自 `AddRequest.owner`，并且映射是匿名的。
5. 401、404、400 问题文档、201 和 200。存储换了，门和标题规则还在。

</details>
