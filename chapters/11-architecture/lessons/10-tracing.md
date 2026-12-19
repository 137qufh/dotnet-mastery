# 追踪、度量和日志

一次请求穿过 HTTP 和消息时，日志行对不齐。
追踪用同一条 trace id 把跨度串起来。
度量是计数。
日志是你写的文本。
三者不是三个日志框架。

`JournalTelemetry` 的 `ActivitySource` 和 `Meter` 都叫 `DotNetMastery.Chapter11`。
计数器名是 `journal.adds`。
`MeterListener` 在测试里收到加 1。
没有监听器时，`StartActivity` 会返回 null。
所以 `TraceHop` 先建 `TracerProvider`，再开工。

`TraceHop.Hop` 在进程内做一次 HTTP 和一次通道传递。
顺序是：

1. `ingress`
2. `http.client`，父级是 ingress。客户端把 `Activity.Id` 放进 `traceparent`。
3. 处理器解析 `traceparent`，开 `http.server`。父级是客户端跨度。
4. 处理器把服务器跨度的 trace id 和 span id 写入通道。
5. `message.handle` 用这个父级开消费者跨度。

内存导出器在 `ForceFlush` 之后给出这些跨度。
测试不锁 span id 的具体十六进制。
它锁关系：

- `http.server` 的父级等于 `http.client` 的 id。
- `message.handle` 的父级等于 `http.server` 的 id。
- 三者的 trace id 相同。
- `ingress` 的父级是 `0000000000000000`。

`ArchitectureDemo` 把同一关系打成 `trace-parent-ok=true`。
处理器必须实现同步的 `Send`。
`HttpClient.Send` 不会调用只重写了 `SendAsync` 的处理器。

日志仍然有用，但这一课不把追踪当成「多写一行 console」。
没有父级关系的 Activity 只是又一条孤立记录。

OpenTelemetry 包钉在 1.15.3。
`OpenTelemetry.Api` 的旧版本有已知的公告，所以三个包一起升。
内存导出器只在测试和这一跳里用。
生产把同一条源接到 OTLP，名字仍是 `DotNetMastery.Chapter11`。

★ 跨 HTTP 和通道的父子关系是这一章的难题之一。
载体里放的是服务器跨度的 trace id 和 span id。
消费者用这两段字符串重建父级上下文。
只把标题放进通道，追踪会在消息这一跳断开。

## 导出器里的四条记录

`TraceHop.Hop` 返回的列表按结束顺序，不一定按开始顺序。
测试用名字查找，不用下标。
`http.server` 的 `Parent` 字符串等于 `http.client` 的 `Id`。
`message.handle` 的 `Parent` 等于 `http.server` 的 `Id`。
`http.client` 的 `Parent` 等于 `ingress` 的 `Id`。
三条非根跨度的 `Trace` 相等。
根的 `Parent` 是 16 个 0。

`traceparent` 来自客户端活动的 `Id`。
处理器用 `ActivityContext.TryParse`。
解析失败会抛 `traceparent was missing.`。
服务器活动若是 null，抛 `The server span was not recorded.`。
那表示提供者没有监听这个源。
`AddSource(JournalTelemetry.Name)` 必须和 `ActivitySource` 的名字一致。

通道是无界的。
处理器 `TryWrite` 一条载体，里面是 trace id 和 span id 的字符串。
消费者在 HTTP 调用返回之后才 `TryRead`。
这次是同步处理器，写在 `Send` 返回之前完成。
所以读得到。
如果写发生在另一个线程且没有等待，`TryRead` 可能是 false。
现在的实现不跨线程写。

`http.client` 的种类是 `ActivityKind.Client`。
`http.server` 是 `Server`。
`message.handle` 是 `Consumer`。
种类不改变父子关系，但导出之后，后端靠它区分进出站。
测试锁的是名字和父级，不锁种类。
种类仍按这个约定写，不要把服务器跨度标成客户端。

计数器和追踪分开测。
`MeterListener` 只在仪器名是 `journal.adds` 时启用。
`Adds.Add(1)` 之后，看到的总和是 1。
没有监听器的进程里，这句仍然可以调用，只是没人记。
源的名字和 Meter 的名字相同。
计数器的名字是 `journal.adds`，不要和源的名字混用。

相关 id 在这一跳里就是 trace id。
HTTP 头传递它。
通道载体再传递它。
日志若要能对上，写日志时带上当前的 trace id。
这一课的测试不截日志文本。
它先保证跨度真的连上。
日志对不齐时，先查父级，再查有没有人把 trace id 写进那一行。

## 常见错误

- 在没有 `TracerProvider` 时断言 `Activity.Current` 非空。
- 锁死某一次运行的 span id。
- 只重写 `SendAsync`，同步 `Send` 抛 `NotSupportedException`。
- 消息跨度不带父级上下文，trace id 因此断开。
- 把度量和追踪当成同一种导出。计数器走 `MeterListener`，跨度走内存导出器。

## 练习

`TraceHop.Hop` 建立提供者、打开根跨度和客户端跨度、发送请求、读通道、打开消费者跨度、刷新导出器。
返回的 `SpanLink` 带名字、父级、自身 id 和 trace id。
`ServerHandler` 同时实现 `Send` 和 `SendAsync`。
解析 `traceparent` 失败就抛，不要开一条没有父级的服务器跨度。

## 可运行的例子

```text
trace-parent-ok=true
```

来自 `ArchitectureDemo`。
四个名字和父级关系在 `TraceTests`。

## 检查点

1. 源和 Meter 的名字是什么？
2. `message.handle` 的父级是谁？
3. `ingress` 的父级 id 是什么？
4. 为什么要 `ForceFlush`？
5. 同步 `Send` 没重写时会怎样？
6. 通道载体里放什么，追踪才不会在消息这一跳断开？

<details>
<summary>答案</summary>

1. `DotNetMastery.Chapter11`。计数器是 `journal.adds`。
2. `http.server`。
3. `0000000000000000`。它是根。
4. 内存导出器在这时才保证把已结束的跨度交出来。
5. `NotSupportedException`，说明同步方法不受支持。
6. 服务器跨度的 trace id 和 span id。

</details>
