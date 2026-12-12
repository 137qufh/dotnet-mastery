# 09 ASP.NET Core

状态：**已完成**。

一个宿主上的日志 API。Minimal API 做创建、列表、读取和改标题，控制器提供一条传统读取。JWT 决定主人。别人的条目和没有的条目都是 404。gRPC 和 SignalR 调用同一个存储。

示例 [`ApiDemo`](examples/ApiDemo/Program.cs) 在环回上启动 Kestrel，打印健康检查、401、201、404、200、CORS 预检和 OpenAPI，然后退出。最后一行是 `ApiDemo: ok`。

## 阅读顺序

1. [宿主和依赖注入的生命周期](lessons/01-host-di.md)
2. [配置和选项](lessons/02-options.md)
3. [中间件的顺序和幂等键](lessons/03-middleware.md)
4. [Minimal API 和控制器](lessons/04-endpoints.md)
5. [验证和 Problem Details](lessons/05-problems.md)
6. [认证、授权和 404](lessons/06-auth.md)
7. [限流、缓存和 CORS](lessons/07-limits-cache-cors.md)
8. [内置的 OpenAPI](lessons/08-openapi.md)
9. [流、SSE 和取消](lessons/09-streaming.md)
10. [gRPC 和 SignalR](lessons/10-grpc-signalr.md)
11. [Kestrel、请求寿命和停机](lessons/11-kestrel.md)
12. [用 WebApplicationFactory 做集成测试](lessons/12-testing.md)
13. [检查点](lessons/13-checkpoint.md)
14. [项目：日志的 HTTP、gRPC 和 SignalR](lessons/14-project-journal.md)

## 动手

```bash
dotnet run --project chapters/09-aspnetcore/examples/ApiDemo
dotnet test --project chapters/09-aspnetcore/tests/Ch09.Tests.csproj -c Release -p:CourseMode=Solution
```

不传 `CourseMode` 时测试引用练习。练习在 [`exercises/ch09`](../../exercises/ch09)。解答在 [`solutions/ch09`](../../solutions/ch09)。

## 交给锻坊的一层

HTTP 创建、按标签列出、改标题。非法标题是 problem+json。未登录是 401。不是主人是 404。同一存储再露出一元 gRPC、有限的服务器流，以及只广播 id 的 SignalR 中心。持久化仍是内存，下一章再换。
