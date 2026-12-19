# 锻坊排障

进程还在、请求变慢或 CPU 升高时，先采 `dotnet-counters`。它回答的是速率：请求是否还在进来、GC 是否在追、线程池是否在排队。计数器便宜，适合先看一眼再决定要不要抓更重的痕迹。

已经知道卡在哪一段，或者 counters 显示线程池饥饿、锁等待、某条依赖迟迟不返回时，再采 `dotnet-trace`。追踪回答的是时间花在哪个调用上。先 trace 会得到一份很大的事件流，却还不知道该看哪一段。

健康检查卡住时：

1. `GET /health/live` 仍是 200，而 `GET /health/ready` 是 503，说明进程在排空，不是死锁。
2. 两条都不再响应，先 `dotnet-counters monitor --process-id <pid>`，看 `cpu-usage`、`threadpool-queue-length`、`gc-heap-size`。
3. 队列持续上涨或某次出站调用没有结束，再 `dotnet-trace collect --process-id <pid>`，在追踪里找 `forge.http`、`forge.db`、`forge.outbound`。

不要把签名密钥写进镜像层以外的日志。容器以 `$APP_UID` 运行。
