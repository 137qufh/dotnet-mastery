# 流、SSE 和取消

有的响应不是一个 JSON 对象。
`IAsyncEnumerable` 适合「一段一段产出，框架替你枚举」的列表。
服务器发送事件（SSE）适合「客户端留着连接，服务器按自己的节拍写 `data:` 帧」。
本章的 `/events` 是 SSE，不是把三帧收成一个数组再返回。

间隔来自 `JournalLimits.EventInterval`。
为 0 时循环不调用 `Task.Delay`。
正文是：

```text
data: 0

data: 1

data: 2

```

`Content-Type` 是 `text/event-stream`。
`StreamProbe` 数到 3 帧。
这是功能测试，不证明取消。

## 取消必须进 Delay

间隔大于 0 时，帧和帧之间是：

```csharp
await Task.Delay(interval, time, cancellationToken);
```

`time` 是注册进来的 `TimeProvider`。
`cancellationToken` 是 Minimal API 注入的请求中止标记，也就是客户端断开。
假时钟不会自己往前走，所以一小时的间隔会停在 `Delay` 上，直到标记取消或者测试拨动时钟。
断开测试不拨时钟。
它等 `StreamProbe.First()`（第一帧已经写入），再取消 `HttpClient` 的标记。
`Done()` 必须完成，并且帧数是 1，不是 3。
如果 `Delay` 不接收这个标记，服务器会把剩下的帧写完，或者把测试挂住。

不要用 `Thread.Sleep` 模拟间隔。
睡眠既不能被请求取消干净地打断，也不能在测试里拨快。
`Task.Delay` 的 `TimeProvider` 重载两件事都做了。

限流和取消是两套机制。
限流在进处理器之前拒绝多余的请求，状态 429。
取消发生在已经 200、正在写帧的那条连接上。
第三次连接被拒绝时，处理器不该再 `Frame()`。
已经开始的那条，取消之后停在下一帧之前。

## IAsyncEnumerable 的位置

列表 `GET /entries` 返回的是已经材料化的 `IReadOnlyList`，不是异步流。
条目在内存里，一次锁内复制出来即可。
如果下一章的查询会逐行从数据库读，端点可以返回 `IAsyncEnumerable<StoredEntry>`，让序列化器边读边写。
那仍然是一个 HTTP 响应，不是 SSE。
客户端不保持「订阅」，读完正文连接就结束。
SSE 的合同是多帧和 `text/event-stream`。
不要把这两种流写成同一个测试。

gRPC 的 `Watch` 是服务器流，写完现有条目就结束。
它也遵守 `ServerCallContext.CancellationToken`。
空存储时 `MoveNext` 直接是 false。
那是有限的流。
真正的订阅如果永远不 `Complete`，必须在取消时退出循环，否则客户端断开后服务器还握着那次调用。

## 探针怎样避免读半截流

TestServer 不一定在 `FlushAsync` 之后就把第一帧交给 `ReadAsync`。
断开测试因此不读响应流。
`StreamProbe.Frame` 在第一帧写入时完成 `First()`。
测试等到这个信号，取消 `HttpClient` 那次 `GetAsync` 的标记，再等 `Done()`。
`ReadFrames()` 必须是 1。
`Done()` 在 `finally` 里完成，所以取消路径和写满三帧的路径都会把等待者放开。
间隔为 0 的测试则把整个正文读成一个字符串，和三帧常量比较。
两条测试不要合成一个：一个证明媒体内容和帧数，一个证明取消停在第一帧。
假时钟的起点是 `2026-12-05T08:00:00Z`，测试不调用 `Advance`。
如果有人把 `Delay` 换成不看标记的睡眠，`Done()` 不会在取消后完成，套件会挂住。
零间隔那次的 `Content-Type` 是 `text/event-stream`，不是 `text/plain`。
三帧之间各有一个空行，断言是整段字符串相等，不是「包含 data:」。
只写包含会让缺了最后一帧的响应仍然通过。
取消测试不读流，是因为测试服务器可能把已刷新的字节留到响应结束才交给 `ReadAsync`。
那样的话测试会堵在读上，永远走不到 `Cancel`。
探针在服务器进程里，第一帧写入时就发信号。

## 三帧的正文，以及 429 不写帧

间隔为 0 时，`GetStringAsync` 得到的整段是：

```text
data: 0

data: 1

data: 2

```

比较用整段相等。
每一帧是 `data:`、空格、序号、换行、再一个换行。
最后一帧后面没有第四帧。
`Cache-Control` 设成 `no-cache`，避免中间的输出缓存把第一帧当成完整响应。
这条路由没有 `CacheOutput`。
限流中间件在处理器之前。
窗口里的第三次 `GET /events` 是 429，处理器里的 `Frame()` 不会为这次拒绝加一。
已经占住许可、正在 `Delay` 的那条连接，取消的是它的请求标记，不是把许可退回去。
所以取消测试的帧数是 1，而 429 测试看的是状态码，两者不要互相推断。

## 常见错误

- `Task.Delay` 不传请求标记。客户端断开后循环继续写已经结束的响应。
- 用墙钟的 `DateTime.Now` 决定下一帧。测试无法拨动，CI 上就变成睡眠。
- 把 SSE 的三帧收成 JSON 数组再断言「流式」。媒体类型仍然是 `application/json`。
- 在另一条线程上使用 `HttpContext`。响应可以在等待之后、仍在这次请求上接着写；不能把 `HttpContext` 交给线程池上的另一个工作者同时写。
- 限流和取消合成一个断言。429 是没进处理器，取消是进了之后停下来。

## 练习

`StreamProbe` 的 `Frame`、`First`、`Done`、`Finish`、`ReadFrames` 在练习里都抛出。
解答里第一帧完成 `First`，`Finish` 在端点的 `finally` 里。
事件循环本身是 `JournalRoutes` 的私有方法，不在公开签名里。
你要改的是间隔、标记和探针这三处一起工作，而不是把循环的局部变量暴露成 API。

## 可运行的例子

示例把 `EventInterval` 设成 0，不订阅 `/events`，避免演示进程停在 `Delay` 上。
三帧和取消分别在 `EdgeTests.Events_with_a_zero_interval_write_three_frames` 和 `Cancelling_the_client_stops_the_event_stream`。

## 检查点

1. 间隔为 0 时正文是什么？
2. 断开测试为什么不等待一小时？
3. `Delay` 的标记从哪来？
4. SSE 和 `IAsyncEnumerable` 的客户端模型有什么差别？
5. 429 和取消各发生在什么时候？

<details>
<summary>答案</summary>

1. 三帧 `data: 0`、`data: 1`、`data: 2`，中间是空行。
2. 假时钟不前进。取消标记结束 `Delay`，探针停在 1 帧。
3. Minimal API 注入的 `CancellationToken`，对应这次请求的中止。
4. 异步枚举是一个读完即止的响应。SSE 是按帧保持的事件流。
5. 429 在进入处理器之前。取消在已经开始写帧之后。

</details>
