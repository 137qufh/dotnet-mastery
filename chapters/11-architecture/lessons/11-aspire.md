# Aspire 做什么，不做什么

.NET Aspire 编排本地的多进程应用。
它启动依赖、把连接字符串注入进程、把日志和追踪送到仪表板。
服务发现让一个项目用名字调用另一个项目。
这些是宿主和开发循环的事。

它不替你选择：

- 重试是不是幂等的。
- 熔断的最少调用次数和断开时长。
- 缓存的新鲜窗口和陈旧窗口。
- 哪一条 `ActivitySource` 要被导出。

`AspireBoundary.LocalComposition` 把这一章已经测过的四行写出来：

```text
retry: zero-delay in tests, exponential with jitter in production
circuit-breaker: minimum 4 calls, ratio 0.5, break 5s
cache: fresh 1m, stale 1m, single-flight per key
trace: ActivitySource DotNetMastery.Chapter11
```

AppHost 可以把这些注册放进每个服务的启动里。
数字仍来自你的代码和测试。
仪表板能看见追踪，是因为进程导出了 `DotNetMastery.Chapter11`。
没有这条源，仪表板是空的。
Aspire 不会发明跨度。

这一章的 SDK 固定在 `11.0.100`。
示例不启动 AppHost，也不下载 Aspire 工作负载。
启动编排器会要容器或本地进程，CI 上那是另一套失败模式。
课文把边界写清楚：编排器解决「进程怎么一起起来」，不解决「失败时策略是什么」。

生产里你会把 `ArchitectureDemo` 里的熔断、缓存和追踪注册进由 AppHost 启动的那个 Web 项目。
策略的测试仍是这一章的 `FakeTimeProvider` 和内存导出器。
仪表板是给人看的，不是断言。

Aspire 的服务发现可以让日志服务用名字找到出站依赖。
名字解析成功，不等于那次调用该重试。
连接字符串被注入，不等于超时和熔断已经配好。
仪表板上出现红色跨度，不等于回归测试已经覆盖半开失败。
这些判断仍在前面几课。

本地组合的四行是给人抄进启动代码的备忘，不是 Aspire 的配置文件格式。
`LocalComposition` 返回四条字符串。
测试数它的长度是 4。
少一行，说明有人删了已经测过的约定。
多一行也可以，但现有测试锁的是 4，以及其中两句关键文本。

## 四行各自对应哪一个测试

重试那一行区分测试和生产。
测试里的 `ExecuteAsync` 不睡觉。
生产的间隔是指数，抖动的范围写在 Polly 8.7 的文档里，课文不假装测过每一次随机值。

熔断那一行就是 `BreakerSettings` 的默认值。
`BreakerTests` 用这个默认值同时跑手写实现和 Polly。
改了默认值却不改测试，四次失败可能不再打开。
改了测试却不改这四行，Aspire 的说明会和代码分叉。
`Aspire_does_not_choose_the_retry_numbers` 锁住「minimum 4 calls」和源的名字。

缓存那一行是 `StampedeCache` 的用法，不是 `HybridCache` 的默认。
新鲜 1 分钟、陈旧 1 分钟是测试里的 `TimeSpan`。
单飞是锁和 `Task`，不是 Aspire 的服务发现。

追踪那一行是源的名字。
导出器在测试里是内存的。
AppHost 若把 OTLP 接到仪表板，源的名字必须仍是这一行。
否则仪表板上没有 `journal.request` 这一类跨度。
这一章的跨度名字是 `ingress`、`http.client`、`http.server`、`message.handle`。

超时没有单独写进这四行。
它仍是出站调用的策略：挂起的调用在时钟到达上限时失败。
AppHost 可以启动那个依赖，不能替你决定 5 秒是不是太长。
数字要能在 `FakeTimeProvider` 上复现，才配写进组合根。

## 常见错误

- 以为装了 Aspire，重试就变幂等了。
- 用仪表板代替测试。一次点击不是回归。
- 在 CI 里启动完整 AppHost 来证明四行配置还在。
- 让每个服务各写一套熔断数字。组合根应该引用同一份已经测过的设置。
- 把 `LocalComposition` 的四行当成已经注册进容器。它只返回字符串。

## 练习

`AspireBoundary.LocalComposition` 返回上面四行，顺序固定。
不要读环境变量，不要启动进程。
`FlagTests` 检查长度，以及熔断那一行和追踪那一行的关键文本。

功能开关在下一课。
Aspire 可以注入 `Features:Cache`，但「只有 true 才打开」仍是 `FeatureGate` 的规则。
编排器送来的值若是 `yes`，开关仍是关。

## 可运行的例子

示例不打印 Aspire 的四行。
`FlagTests.Aspire_does_not_choose_the_retry_numbers` 断言其中两行还在：最少 4 次调用，以及 `ActivitySource` 的名字。
改了熔断默认值却不改这四行，测试会红。

## 检查点

1. Aspire 解决的是哪一类问题？
2. 它不替你决定的举一个。
3. 为什么示例不启动 AppHost？
4. 仪表板要看见跨度，进程里必须有什么？
5. 四行配置里的熔断数字从哪来？
6. `LocalComposition` 会不会自己注册熔断器？

<details>
<summary>答案</summary>

1. 本地多进程怎么启动、怎么发现彼此、遥测送到哪。
2. 熔断的阈值，或缓存的新鲜窗口。
3. 工作负载和容器不在这条 SDK 固定版本的测试路径上。策略用假时钟测。
4. 名为 `DotNetMastery.Chapter11` 的 `ActivitySource`，并且被导出。
5. `BreakerSettings` 的默认值，和 `BreakerTests` 用的是同一组。
6. 不会。它只返回四行说明。注册仍在你的启动代码里。

</details>
