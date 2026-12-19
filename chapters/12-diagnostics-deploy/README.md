# 12 诊断、容器与持续集成

状态：**已完成**。

日志用 `LoggerMessage` 留下字段。指标用 `Meter`、计数器、直方图和可观察仪表。探针分成存活、就绪和启动。停止时就绪失败、存活保持成功，进行中的请求做完。镜像是多阶段的 chiseled 构建。CI 继续在 Ubuntu 和 Windows 上跑解答测试，并确认练习桩仍然失败。

示例 [`DiagnosticsDemo`](examples/DiagnosticsDemo/Program.cs) 打印日志行、插值洞次数、指标、就绪和存活、收集器分类，以及 Dockerfile 问题数。最后一行是 `DiagnosticsDemo: ok`。

## 阅读顺序

1. [结构化日志](lessons/01-logging.md)
2. [指标](lessons/02-metrics.md)
3. [存活、就绪和启动探针](lessons/03-health.md)
4. [诊断工具](lessons/04-tools.md)
5. [EventListener 和 DiagnosticListener](lessons/05-listeners.md)
6. [容器](lessons/06-containers.md)
7. [配置和机密](lessons/07-config.md)
8. [容器里的体面停止](lessons/08-shutdown.md)
9. [持续集成和可复现构建](lessons/09-ci.md)
10. [安全和供应链](lessons/10-security.md)
11. [诊断收集器](lessons/11-collector.md)
12. [健康检查和体面停止的宿主](lessons/12-probes.md)
13. [检查点](lessons/13-checkpoint.md)
14. [项目：日志服务的诊断、探针和镜像](lessons/14-project-journal.md)

## 动手

```bash
dotnet run --project chapters/12-diagnostics-deploy/examples/DiagnosticsDemo
dotnet test --project chapters/12-diagnostics-deploy/tests/Ch12.Tests.csproj -c Release -p:CourseMode=Solution
```

不传 `CourseMode` 时测试引用练习。练习在 [`exercises/ch12`](../../exercises/ch12)。解答在 [`solutions/ch12`](../../solutions/ch12)。Dockerfile 在 [`container/Dockerfile`](container/Dockerfile)。

带星号的难题是诊断收集器，以及健康检查加体面停止的宿主。Dockerfile 校验在两个操作系统上都跑。Linux Docker 可用时，构建测试才会真正询问守护进程。

## 交给锻坊的一层

结构化日志、指标、三条健康探针、停止时的排空，以及一份 chiseled 镜像和排障步骤。
