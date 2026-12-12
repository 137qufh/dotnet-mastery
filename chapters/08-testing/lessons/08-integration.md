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

这台机器上没有 `docker` 可执行文件。
`Process.Start` 抛出 `Win32Exception`。
测试捕获任何启动失败，然后：

```text
Assert.SkipWhen(!await DockerIsAvailable(), "Docker is not available. This agent and Windows CI skip the container.");
```

运行结果是 skipped，套件退出码 0。
Windows 的 GitHub 托管运行器不保证有可用的 Linux 容器守护进程，所以这条测试在那边也会跳过。
有 Docker 的 Ubuntu 运行器会真的拉镜像并执行。
跳过和失败不同：跳过是环境不具备，失败是 Docker 在、但回声不对。

不要用 `Thread.Sleep` 等容器。
`StartAsync` 完成就表示可以 `ExecAsync`。

## 进程内和进程外

工厂和容器回答的不是同一个问题。
`WebApplicationFactory<Program>` 在测试进程里起宿主，`CreateClient` 得到的是进程内的 `HttpClient`。
没有监听端口，也没有另起 `dotnet`。
`Program` 是 `public partial class`，工厂才能把入口当作泛型参数。
容器是另一个进程。
`ContainerBuilder("alpine:3.20").WithCommand("sleep", "infinity")` 先让容器活着，`ExecAsync(["echo", "container-ok"])` 再在里面执行。
`ExecResult.ExitCode` 要等于 0，`Stdout` 要包含 `container-ok`。
探测用 `Process.Start` 跑 `docker info`。
这台机器上没有这个可执行文件，抛的是 `Win32Exception`。
`catch (Exception)` 把它收成「不可用」，然后 `SkipWhen`。
只写 `FileNotFoundException` 时，这个异常会漏出去，测试变红。

练习模式不替换宿主项目。
`Health_returns_ok` 仍然通过。
容器测试仍然跳过。
会失败的是调用练习存根的那些测试。

## 常见错误

- 把完整的网站放进这一章的工厂测试。路由和中间件属于第 9 章。
- 让 Web 项目成为 `examples` 下的可运行示例。自检不会停。
- 没有 Docker 时让测试失败。那是环境，不是产品回归。
- 忽略 `Win32Exception`。找不到 `docker` 时抛的是它，不是 `FileNotFoundException`。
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
4. 没有 `docker` 时测试是失败还是跳过？
5. 找不到可执行文件时实际的异常类型是什么？

<details>
<summary>答案</summary>

1. `ok`。
2. 宿主的启动日志会混进测试输出，那些行不是合同。
3. 自检会运行示例直到退出。`app.Run()` 不退出。
4. 跳过。套件仍然通过。
5. `Win32Exception`。只捕获 `FileNotFoundException` 会让测试红。

</details>
