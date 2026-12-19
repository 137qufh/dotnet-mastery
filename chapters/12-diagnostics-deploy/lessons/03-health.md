# 存活、就绪和启动探针

探针回答的问题不同。
存活说进程还在。
就绪说现在可以接流量。
启动说初始化做完了。

`LiveCheck` 总是 Healthy，描述是 `live`。
数据库断了，存活仍是 Healthy。
进程正在停止，存活仍是 Healthy。
编排器看见存活失败，会杀掉容器。
数据库抖一下就杀进程，只会把故障放大。

`ReadyCheck` 在两种情况下 Unhealthy。
`Stopping` 为 true 时，描述是 `stopping`。
数据库未就绪时，描述是 `database`。
停止优先于数据库：两个都坏时，描述仍是 `stopping`。
健康检查映射把 Unhealthy 收成 HTTP 503。
`HostTests` 把 `DatabaseReady` 设成 false 之后，`/health/ready` 是 503，`/health/live` 仍是 200。

`StartupCheck` 在 `Started` 为 false 时 Unhealthy，描述是 `starting`。
标成已启动之后，描述是 `started`。
启动探针失败时，编排器继续等，不把流量送进来，也不立刻杀掉。
启动完成之前，存活仍可以是 200。
`Live_stays_ok_when_startup_has_not_finished` 锁的就是这件事。

三条路径是：

- `/health/live` 只跑带 `live` 标签的检查
- `/health/ready` 只跑带 `ready` 标签的检查
- `/health/startup` 只跑带 `startup` 标签的检查

不要把三个检查挂在同一个路径上。
数据库失败会让那一个路径变成 503，编排器分不清该等、该摘流量，还是该重启。

`DiagnosticsDemo` 在数据库未就绪时打印：

```text
ready-db-down=Unhealthy
live-db-down=Healthy
```

这就是「数据库检查失败就绪，不失败存活」。

## 宿主上的状态码

新鲜宿主上，三条健康路径都是 200。
`Started` 仍是 false 时，`/health/startup` 是 503。
数据库标志改成 false 时，`/health/ready` 是 503，`/health/live` 是 200。
这些请求走真实的 Kestrel，地址是 `127.0.0.1` 上的临时端口。
测试不睡。
启动完成与否由 `ProbeState` 决定，不由时钟决定。

`ReadyCheck` 和 `StartupCheck` 拒绝 null 状态。
状态对象由宿主注册成单例。
检查从容器里解析它。
测试也可以直接 new 检查，不必启动宿主。

就绪失败不是异常。
检查返回 `HealthCheckResult.Unhealthy`。
中间件再把它变成 503。
不要在检查里抛异常来表示数据库断开。
抛异常和 Unhealthy 在默认映射里都可能变成失败，但描述和日志会不一样。
这一章的检查返回结果，不抛。

## 三种失败不要合成一种

启动失败：继续等，不要接流量，也不要因为启动慢就重启。
就绪失败：从负载均衡里摘掉，进程可以继续活着。
存活失败：重启。
数据库断开属于就绪失败。
把数据库检查挂到存活上，重启解决不了数据库，只会让实例反复消失。

`ProbeState` 把这三件事拆开。
`Started`、`DatabaseReady`、`Stopping` 各自影响一条路径。
测试可以只改一个标志，看另外两条路径不变。

就绪健康时描述是 `ready`。
启动完成后描述是 `started`。
描述进日志，状态决定 HTTP 状态码。

存活检查不读 `ProbeState`。
所以数据库标志和启动标志都改变不了它。

## 常见错误

- 数据库断开时让存活探针失败，容器被反复重启。
- 三个探针共用一个路径。
- 停止过程中仍让就绪保持 200，流量继续进来。
- 启动没完成就让就绪变 200。
- 在检查里抛异常，而不是返回 Unhealthy。

## 练习

`ProbeState` 保存三个标志。
`LiveCheck`、`ReadyCheck`、`StartupCheck` 实现 `IHealthCheck`。
`JournalHost` 把它们挂到三条路径上。
练习里的检查方法只抛出。

## 可运行的例子

示例打印 `ready-db-down=Unhealthy` 和 `live-db-down=Healthy`。
宿主上的 503 和 200 在 `HostTests`。

## 检查点

1. 数据库断开时，存活和就绪各是什么？
2. 停止过程中就绪的描述是什么？
3. 启动未完成时，存活路径的状态码是什么？
4. 为什么三个探针要分开路径？
5. Unhealthy 的就绪检查在 HTTP 上是什么状态码？

<details>
<summary>答案</summary>

1. 存活 Healthy。就绪 Unhealthy，描述 `database`。
2. `stopping`。
3. 200。启动失败走 `/health/startup`。
4. 编排器对三种失败的动作不同：重启、摘流量、继续等。
5. 503。

</details>
