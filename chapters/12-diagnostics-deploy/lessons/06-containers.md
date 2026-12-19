# 容器

容器是进程的文件系统和依赖边界。
构建应当可复现。
不要在最终镜像里再装一套不固定的 SDK。

这一章的 Dockerfile 是多阶段的。
第一阶段用 `mcr.microsoft.com/dotnet/sdk:11.0`，名字是 `build`。
它 `dotnet publish` 出示例。
第二阶段用 `mcr.microsoft.com/dotnet/aspnet:11.0-resolute-chiseled`，名字是 `final`。
.NET 11 的 Ubuntu 代号是 resolute。
`10.0-noble-chiseled` 是上一版的标签，不要抄到 net11.0 上。

chiseled 镜像只带运行所需的最少文件。
没有 shell，没有包管理器。
默认用户不是 root。
Dockerfile 仍写 `USER $APP_UID`。
`APP_UID` 是 1654。
Kubernetes 的 `runAsNonRoot` 认数字用户，所以用变量而不是只写名字。

环境变量：

```text
DOTNET_RUNNING_IN_CONTAINER=true
DOTNET_EnableDiagnostics=0
```

前者告诉运行时自己在容器里。
后者关掉外部诊断通道。
排障时可以再打开。
生产默认关掉，减少附着面。

编排器探测 `/health/live` 和 `/health/ready`。
chiseled 镜像里没有 curl，也没有 shell。
所以 Dockerfile 用注释写下这两条路径，而不是写一条跑不起来的 `HEALTHCHECK curl`。
`DockerfileValidator` 要求文本里出现 `/health/live` 或 `/health/ready`。

`dotnet publish /t:PublishContainer` 可以不写 Dockerfile，由 SDK 选基础镜像。
自包含和 AOT 的推断在 .NET 11 上要显式指定家族，否则可能去找不存在的 noble 标签。
这一章把基础镜像写进 Dockerfile，标签是完整的 `11.0-resolute-chiseled`。
不依赖推断。

容器的内存和 CPU 限制来自 cgroup。
运行时读取这些限制，GC 按可用内存调整。
这次在没有容器限制的机器上，探针打印：

```text
server-gc=False
total-available-mb=11234
```

`GC.GetGCMemoryInfo().TotalAvailableMemoryBytes` 是运行时认为可用的内存。
容器把限制设成 512 MB 时，这个数会跟着变。
不要在容器里仍按宿主机的全部内存去估堆。
CPU 限制同理：`dotnet.process.cpu.count` 在这次机器上是 4。
容器只给 1 个 CPU 时，这个计数会下降。

`DockerfileValidator` 检查：至少两个 `FROM`、非 root 用户、chiseled、`DOTNET_` 设置、健康路径、没有 `PASSWORD=` 或 `TOKEN=`。
提交的 Dockerfile 问题数是 0。
示例打印 `dockerfile-problems=0`。
单阶段、`USER root` 的文本会报出 multi-stage、non-root、chiseled、dotnet-settings、health-probe。
`USER 0` 也不算非 root。

Docker 构建测试是有门的。
这台机器没有 Docker，测试跳过，原因是 Docker 不可用。
Windows 上如果守护进程不是 Linux，也跳过。
静态校验在 Ubuntu 和 Windows 上都跑。

## 发布命令和 Dockerfile

有 Dockerfile 时，构建按文件里的阶段走。
没有 Dockerfile 时，可以用：

```bash
dotnet publish /t:PublishContainer -p ContainerBaseImage=mcr.microsoft.com/dotnet/aspnet:11.0-resolute-chiseled
```

这一章把标签写进文件，校验器才能检查 chiseled、用户和 `DOTNET_` 设置。
`EXPOSE 8080` 只是文档。
真正接流量的端口由宿主的监听地址决定。
测试宿主用临时端口，不依赖 8080。

## 常见错误

- 最终阶段仍用 SDK 镜像。
- 使用 `10.0-noble-chiseled` 去跑 net11.0。
- 以 root 运行。
- 在 chiseled 镜像里写依赖 shell 的 HEALTHCHECK。
- 把密码写进 ENV。
- 忽略 cgroup 限制，按宿主机内存估 GC。

## 练习

`DockerfileValidator.Validate` 返回报告。
问题列表里的名字是固定的：`multi-stage`、`non-root`、`chiseled`、`dotnet-settings`、`health-probe`、`secret`。
练习里这个方法只抛出。
Dockerfile 在 `chapters/12-diagnostics-deploy/container/Dockerfile`。

## 可运行的例子

示例读取仓库里的 Dockerfile，打印 `dockerfile-problems=0`。
`ContainerTests` 锁同一份文件，并在没有 Linux Docker 时跳过构建。

## 检查点

1. .NET 11 的 chiseled 标签是什么？
2. 为什么最终阶段不用 SDK 镜像？
3. 为什么不在 chiseled 镜像里用 curl 做 HEALTHCHECK？
4. 这次非容器进程看到的可用内存大约是多少？
5. 没有 Docker 时，构建测试怎样处理？

<details>
<summary>答案</summary>

1. `11.0-resolute-chiseled`。
2. 运行不需要编译器。SDK 镜像更大，也带更多工具。
3. 镜像里没有 curl，也没有 shell。
4. 11234 MB。这是这台机器上的测量，不是容器限制。
5. 跳过。静态校验仍然运行。

</details>
