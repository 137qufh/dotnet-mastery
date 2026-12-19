# 指标

日志回答「发生了什么」。
指标回答「发生了多少、有多慢、队伍有多长」。

`JournalMetrics` 使用 `System.Diagnostics.Metrics`。
Meter 的名字是 `DotNetMastery.Chapter12`。
计数器是 `journal.adds`。
直方图是 `journal.request.duration`，单位 `ms`。
可观察仪表是 `journal.queue.depth`。
仪表在有人读取时才回调，返回当前队列长度。

`MetricCapture.Read` 用 `MeterListener` 收集这一次的测量。
它只启用这个 Meter 上的仪器。
计数器的测量加进 `Adds`。
直方图的每次记录让 `DurationCount` 加一，并把值加进 `DurationSum`。
读完回调之后调用 `RecordObservableInstruments`，仪表才把队列写进快照。

`DiagnosticsDemo` 加两次、记录 12 毫秒、把队列设成 3，打印：

```text
adds=2
duration-sum=12
queue=3
```

负的时长和负的队列深度抛 `ArgumentOutOfRangeException`。
零是合法的。
两次 `Read` 互不影响。
第一次加一，第二次什么都不做，第二次的 `Adds` 是 0。

`dotnet-counters` 也能看见自定义 Meter。
对一个正在跑的探针进程，CSV 里出现过：

```text
DotNetMastery.DiagProbe,journal.adds (Count / 1 sec),Rate,1240
```

那是每秒速率，不是这一章测试里的累计次数。
测试锁累计值，因为 `MeterListener` 收到的是每次 `Add` 的测量。
工具看到的是一段时间里的速率。
两种读法不要混成同一个断言。

计数器适合「加了多少篇」。
直方图适合「这次请求花了多少毫秒」。
仪表适合「现在队列里有几件」。
不要用计数器去表示当前深度。
深度会下降，计数器只往上加。

## 监听器实际收到的名字

`journal.adds` 的测量类型是 `int`。
`journal.request.duration` 的测量类型是 `double`。
`journal.queue.depth` 也是 `int`，但是可观察的。
回调里按仪器名字分支。
名字写错，快照就停在 0，测试会红。

`RecordObservableInstruments` 必须在观察动作之后。
先读仪表再改队列，读到的是旧值。
示例先 `SetQueue(3)`，再让捕获器读仪表。

Meter 要释放。
测试用 `using`。
不释放的 Meter 会留在进程的仪器列表里，下一次监听可能看到上一份测试的仪器。

第 11 章的 Meter 叫 `DotNetMastery.Chapter11`。
这一章换了名字。
监听器按名字过滤，两章的计数不会加在一起。

## 一次捕获里的三步

先启动监听器，再执行观察动作，最后读可观察仪表。
观察动作里调用 `Add`、`RecordDuration`、`SetQueue`。
监听器在仪器发布时启用它们。
如果先读仪表，队列还是旧值。
示例的顺序是先改队列，再捕获，所以 `queue=3`。

直方图可以记录多次。
两次记录 3 和 4，次数是 2，总和是 7。
计数器调用四次，`Adds` 是 4。
这些累计值和 `dotnet-counters` 的每秒速率不是同一个量。

## 常见错误

- 用计数器表示当前队列长度。
- 读可观察仪表之前不调用 `RecordObservableInstruments`。
- 监听所有 Meter，把运行时自己的仪器也算进来。
- 把 `dotnet-counters` 的每秒速率和测试里的累计次数当成同一个数。
- 负的时长仍记录进去。

## 练习

`JournalMetrics.Add` 给计数器加 1。
`RecordDuration` 记录直方图。
`SetQueue` 只改字段，仪表回调读这个字段。
`MetricCapture.Read` 负责启用仪器、执行回调、读取仪表。
练习里这些方法只抛出。

## 可运行的例子

示例打印 `adds=2`、`duration-sum=12`、`queue=3`。
`MetricTests` 锁同样的累计规则，以及负值被拒绝。

## 检查点

1. 三个仪器分别叫什么？
2. 示例里队列仪表读到多少？
3. 为什么可观察仪表要单独读一次？
4. 计数器能不能表示会下降的深度？
5. `dotnet-counters` 里 `journal.adds` 那一行是累计还是速率？

<details>
<summary>答案</summary>

1. `journal.adds`、`journal.request.duration`、`journal.queue.depth`。
2. 3。
3. 仪表的值在 `RecordObservableInstruments` 时才回调出来。
4. 不能。计数器只增加。
5. 速率。那一行写着 `Count / 1 sec`，测量值是 1240。

</details>
