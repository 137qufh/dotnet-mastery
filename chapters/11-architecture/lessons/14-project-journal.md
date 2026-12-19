# 项目：日志的重试、缓存和追踪

第 9 章把日志收成 HTTP。
第 10 章把行和发件箱放进 SQLite。
这一章给出出站失败和跨边界证据。

出站调用用 `JournalBreaker` 或 `PollyGate`，设置相同：最少 4 次、失败比例 0.5、采样 10 秒、断开 5 秒。
只统计 `InvalidOperationException`。
重试只包幂等的读或已经有键的写。
间隔在没有抖动时是 200、400、800 毫秒这一档的指数。
测试不睡这些间隔。
挂起的调用用 `CallTimeout`，时钟到达上限时失败，消息是 `The call timed out.`。

报表可以进 `StampedeCache`。
新鲜 1 分钟，陈旧再 1 分钟，同一把键单飞。
标题改了要 `Invalidate`。
不失效的缓存会把 `ship` 留到窗口结束。

追踪从 `ingress` 到 `http.client`，再到 `http.server`，再经通道到 `message.handle`。
父级必须接上。
`trace-parent-ok=true` 是这条链的回归。
度量 `journal.adds` 在有监听器时加 1。

功能开关默认关。
只有 `Features:Cache=true` 才打开缓存路径。
开关不绕过 `EntryTitle`。

Aspire 以后可以启动这个进程和它的依赖。
阈值、窗口和源的名字仍以这一章的测试为准。
`AspireBoundary.LocalComposition` 把四行抄在一处，避免仪表板和代码各写一套。

三个带星号的难题都在这一层里：

- `JournalBreaker` 和 Polly 跑同一套熔断测试。
- `StampedeCache` 对同一把键单飞，并在陈旧窗口先返回旧值。
- `TraceHop` 让 HTTP 和通道上的跨度保持父子关系。

做完这三件，锻坊才有可测的弹性和可观测性。
只把 Polly 注册进容器，没有假时钟上的断言，这一层还没交出去。

## 和前两章接上

第 9 章的请求结束时释放处理器。
这一章的 `HttpClient` 由工厂创建，不放进单例字段。
健康检查的路径仍是 `/health`，只是测试用桩，不启动 Kestrel。
`HandlerLifetime` 轮换处理器。
`PooledConnectionLifetime` 限制池里一条连接的寿命。
两个都要设，DNS 变更才有机会生效。

第 10 章的发件箱在确认前崩溃时仍会再投递。
这一章的收件箱用同一条规则：返回 false 就不取出。
重试包住的写操作必须已经有那把键。
否则 `ExecuteAsync` 的三次调用会变成三篇日志。

追踪要能从 HTTP 穿到第 10 章那种出站之前的消息。
这一章用通道代替真实代理。
父级关系是一样的：消费者跨度的父级是服务器跨度。
以后换成代理，载体里仍应放 trace id 和 span id，而不是只放标题。

缓存作废发生在 `Rename` 成功之后。
失败的重命名不改标题，也不必作废。
成功的重命名让列表从 `ship` 变成 `shipped`。
缓存若仍返回 `ship`，就是忘了 `Invalidate`。

领域事件仍先留在聚合上。
`Create` 成功是一条 `EntryAdded`。
发出去可以走第 10 章的发件箱。
这一章不把事件列表直接当成已投递。
消费者仍要认键。

出站失败和领域失败不要走同一条路。
空标题是 `Result`，列表保持为空。
依赖抛 `InvalidOperationException`，熔断器记账。
null 商店是 `ArgumentNullException`。
把这三种收成一种异常，调用方就分不清该重试还是该改输入。

## 交给锻坊时要能指出来的数字

熔断：4 次、0.5、10 秒、5 秒。
退避：200、400、800 毫秒，不含抖动。
超时：测试里的上限是 5 秒，4 秒时调用还在。
缓存：新鲜 1 分钟，陈旧 1 分钟，并发未命中工厂 1 次。
追踪：四个跨度名字，根的父级是 16 个 0。
开关：只有 `true` 打开，缺失是关。
这些数字都有测试或示例输出。
设计备忘里抄这些，不要另写一套没跑过的默认值。

## 常见错误

- 对 `Add` 无条件重试，写出重复日志。
- 缓存不失效，改名之后列表仍是旧标题。
- 消息跨度没有父级，一次请求在追踪里断成两段。
- 用 Aspire 仪表板代替 `FakeTimeProvider` 的熔断测试。
- 超时用系统时钟，测试里前进假时钟却等不到失败。
- 健康检查每次 `new HttpClient()`，把套接字留在 `TIME_WAIT`。

## 可运行的例子

```bash
dotnet run --project chapters/11-architecture/examples/ArchitectureDemo -c Release
dotnet test --project chapters/11-architecture/tests/Ch11.Tests.csproj -c Release -p:CourseMode=Solution
```

示例打印四次失败、打开、4 秒后仍打开、满 5 秒后的 `half-open=ok`、`retry-ms=200,400,800`、`trace-parent-ok=true`、两个开关，以及 `entry=ship events=1`。
最后一行是 `ArchitectureDemo: ok`。

练习在 [`exercises/ch11`](../../../exercises/ch11)。
解答在 [`solutions/ch11`](../../../solutions/ch11)。
不传 `CourseMode` 时，测试引用练习，开始应当是红的。

## 检查点

1. 哪一种写操作不能无条件重试？
2. 缓存的两个时间窗口叫什么？
3. 追踪链的四段名字是什么？
4. 开关的默认是开还是关？
5. AppHost 改变熔断数字吗？
6. 三个带星号的难题各锁住什么？

<details>
<summary>答案</summary>

1. 没有幂等键的创建。
2. 新鲜和陈旧。过了新鲜仍可先返回旧值。
3. `ingress`、`http.client`、`http.server`、`message.handle`。
4. 关。只有精确的 `true` 才开。
5. 不改变。数字在 `BreakerSettings` 和测试里。
6. 手写熔断对齐 Polly。单飞缓存防击穿。追踪跨过 HTTP 和通道仍是同一条 trace。

</details>
