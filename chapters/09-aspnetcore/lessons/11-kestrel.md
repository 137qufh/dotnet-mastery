# Kestrel、请求寿命和停机

Kestrel 是默认的服务器。
示例把协议设成 HTTP/1.1 和 HTTP/2，听环回地址的端口 0。
`StartAsync` 之后 `IServerAddressesFeature` 给出真正的 URL。
`ApiDemo` 的 `HttpClient` 打的是这个地址，所以课文里的状态行来自一次真实的套接字，不是手写的字符串。
测试工厂把服务器换成 TestServer。
管道相同，但没有第二次绑定端口。
Windows 和 Ubuntu 的 CI 因此不必争用固定端口。

## HttpContext 不是线程安全的

一次请求有一个 `HttpContext`。
在等待之后，仍由这次请求继续写 `Response`，这是允许的。
`/events` 在 `await Task.Delay` 之后再 `WriteAsync`，标记就是这次请求的中止标记。
不允许的是把 `HttpContext` 交给另一个工作者，和请求线程同时读 `Request` 或写 `Response`。
也不要在 `Task.Run` 里使用它。
同步上下文不会替你把调用送回 Kestrel 的那个连接。
需要留到等待之后的值，在等待之前抄到局部变量：跟踪 id、已经解析的主体、`RequestAborted`。
抄的是值或标记，不是整个上下文。

本章没有一个「故意从另一条线程碰 HttpContext 让它崩溃」的测试。
那种崩溃不稳定，修不了就变成上一章说的竞态。
合同是：取消标记进 `Delay`，断开之后帧数停在 1。
那是请求寿命，不是数据竞争的演示。

## 停机

`HoldGate` 把 `POST` 停在端点里，条目还没写。
`WebApplicationFactory.DisposeAsync` 停宿主。
挂起的 `SendAsync` 以 `HttpRequestException`、`ObjectDisposedException` 或 `TaskCanceledException` 结束。
测试不锁其中一种，三种都表示客户端没有拿到 201。
锁死一种会把「Kestrel 怎样包装中止」变成合同。
重要的是请求没有一直挂到 CI 超时，存储里也不该凭空多出一条。
停机取消的是还在等待的那次调用，不是把已经写完的 201 改掉。

`StopAsync` 给正在运行的请求一个截止。
示例在 `finally` 里调用它，所以正常路径也会把监听停掉。
如果示例用 `Run`，自检的 `dotnet run` 不会返回。

端口 0 和 TestServer 是两套入口，同一份 `JournalApplication.Build`。
不要为了测试再写一个只含路由的迷你宿主，否则顺序和中间件会和真的进程分叉。
上一章的 `HealthHost` 是单独的最小程序。
这一章的健康检查就在日志宿主的 `/health` 上。

## 响应头里的服务器名

示例每一段都有：

```text
< Server: Kestrel
```

这是 Kestrel 加上的，不是应用代码写的。
`Date` 头随运行时间变化，测试和示例都不比较它。
`Content-Length: 2` 配 `ok`，`Content-Length: 0` 配 401 和 404。
201 使用 `Transfer-Encoding: chunked`，因为 JSON 由结果执行器写出，没有预先量长度。
这些差别说明响应是服务器生成的，不是测试把字符串拼出来再断言自己。

停机测试在 `HoldGate.Arrived` 之后调用 `DisposeAsync`。
此时 `Add` 还没执行。
客户端任务结束，异常是 `HttpRequestException`、`ObjectDisposedException` 或 `TaskCanceledException` 之一。
三种都接受，是因为合同是「不再挂起」，不是某一种包装。
`HoldGate` 停住的位置在 `Add` 之前。
停机之后不应该出现 id 为 1 的条目。
测试不断言存储，因为工厂已经释放，客户端连不上了。
它断言的是挂起的 `SendAsync` 结束。
如果端点在等待之前就写入了条目，停机测试会把「已经成功的创建」误当成取消。
所以等待点放在存储调用之前，这是测试缝，不是生产路径。
生产的 `Build` 不注册 `HoldGate`，`GetService` 得到 null，创建不会停。

## 一次请求的寿命

Kestrel 接受连接，把这次请求的 `HttpContext` 交给管道。
`HttpContext.RequestAborted` 在两件事上完成：客户端取消，或者宿主停止。
SSE 的 `Delay` 用的是 Minimal API 注入的那个标记，它就是 `RequestAborted`。
断开测试取消的是客户端的 `GetAsync`。
停机测试释放的是工厂，从而 `StopAsync`。
两条路径都要让还在等待的工作结束，但停的不是同一种调用。
断开之后已经写出的第一帧留在已发送的字节里，服务器不再写第二帧。
停机发生在 `Add` 之前，所以客户端不会收到 201。
`Run` 的 `finally` 会释放宿主。
这就是 `DeferredHost` 在启动失败时可能看见已释放容器的原因，细节在选项那一节。
这里要记住的是：停机和启动失败都会释放 `IServiceProvider`。
还要再用它解析服务，得到的是 `ObjectDisposedException`，对象名是 `IServiceProvider`。

## 常见错误

- 测试绑定 `localhost:5000`。两个程序集并行时端口被占。
- 在 `Task.Run` 里用 `HttpContext.Request`。
- 停机测试断言某一种异常的全名。
- `Run` 放在示例里。进程不退出，自检失败。
- 为测试复制一套不含 CORS 和授权的管道。生产的顺序不会被这套测试看见。

## 练习

`HoldGate.Arrived`、`Enter`、`WaitAsync`、`Release` 是测试缝的公开方法。
练习里它们抛出。
解答用两个 `TaskCompletionSource`：一个表示已经进入等待，一个表示可以继续。
生产宿主不注册这个类型。
`Program.Main` 在练习里抛出，在解答里 `Build` 然后 `Run`。
示例不调用 `Main`，它自己 `StartAsync` 和 `StopAsync`，否则 `Run` 不会返回。
端口 0 的实际地址只在启动之后才能读到。
`ApiDemo` 用它做 `HttpClient.BaseAddress`。
课文因此不写死 `http://127.0.0.1:5000`。
协议是 `Http1AndHttp2`，所以同一端口可以接示例的 HTTP/1.1。
gRPC 需要的 HTTP/2 留在测试服务器上，不放进示例的退出路径。
示例的 `finally` 调用 `StopAsync`，即使前面的断言失败也会把监听停掉。
否则自检的下一个示例可能撞上还没退出的进程。这里没有固定端口，但文件句柄和挂起的接受循环仍然该结束。
自检跑完全部示例，包括这一章，退出码是 0。
那次运行盖住了 `ApiDemo` 的 `StopAsync`。

## 可运行的例子

`ApiDemo` 打印的 `Server: Kestrel` 来自环回上的真实响应。
停机那条在 `EdgeTests.Stopping_the_host_cancels_a_held_request`。

## 检查点

1. 示例怎样避免固定端口？
2. 等待之后写响应，和在另一条线程上用 `HttpContext`，差别是什么？
3. 断开测试证明了哪一种寿命？
4. 停机测试为什么接受三种异常？
5. 为什么测试不另起一个只有路由的宿主？

<details>
<summary>答案</summary>

1. Kestrel 听端口 0，地址从 `IServerAddressesFeature` 读。测试则用 TestServer。
2. 前者仍是这一次请求。后者是并发使用同一个不是线程安全的对象。
3. 客户端取消之后，服务器停在下一帧之前。
4. 包装类型不是合同。合同是调用结束，而不是挂住。
5. 中间件顺序和授权会和 `JournalApplication` 分叉。

</details>
