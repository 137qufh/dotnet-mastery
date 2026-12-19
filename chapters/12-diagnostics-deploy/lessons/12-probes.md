# 健康检查和体面停止的宿主

★ 这一课是带星号的难题：把探针和排空放进同一个宿主，并用测试锁住停止过程。

`JournalHost.Build` 注册 `ProbeState`、`DrainGate`、`RequestHold` 和三个健康检查。
路径是 `/health/live`、`/health/ready`、`/health/startup`。
工作路径是 `/work`。

新鲜宿主、`Started` 为 true 时，三条健康路径都是 200。
`/work` 在门没有武装时直接返回 `done`。

数据库标志改成 false 之后：

- `/health/ready` 是 503
- `/health/live` 是 200

启动标志仍是 false 时：

- `/health/startup` 是 503
- `/health/live` 是 200

停止过程：

- 武装门，发出 `/work`
- 等到请求开始
- `StopApplication`
- `/health/ready` 是 503
- `/health/live` 是 200
- 新的 `/work` 是 503
- 释放门，原来的 `/work` 是 200，正文 `done`

`ApplicationStopping` 同时做两件事：标记停止，开始排空。
就绪检查看见停止标志，返回 Unhealthy。
排空门拒绝新的工作请求。
健康路径不进门，所以探针在停止过程中仍然有响应。

测试用 Kestrel 和临时端口。
`app.Urls` 设成 `http://127.0.0.1:0`。
启动之后从 `app.Urls` 取出实际地址。
不固定端口，避免并行或残留进程冲突。
请求停在 `RequestHold` 上，不睡眠。

`HostOptions.ShutdownTimeout` 保持默认。
测试在释放进行中的请求之后才让宿主停完。
如果先停宿主再释放，进行中的请求可能被掐掉。
顺序是测试合同的一部分。

这个宿主是第 12 章的最小服务。
它不包含第 9 章的认证，也不包含第 10 章的数据库。
数据库就绪是一个布尔标志。
真正的数据库检查以后可以换成会失败的 `IHealthCheck`。
探针路径和「失败就绪、不失败存活」的规则不变。

## 测试怎样避免睡眠

`RequestHold.Arm` 之后，`/work` 调用 `WaitAsync`。
`WaitAsync` 先完成 `Started`，再等释放。
测试 `await hold.Started`，确认请求已经进门。
然后才停止宿主。
释放之后再等原来的响应。
每一步都等一个任务，不等一段固定时间。

如果停止发生在请求进门之前，新请求会直接 503，进行中的那条就不存在了。
所以必须先等到 `Started`。

排空门和 HTTP 是两层。
`ShutdownTests` 只测门。
`HostTests` 测门加上探针和状态码。
门的计数对了，宿主仍可能把健康路径送进门。
两层都要测。

## 宿主启动时的地址

`JournalHost.Build` 用 `WebApplication.CreateBuilder`。
测试清空 `app.Urls`，再加入 `http://127.0.0.1:0`。
`StartAsync` 之后，`app.Urls` 里是实际端口。
`HttpClient` 的基地址用这个端口。
停止时先 `StopAsync`，再释放客户端。
不要在请求还停在门上时释放客户端。
先释放门，等响应回来，再停宿主。

`Started` 为 false 的宿主上，`/health/startup` 是 503。
同一宿主上 `/health/live` 仍是 200。

## 常见错误

- 停止前不等请求开始。
- 停止后先释放再断言 503。新请求的断言要在释放之前。
- 让存活探针在停止时失败。
- 固定端口，第二次启动失败。
- 用睡眠等待宿主停下来。

## 练习

`JournalHost.Build` 接上探针、排空门和工作路径。
`RequestHold` 提供武装、开始信号和释放。
练习里 `Build` 和 `RequestHold` 的方法只抛出。
`HostTests` 在解答模式启动宿主。

## 可运行的例子

示例不启动 Kestrel。
宿主行为在 `HostTests`：停止后就绪 503、存活 200、新工作 503、旧工作 `done`。

## 检查点

1. 停止后就绪和存活的状态码？
2. 为什么要先等 `Started`？
3. 进行中的请求最后返回什么？
4. 临时端口解决什么问题？
5. 数据库标志和停止标志，哪一个让就绪失败？

<details>
<summary>答案</summary>

1. 就绪 503。存活 200。
2. 否则停止可能发生在请求进门之前，进行中的请求就不存在。
3. 200，正文 `done`。
4. 避免端口被占用。
5. 两个都会。停止时描述是 `stopping`，数据库断开时描述是 `database`。

</details>
