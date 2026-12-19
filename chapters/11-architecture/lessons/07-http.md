# HttpClient 工厂

`new HttpClient()` 放在每次请求里，套接字会停在 `TIME_WAIT`。
进程并不真的把连接用完，但端口会暂时不能复用。
这就是套接字耗尽。
一个静态的 `HttpClient` 活到进程结束，又会把 DNS 结果留在旧连接上。
目标地址变了，客户端还在打旧的 IP。

`IHttpClientFactory` 把这两件事分开。
处理器按 `HandlerLifetime` 轮换，默认常常是 2 分钟。
轮换会丢掉旧的 `HttpMessageHandler`，下一次 DNS 能生效。
`SocketsHttpHandler.PooledConnectionLifetime` 是连接池里一条连接最多活多久。
`JournalClients.CreatePoolingHandler` 把它设成调用方给的时长。
测试锁定 2 分钟和 1 秒两种，不是「只要大于零」。
零或负数抛 `ArgumentOutOfRangeException`。

两个寿命不要混成一个数。
`HandlerLifetime` 管的是工厂手里那个处理器实例活多久。
到期后工厂建一个新处理器，旧的在用完之后释放。
`PooledConnectionLifetime` 管的是这个处理器池里一条 TCP 连接活多久。
连接到期后，下一次请求重新解析 DNS。
只设其中一个，另一个仍可能把旧地址或旧处理器留得太久。
`CreatePoolingHandler` 只设置连接寿命。
`Build` 用 `SetHandlerLifetime` 设置处理器寿命。
测试分别锁这两处，不假设它们自动相等。

类型化客户端是 `JournalClient`。
它只暴露 `GetHealthAsync`，基地址是 `http://journal.example`。
测试用一个不连网的 `HttpMessageHandler` 返回正文 `ok`，并记下路径 `/health`。
工厂因此可以测，而不打开真实套接字。
示例不打外网。

`JournalClient` 的构造函数接收 `HttpClient`。
工厂负责创建和释放处理器。
客户端自己不再 `new HttpClient`。
`GetHealthAsync` 用相对路径 `/health`。
基地址已经在注册时设好。
桩看见的 `PathAndQuery` 必须是 `/health`，不是完整的绝对 URI。

工厂不决定重试。
重试在上一课。
把标准弹性处理器套在工厂上时，默认延迟是真的等待。
测试如果发送请求，就会睡。
所以这一课的测试只解析客户端并读处理器寿命，不发送会重试的请求。

`ConfigurePrimaryHttpMessageHandler` 把测试的桩交给工厂。
生产里这里可以换成 `CreatePoolingHandler` 的返回值。
测试不换，是因为桩已经实现了 `SendAsync`。
第 10 课的追踪处理器还要实现同步的 `Send`，因为那一课走 `HttpClient.Send`。
这一课走 `GetStringAsync`，只重写 `SendAsync` 就够。

## 测试里实际锁定的数字

`CreatePoolingHandler(TimeSpan.FromMinutes(2))` 的 `PooledConnectionLifetime` 是 2 分钟。
`FromSeconds(1)` 就是 1 秒。
`FromSeconds(-1)` 和 `TimeSpan.Zero` 都抛 `ArgumentOutOfRangeException`。
`Build` 的处理器寿命同样拒绝零。
`Build(null!, ...)` 抛 `ArgumentNullException`。

类型化客户端的请求 URI 是基地址加相对的 `/health`。
桩记下 `RequestUri.PathAndQuery`，必须是 `/health`。
正文是 `ok`。
状态码不是断言的重点。
`GetStringAsync` 在非成功状态时会抛。
桩返回 200，所以读到字符串。

工厂每次测试新建 `ServiceProvider`。
不要把提供者放进静态字段。
那又变成了一个活过测试的客户端。
`await using` 会释放它。

DNS 的失败模式在课文里，不在测试里制造一个真的解析。
真的解析会让 CI 依赖网络。
寿命属性是我们可以精确比较的那一部分。
套接字耗尽的机制是：短命客户端关闭连接后，操作系统仍把端口留在 `TIME_WAIT`。
工厂复用处理器，避免每个调用都走一遍这个关闭。

`PooledConnectionLifetime` 设成 `InfiniteTimeSpan` 时，连接可以一直留着。
工厂仍会轮换处理器，但池里的旧连接在处理器被丢掉之前继续用旧 DNS。
两个寿命都要有上限，DNS 变更才有机会生效。

## 常见错误

- 在循环里 `new HttpClient()` 并 `Dispose`。`TIME_WAIT` 仍在。
- 静态 `HttpClient` 从不轮换，DNS 变更看不见。
- 把 `PooledConnectionLifetime` 设成 `InfiniteTimeSpan`，然后说工厂已经解决了 DNS。
- 在单元测试里打真实主机来证明工厂存在。
- 把 `HandlerLifetime` 和 `PooledConnectionLifetime` 当成同一个设置。

## 练习

`JournalClients.CreatePoolingHandler` 在寿命不是正数时抛出。
返回的处理器只改 `PooledConnectionLifetime`。
不要在这里顺便打开重试。

`JournalClients.Build` 注册类型化客户端，基地址是 `http://journal.example`。
主处理器是调用方传入的那个。
处理器寿命用 `SetHandlerLifetime`。
返回建好的 `ServiceProvider`。

`JournalClient.GetHealthAsync` 调用 `GetStringAsync`，相对路径是 `/health`。
练习里这个方法和私有的 `Read` 都只抛出。

## 可运行的例子

寿命和 `/health` 在 `HttpTests`。
示例进程不创建套接字。
它要证明的出站行为是熔断和追踪，不是 DNS。

## 检查点

1. 每次请求 new 一个客户端，耗尽的是什么？
2. 静态客户端留住的是什么？
3. `HandlerLifetime` 和 `PooledConnectionLifetime` 各管什么？
4. 测试如何避免真实网络？
5. 为什么这一课不调用 `AddStandardResilienceHandler` 再发送？
6. 类型化客户端的路径为什么是相对的？

<details>
<summary>答案</summary>

1. 处于 `TIME_WAIT` 的套接字，端口暂时不能复用。
2. 旧的 DNS 结果。
3. 前者轮换处理器。后者限制池里一条连接的寿命。
4. 主处理器是返回 `ok` 的桩，路径必须是 `/health`。
5. 它的默认重试会真的等待。熔断和次数在上一课用假时钟测。
6. 基地址已经是 `http://journal.example`。桩断言的是 `/health`。

</details>
