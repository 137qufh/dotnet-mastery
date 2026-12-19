# EventListener 和 DiagnosticListener

工具是给人看的。
进程里也可以自己听。

`EventListener` 接收运行时事件源。
`GcEventCounter` 在源名字是 `Microsoft-Windows-DotNETRuntime` 时启用 GC 关键字 `0x1`。
级别用 Verbose。
这次探针列出的 GC 开始事件名是 `GCStart_V2`。
监听器也接受 `GCStart` 和 `GCStart_V1`，避免只认一个名字。

强制一次完整回收之后，计数会增加。
事件不一定在 `GC.Collect` 返回的那一瞬间已经送到监听器。
所以测试不在 Collect 之后立刻断言计数。
它等待 `WaitForCollectionAsync`。
事件到达时，监听器完成这个任务。
这不是睡眠。
取消令牌来自测试上下文。

新的计数器从 0 开始。
已经看见过一次之后，再等会立刻完成。
`ListenerTests` 锁这两件事。

`DiagnosticListener` 是另一条总线。
ASP.NET Core 用它发布请求开始和结束。
这一章的宿主测试直接打 HTTP，不靠这条总线做断言。
总线适合在进程里记「这次请求开始了」。
它不代替健康检查，也不代替指标。

MeterListener 在指标那一课。
它听的是 `System.Diagnostics.Metrics`。
EventListener 听的是 EventSource。
两个都可以在进程里用。
名字不要混：Meter 的名字是 `DotNetMastery.Chapter12`，运行时事件源的名字是 `Microsoft-Windows-DotNETRuntime`。

启用事件要在回收之前。
监听器构造时会收到已经存在的事件源。
`OnEventSourceCreated` 里调用 `EnableEvents`。
如果只构造、不启用，回调不会因为 GC 关键字而来。
这次失败过的写法是：关键字和级别不够，Collect 之后计数仍是 0。
改成 Verbose 并等待事件之后，测试稳定通过。

## 事件到达的顺序

构造 `GcEventCounter`。
运行时源出现，监听器启用 GC 关键字。
测试调用 `GC.Collect(2, Forced, blocking: true, compacting: true)`。
运行时发出 `GCStart_V2`。
`OnEventWritten` 增加 `Starts`，并完成等待任务。
测试再断言 `Starts` 大于 0。

不要在监听器回调里做重活。
回调跑在运行时的事件路径上。
这一章只加一和完成任务。

`DiagnosticListener.AllListeners` 可以订阅所有诊断监听器。
订阅之后还要再订阅具体的那个监听器。
漏掉第二步，回调不会来。
这一章不把 HTTP 事件收进测试断言，是因为宿主测试已经能看见状态码。
课文把两条总线分开，避免把「请求返回 200」和「诊断事件到了」当成同一件事。

容器里如果 `DOTNET_EnableDiagnostics=0`，外部工具附加上不来。
进程内的 EventListener 仍是这个进程自己的代码。
关掉外部诊断，不等于进程内监听器消失。
生产镜像可以关外部诊断，排障时再打开。
这是容器那一课的设置，不是监听器自己的开关。

## 这次为什么先失败

第一次监听器用 Informational 和关键字 `0x1`。
`GC.Collect` 之后立刻读计数，结果仍是 0。
同一台机器上，Verbose 加 `EventKeywords.All` 能列出 `GCStart_V2`。
所以事件名不是 `GCStart`。
后来的实现认 `GCStart_V2`，并用任务等待事件到达。
测试不再假设 Collect 返回时回调已经跑完。

新计数器的 `Starts` 是 0。
看见一次回收之后，再次等待会立刻返回。

等待使用测试上下文的取消令牌。
事件一直不来时，测试会因取消而失败，而不是永远挂住。
监听器释放之后，不再接收后续事件。

## 常见错误

- Collect 之后立刻读计数，不等事件。
- 只认 `GCStart`，不认 `GCStart_V2`。
- 把 MeterListener 和 EventListener 当成同一个 API。
- 在事件回调里分配大量对象，干扰正在观察的 GC。
- 以为关掉 `DOTNET_EnableDiagnostics` 会停掉进程内监听器。

## 练习

`GcEventCounter` 启用运行时 GC 事件，识别开始事件，并提供 `WaitForCollectionAsync`。
练习里这些方法只抛出。
`Starts` 是自动属性。

## 可运行的例子

示例不强制 GC。
`ListenerTests` 强制回收，并等待监听器看见开始事件。

## 检查点

1. 运行时事件源的名字是什么？
2. 这次看到的 GC 开始事件名是什么？
3. 为什么测试要等待，而不是 Collect 之后立刻断言？
4. MeterListener 和 EventListener 各听什么？
5. `DOTNET_EnableDiagnostics=0` 会停掉进程内的 EventListener 吗？

<details>
<summary>答案</summary>

1. `Microsoft-Windows-DotNETRuntime`。
2. `GCStart_V2`。
3. 事件可能在 Collect 返回之后才送到监听器。等待的是事件，不是一段固定睡眠。
4. MeterListener 听指标。EventListener 听 EventSource。
5. 不会。那是外部诊断通道。

</details>
