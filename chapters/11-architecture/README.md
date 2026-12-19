# 11 架构与分布式基础

状态：**已完成**。

日志已经能进 SQLite。这一章决定谁可以调用谁，并给出会失败的出站调用：重试、熔断、超时、套期、缓存、收件箱和追踪。测试用 `FakeTimeProvider` 和内存导出器，不睡真实间隔，不打外网。

示例 [`ArchitectureDemo`](examples/ArchitectureDemo/Program.cs) 打印四次失败、打开、4 秒后仍打开、满 5 秒后的半开成功、指数间隔、追踪父子关系、两个功能开关，以及一条领域事件。最后一行是 `ArchitectureDemo: ok`。

## 阅读顺序

1. [分层和依赖方向](lessons/01-layering.md)
2. [聚合、不变量和领域事件](lessons/02-domain.md)
3. [Result 和异常](lessons/03-results.md)
4. [CQRS，没有口号](lessons/04-cqrs.md)
5. [模块边界和架构测试](lessons/05-boundaries.md)
6. [重试、熔断、超时和套期](lessons/06-resilience.md)
7. [HttpClient 工厂](lessons/07-http.md)
8. [缓存、击穿和过期](lessons/08-caching.md)
9. [消息、至少一次和过程管理](lessons/09-messaging.md)
10. [追踪、度量和日志](lessons/10-tracing.md)
11. [Aspire 做什么，不做什么](lessons/11-aspire.md)
12. [配置和功能开关](lessons/12-flags.md)
13. [检查点](lessons/13-checkpoint.md)
14. [项目：日志的重试、缓存和追踪](lessons/14-project-journal.md)

## 动手

```bash
dotnet run --project chapters/11-architecture/examples/ArchitectureDemo
dotnet test --project chapters/11-architecture/tests/Ch11.Tests.csproj -c Release -p:CourseMode=Solution
```

不传 `CourseMode` 时测试引用练习。练习在 [`exercises/ch11`](../../exercises/ch11)。解答在 [`solutions/ch11`](../../solutions/ch11)。

带星号的难题是手写熔断、单飞缓存，以及跨 HTTP 和通道的追踪。

## 交给锻坊的一层

条目变更写出一条领域事件。出站调用套上熔断、超时和只针对幂等操作的重试。报表可以缓存，标题改了要作废。一条追踪能从入口 HTTP 穿到服务器，再经通道到消息处理。
