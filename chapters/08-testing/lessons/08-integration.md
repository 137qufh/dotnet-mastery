# 集成测试和容器

单元测试构造对象。
集成测试把几个真实的部件连上，看一条请求或一个进程的结果。
这一章只留最小的一条 HTTP，和第 9 章的 ASP.NET 错开。
容器测试在没有 Docker 的地方跳过，并说明原因。

## WebApplicationFactory

`chapters/08-testing/host/HealthHost` 是一个只映射 `GET /health` 的程序，响应正文是 `ok`。
测试项目引用它，用 `WebApplicationFactory<Program>` 在进程里起这个宿主。

```csharp
HttpClient client = factory.CreateClient();
string body = await client.GetStringAsync("/health", TestContext.Current.CancellationToken);
```

`body` 是 `ok`。
工厂的日志提供程序被清掉，否则测试输出里会混进 `Application started` 和请求日志。
那些行不是断言。
`TestContext.Current.CancellationToken` 传给接受取消标记的调用。
xUnit1051 要求这样写，测试被取消时等待能停下来。

宿主不放进 `examples/`。
自检会对示例执行 `dotnet run`。
`app.Run()` 不返回，自检会一直等到超时。

这不是第 9 章。
没有中间件、没有认证、没有业务路由。
它只证明：工厂能对这个程序发出 HTTP，并读到正文。

## Testcontainers

`Testcontainers` 4.17.0 的 `ContainerBuilder` 可以启动 `alpine:3.20`，命令是 `sleep infinity`，再用 `ExecAsync` 执行 `echo container-ok`。
退出码 0，标准输出包含 `container-ok`。
这需要本机的 Docker 守护进程。

门不是「`docker` 能不能启动」。
`TestcontainersSettings.OS.DockerEndpointAuthConfig` 为空，说明没有可用的端点，跳过，原因是 `Docker is not available. This agent skips the container.`
这台机器就是这条。
端点在时，用它的 `GetDockerClientBuilder` 造出 `DockerClient`，再读 `System.GetSystemInfoAsync().OSType`。
只有 `linux` 才启动 `alpine:3.20`。
别的值跳过，原因里带上实际的 `OSType`。

`windows-latest` 上 `docker info` 是成功的，旧的「进程退出码为 0」因此不会跳过。
Testcontainers 连上的是：

```text
Host: npipe://./pipe/docker_engine
Server Version: 29.7.2
Operating System: Microsoft Windows Server Version 24H2 (OS Build 26100.33828)
```

接着是 `no matching manifest for windows(10.0.26100)/amd64 in the manifest list entries`，然后：

```text
Docker.DotNet.DockerImageNotFoundException : Docker API responded with status code='NotFound',
response='{"message":"No such image: alpine:3.20"}'
```

守护进程在，镜像清单却是 Windows 的。
`OSType == "linux"` 把这条挡在 `StartAsync` 之前。
有 Linux 守护进程的 Ubuntu 运行器会拉镜像并执行。
跳过是环境不是 Linux 容器。失败是 `OSType` 已经是 `linux`，但回声不对。

不要用 `Thread.Sleep` 等容器。
`StartAsync` 完成就表示可以 `ExecAsync`。

## 进程内和进程外

工厂和容器回答的不是同一个问题。
`WebApplicationFactory<Program>` 在测试进程里起宿主，`CreateClient` 得到的是进程内的 `HttpClient`。
没有监听端口，也没有另起 `dotnet`。
`Program` 是 `public partial class`，工厂才能把入口当作泛型参数。
容器是另一个进程。
只有 `OSType` 是 `linux` 时才 `StartAsync`，再 `ExecAsync`。
练习模式不替换宿主项目。
`Health_returns_ok` 仍然通过。
容器测试仍然跳过。
会失败的是调用练习存根的那些测试。

## 常见错误

- 把完整的网站放进这一章的工厂测试。路由和中间件属于第 9 章。
- 让 Web 项目成为 `examples` 下的可运行示例。自检不会停。
- 没有 Docker，或守护进程不是 Linux 时，让测试失败。那是环境，不是产品回归。
- 用 `docker info` 的退出码代替 `OSType`。Windows CI 上 info 成功，alpine 仍然没有对应的镜像清单。
- 在工厂测试里断言控制台日志文本。清掉提供程序之后那些行不存在，合同是 HTTP 正文。

## 可运行的例子

健康检查在 `HostTests`。
容器测试在 `ContainerTests`。
没有 Docker 时你会看到上面的 skip 句子。
有 Docker 时，同一测试应打印不出 skip，并且 `echo` 的输出包含 `container-ok`。

## 检查点

1. `GET /health` 的正文是什么？
2. 为什么清掉日志提供程序？
3. 宿主为什么不在 `examples/`？
4. 没有 Docker 端点时测试是失败还是跳过？
5. Windows CI 上镜像错误的原因是什么？

<details>
<summary>答案</summary>

1. `ok`。
2. 宿主的启动日志会混进测试输出，那些行不是合同。
3. 自检会运行示例直到退出。`app.Run()` 不退出。
4. 跳过。套件仍然通过。
5. 守护进程是 Windows 容器。`alpine:3.20` 没有 `windows/amd64` 的清单，API 返回 `No such image`。

</details>
