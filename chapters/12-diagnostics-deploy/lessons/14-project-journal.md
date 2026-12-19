# 项目：日志服务的诊断、探针和镜像

第 11 章给出会失败的出站调用。
这一章给服务加上能在生产里用的观察和发布边界。

结构化日志用 `LoggerMessage`。
添加一篇时写下编号和主人。
令牌和密码先 `Mask`，再决定写不写。
不要用插值字符串当模板。
这次测量里，级别关闭时插值洞仍会求值。

指标用 `DotNetMastery.Chapter12`。
添加次数进 `journal.adds`。
请求时长进 `journal.request.duration`。
队列深度进 `journal.queue.depth`。
测试用 `MeterListener` 读累计值。
`dotnet-counters` 看到的是速率。

探针分成三条路径。
存活在数据库断开时仍成功。
就绪在数据库断开或正在停止时失败。
启动在初始化完成前失败。
数据库检查失败的是就绪，不是存活。

停止时，`ApplicationStopping` 让就绪失败并开始排空。
存活保持成功。
新请求得到 503。
进行中的请求做完。
测试用门，不用睡眠。

镜像用多阶段构建。
最终基础镜像是 `mcr.microsoft.com/dotnet/aspnet:11.0-resolute-chiseled`。
用户是 `$APP_UID`。
`DOTNET_RUNNING_IN_CONTAINER=true`。
生产默认 `DOTNET_EnableDiagnostics=0`。
编排器探测 `/health/live` 和 `/health/ready`。

配置以后一层覆盖前一层。
机密来自环境或挂载，不进仓库，不进镜像层。
转发头只信已知代理。
审计命令是 `dotnet package list --vulnerable --include-transitive`。

## 排障时的短步骤

进程还在、CPU 高：先 `dotnet-counters`，再 `dotnet-trace`。
这次探针上，用户态 CPU 每秒大约 1.05 秒，主线程停在 `LongSpinWait`。
内存涨：先看分配速率和工作集，再 `dotnet-gcdump`。
这次 gcdump 里有 41 个大字节数组。
进程卡住：`dotnet-stack`，必要时 `dotnet-dump`。
分类器把连续上涨的保留量标成泄漏，把多次第二代回收标成压力，把 p99 大于 200 标成慢请求。
分类之后仍要回到代码找根：事件处理程序、静态缓存、闭包。

容器里如果关掉了外部诊断，先临时打开 `DOTNET_EnableDiagnostics`，再附加工具。
排障结束再关回去。

## 交给锻坊时要能指出来的事实

日志行是 `Added entry 1 for ada`。
指标累计是 adds 2、duration-sum 12、queue 3。
数据库断开时就绪 Unhealthy、存活 Healthy。
停止后就绪 503、存活 200、新工作 503、旧工作 `done`。
Dockerfile 问题数是 0。
SDK 钉在 11.0.1xx。
CI 在 Ubuntu 和 Windows 上跑解答测试，并确认练习模式失败。

这些事实都有示例输出或测试。
设计备忘里抄这些，不要另写一套没跑过的探针路径。

## 和前几章接上

第 9 章的 `/health` 返回 `ok`。
这一章拆成三条探针路径。
第 10 章的数据库以后可以接到 `DatabaseReady`。
现在用标志模拟断开，规则已经能测。
第 11 章的追踪仍然有用。
这一章补的是日志字段、指标、探针、停止和镜像。
毕业设计要把这些路径留在同一个服务上。

没有 Docker 的机器仍然要跑 Dockerfile 校验。
镜像构建可以留到有 Linux 守护进程的环境。

## 常见错误

- 数据库断开时让存活失败。
- 停止时接受新请求，或掐掉进行中的请求。
- 用 `noble-chiseled` 标签跑 .NET 11。
- 把机密写进日志或 Dockerfile。
- 用转储代替计数器。
- 用睡眠等待停止完成。

## 可运行的例子

```bash
dotnet run --project chapters/12-diagnostics-deploy/examples/DiagnosticsDemo -c Release
dotnet test --project chapters/12-diagnostics-deploy/tests/Ch12.Tests.csproj -c Release -p:CourseMode=Solution
```

示例打印日志、插值洞次数、指标、就绪和存活、收集器分类、Dockerfile 问题数。
最后一行是 `DiagnosticsDemo: ok`。

练习在 [`exercises/ch12`](../../../exercises/ch12)。
解答在 [`solutions/ch12`](../../../solutions/ch12)。
Dockerfile 在 [`container/Dockerfile`](../container/Dockerfile)。

## 检查点

1. 数据库断开时哪一个探针失败？
2. 停止后存活探针的状态码是什么？
3. 最终基础镜像的标签是什么？
4. 排障时 CPU 高先采什么？
5. 机密从哪里来？

<details>
<summary>答案</summary>

1. 就绪。存活仍成功。
2. 200。
3. `mcr.microsoft.com/dotnet/aspnet:11.0-resolute-chiseled`。
4. `dotnet-counters`。
5. 运行环境，不从仓库来。

</details>
