# 容器里的体面停止

容器停止时，运行时收到的是 SIGTERM。
宿主把它变成 `IHostApplicationLifetime` 的停止过程。
`ApplicationStopping` 在停止开始时触发。
`HostOptions.ShutdownTimeout` 是等待进行中请求的上限。
超时之后宿主不再等。
这一章的测试不靠把超时调短来制造竞态。
它用一道门把请求停在半路，再开始停止。

`DrainGate` 记录是否正在排空，以及还有几个请求在飞。
`TryEnter` 在排空开始前成功，并把在飞计数加一。
排空开始后，`TryEnter` 返回 false。
`Exit` 把计数减一。
没有进入就 `Exit`，抛 `InvalidOperationException`。
`WaitForIdleAsync` 在计数回到 0 时完成。
计数已经是 0 时，它立刻完成。

宿主在 `ApplicationStopping` 里把 `ProbeState.Stopping` 设成 true，并调用 `BeginDrain`。
健康路径不走排空门。
所以停止过程中仍能问存活和就绪。
`/work` 走排空门。
新的 `/work` 在排空后得到 503。
已经进入的 `/work` 可以做完，返回 200 和 `done`。

`HostTests` 的顺序是：

1. 武装 `RequestHold`，让 `/work` 停在门上。
2. 等到请求已经开始。
3. 调用 `StopApplication`。
4. `/health/ready` 变成 503。
5. `/health/live` 仍是 200。
6. 新的 `/work` 是 503。
7. 释放门，进行中的请求得到 200 和 `done`。

全程没有 `Thread.Sleep`。
请求停在 `TaskCompletionSource` 上。
停止由测试主动调用。
进行中的请求在释放之后完成。

后台工人也要听停止。
工人如果无视 `ApplicationStopping`，宿主会一直等到超时。
这一章的宿主没有单独的后台工人。
排空门就是「进行中的工作做完再退出」的最小形状。
第 5 章的取消令牌是同一件事：停止时取消，而不是把进程直接掐掉。

SIGTERM 之后如果进程不退出，编排器会再发 SIGKILL。
SIGKILL 不能被处理。
所以排空必须在超时之前结束。
`ShutdownTimeout` 要长过正常请求，又不能长过编排器的宽限期。
这一课不测那个超时数字。
它测的是：停止一开始，就绪失败、存活仍在、新请求 503、旧请求能做完。

## 门上的计数

进入两次，`InFlight` 是 2。
排空后，等待任务还没完成。
退出一次，仍未完成。
再退出一次，等待完成。
空闲时开始排空，等待立刻完成。
这些断言在 `ShutdownTests`，不启动 HTTP。
HTTP 上的 503 和 200 在 `HostTests`。

健康路径故意不进门。
如果健康检查也要 `TryEnter`，排空一开始探针自己也会 503。
存活探针失败，编排器可能在排空完成前杀掉容器。
所以 `/health` 前缀直接放行。

## SIGTERM 和测试里的停止

容器运行时发 SIGTERM。
宿主收到后触发 `ApplicationStopping`。
测试不向进程发信号。
它调用 `StopApplication`，走同一条停止回调。
这样断言不依赖操作系统怎么递送信号。
Windows 和 Linux 上，测试看到的仍是就绪 503、存活 200。

`ShutdownTimeout` 仍然有意义。
进行中的请求如果一直不结束，宿主会在超时后继续停。
这一章的门会在测试释放后结束，所以不会撞上超时。

## 常见错误

- 停止时让存活探针失败，容器被杀掉，进行中的请求断掉。
- 排空开始后仍接受新请求。
- 用睡眠等待请求结束。
- 健康路径也走排空门。
- 后台工人不听停止令牌，拖到 SIGKILL。

## 练习

`DrainGate` 实现进入、退出、开始排空和等待空闲。
`JournalHost` 在 `ApplicationStopping` 里开始排空，并让非健康请求走门。
`RequestHold` 让测试把一个请求停在半路。
练习里这些方法只抛出。

## 可运行的例子

示例不启动这个宿主。
排空和 503 在 `ShutdownTests` 与 `HostTests`。
停止过程中就绪是 503，存活是 200，进行中的 `/work` 最后仍是 `done`。

## 检查点

1. 停止开始后，就绪和存活的状态码各是什么？
2. 排空之后新的 `/work` 是什么状态码？
3. 进行中的 `/work` 最后返回什么？
4. 为什么健康路径不走排空门？
5. 测试怎样把请求停在半路，而不睡眠？

<details>
<summary>答案</summary>

1. 就绪 503。存活 200。
2. 503。
3. 200，正文 `done`。
4. 否则探针自己也会失败，编排器可能提前杀容器。
5. `RequestHold` 停在 `TaskCompletionSource` 上，测试释放它。

</details>
