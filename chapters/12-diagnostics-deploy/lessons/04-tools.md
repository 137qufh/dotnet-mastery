# 诊断工具

工具回答的问题不同。
`dotnet-counters` 看活着的进程此刻的速率。
`dotnet-trace` 在一段时间里采样调用栈。
`dotnet-stack` 打印当前线程停在哪。
`dotnet-gcdump` 看托管堆上有哪些对象。
`dotnet-dump` 留下转储，事后再看线程。

这一章在 SDK 11 的机器上装到的工具版本是 `10.0.750501`。
工具包的版本号和运行时版本号不是同一个序列。
进程是 `net11.0` 的探针，工具仍然附加上去了。

对那个探针，`dotnet-counters collect` 写出 CSV。
其中几行是：

```text
System.Runtime,dotnet.process.cpu.count ({cpu}),Metric,4
DotNetMastery.DiagProbe,journal.adds (Count / 1 sec),Rate,1240
System.Runtime,dotnet.process.cpu.time (s / 1 sec)[cpu.mode=user],Rate,1.0451639999999998
System.Runtime,dotnet.gc.heap.total_allocated (By / 1 sec),Rate,84005888
System.Runtime,dotnet.process.memory.working_set (By),Metric,213602304
```

CPU 个数是 4。
用户态 CPU 时间每秒大约 1.05 秒，说明有一个核在忙。
分配速率大约每秒 8400 万字节。
工作集大约 2.14 亿字节。
高 CPU 先看 `dotnet.process.cpu.time`。
分配很快再看 `dotnet.gc.heap.total_allocated`。
不要一上来就转储。

`dotnet-stack report` 对同一个探针打出主线程停在：

```text
System.Private.CoreLib!System.Threading.Thread.LongSpinWait(int32)
DiagProbe!Program.<Main>$(class System.String[])
```

这是忙等，不是线程池饥饿。
线程池饥饿时，要看的是队列长度和线程数。
同一次 CSV 里 `dotnet.thread_pool.thread.count` 是 0，`dotnet.thread_pool.queue.length` 是 0。
探针没有把工作丢进线程池。

`dotnet-gcdump collect` 之后，`report` 的开头是：

```text
2,836,671  GC Heap bytes
    3,036  GC Heap objects
16,597  41  System.Byte[] (Bytes > 10K)
```

41 个大字节数组对得上探针里留着的那一批缓冲。
内存泄漏的三种常见根是：事件处理程序没退订、静态缓存只增不减、闭包抓住了大对象。
gcdump 能看见类型和数量。
它不能单独证明「这是泄漏」。
要隔一段时间再采一次，看数量是否只增不减。

`dotnet-dump collect` 写下迷你转储。
`dotnet-dump analyze` 的 `clrthreads` 显示 ThreadCount 是 6。
转储适合进程已经卡住、或者已经不对的时候。
活着的进程先看计数器。

`dotnet-trace collect --duration 00:00:00:02` 写出 `.nettrace`，并转成 speedscope。
采样回答「这段时间 CPU 花在哪」。
它不代替计数器上的速率。

## 先采哪一个

进程还在跑、CPU 高：`dotnet-counters`，再 `dotnet-trace`。
进程还在跑、内存涨：`dotnet-counters` 看分配和工作集，再 `dotnet-gcdump`。
进程卡住：`dotnet-stack`，必要时 `dotnet-dump`。
进程已经退出：只剩事先留下的转储或 gcdump。

工具版本写在课文里，是因为这次安装到的就是 `10.0.750501`。
换机器要重新看 `dotnet tool list -g`。
不要把这次的 1240 和 84005888 当成永远不变的性能数字。
它们是这一次探针上的测量。
机制是：计数器给速率，栈给当前位置，gcdump 给堆上的类型。

## 常见错误

- 用转储代替计数器。转储是一个瞬间，计数器是速率。
- 看见 CPU 高就先 gcdump。先确认是不是用户态 CPU。
- 把 gcdump 里的一次快照直接叫泄漏。要看是否持续增长。
- 线程池计数是 0 时仍按饥饿处理。
- 在没有诊断端口的容器里假设工具一定能附加上去。`DOTNET_EnableDiagnostics=0` 会关掉这条路。

## 练习

这一课的判断落在工具选择上。
分类器在收集器那一课，用样本而不是真的去附加进程。
测试不启动 `dotnet-counters`。
CI 不依赖全局工具。
课文里的输出是这次在本机采到的。

## 可运行的例子

示例不附加诊断工具。
它打印自己的指标和健康结果。
工具输出以这一课引用的 CSV、栈和 gcdump 为准。

## 检查点

1. 高 CPU 时先看哪个工具？
2. 这次探针的用户态 CPU 速率大约是多少？
3. gcdump 里大字节数组有多少个？
4. 主线程停在哪个方法？
5. 什么时候才先转储？

<details>
<summary>答案</summary>

1. `dotnet-counters`。
2. 大约每秒 1.05 秒，CSV 里是 `1.0451639999999998`。
3. 41。
4. `Thread.LongSpinWait`。
5. 进程已经卡住，或者计数器和栈还不够解释现状时。

</details>
