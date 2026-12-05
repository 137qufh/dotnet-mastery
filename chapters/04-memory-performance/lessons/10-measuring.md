# 怎么读一次测量

`GC.GetAllocatedBytesForCurrentThread` 回答「这个线程新分配了多少」。
它不回答停顿有多长，也不回答别的线程在做什么。
基准回答「这一小段代码重复很多遍，均值和分配是多少」，而且必须在独立进程里跑，免得测试宿主的 JIT 和 GC 掺进来。
计数器和跟踪回答「这个进程这一两秒在分配、在回收」。
三个工具看的是三件不同的事。
把它们的数字抄进同一个表格，还标成同一种单位，结论就是错的。

## 分配差

在要测的循环前面先跑一遍同样的工作。
第一遍会触发分层编译，分配字节数里混着 JIT。
然后读一次计数，跑循环，再读一次，两个数相减。
[`MemoryDemo`](../examples/MemoryDemo/Program.cs) 对一千次 `Substring(1, 4)` 和一千次 `Slice(1, 4)` 这样做，输出是：

```text
substring-1000=32000
slice-1000=0
```

差是 0，才能说「这一千次切片没有分配」。
差大于 0，只能说「分配了」，不能把某一次的 32 字节写成永恒的对象大小。
字符串一变长，对象就变大。
这个计数器是线程局部的。
被测代码如果把工作丢给线程池，你在主线程上读到的差可以是 0，分配发生在别的线程。
那不是零分配，那是你看错了线程。

预热也要和正式循环一样长到能让优化层替换掉第一层。
[放置](01-placement.md) 那一课里，没用的 `new object()` 在优化层之前一万次是 239976 字节，优化层之后从一万次到一百万次都只有固定的 23976 字节。
只跑一次的程序，量到的经常是第一层。

## BenchmarkDotNet 的一张表

仓库的基准在 [`benchmarks/ch04`](../../../benchmarks/ch04/ParseBench.cs)，不在解决方案里，CI 不编译、不运行它。
`BenchmarkDotNet` 0.15.8 在 .NET 11 上会在 `GetRuntimeVersion` 抛 `NotImplementedException`，因为这个预览版还不认识新的运行时。
项目现在引用 0.16.0-preview.2，这个版本能跑。
不带 `--run` 时程序只打印用法，退出码是 0。
带 `--run` 才启动基准。
自检会运行 `examples` 下的程序，所以基准不能放在那里。

下面这张表来自同一种对照的一次 ShortRun：`LaunchCount=1`、`WarmupCount=3`、`IterationCount=3`，Linux，SDK 11.0.100，工作站并发 GC。
`Split` 是 `string.Split` 再解析分钟。
`Span` 是 `LineParser.TryParse` 写进栈缓冲区。

```text
| Method | Mean     | Error    | StdDev  | Allocated | Gen0   | Ratio |
|------- |---------:|---------:|--------:|----------:|-------:|------:|
| Split  | 39.070 ns | 6.8457 ns | 0.3752 ns | 160 B   | 0.0010 | 1.00  |
| Span   |  8.482 ns | 0.9976 ns | 0.0547 ns |       -   |      - | 0.22  |
```

工具自己的图例是：Mean 是算术平均值，Error 是 99.9% 置信区间的一半，StdDev 是标准差，Allocated 是每次操作分配的托管内存，Ratio 相对基线。
读的时候按这个顺序看。

Allocated 是这张表里稳的一列。
`Split` 每次 160 字节，来自 `Split` 产生的字符串数组和子串。
`Span` 这一列是横线，表示诊断器没有记到分配。
这和测试里「预热后解析 200 次，分配差是 0」是同一件事。
Gen0 的 0.0010 是每一次操作摊到的 0 代回收次数，不是「发生了 0.001 次你能看见的 GC」。
分配为 0 的那一行，Gen0 也是横线。

Mean 这次是 39.070 ns 对 8.482 ns，Ratio 0.22。
Error 是 6.8457 ns，相对 39 ns 的均值很宽，因为 ShortRun 只有三次迭代。
绝对时间不是可以发表的结果。
默认的 `dotnet run -c Release --project benchmarks/ch04 -- --run` 用更多迭代，Error 会收窄，列还是这些列。
换机器，纳秒会变。
160 字节对 0 字节这个方向，才是要把解析留在 span 上的理由。

## 计数器和跟踪

`dotnet-counters` 9.0.621003 对着一个正在分配 64 字符字符串的进程采集了两秒。
其中一秒的两行是：

```text
dotnet.gc.collections ({collection} / 1 sec)[gc.heap.generation=gen0],Rate,25
dotnet.gc.heap.total_allocated (By / 1 sec),Rate,4174704472
```

第一行是每秒大约 25 次 0 代回收。
第二行是每秒大约 4.17 GB 的分配。
这是那个故意空转的进程，不是示例，也不是基准的每一次操作。
单位在列名里：`By / 1 sec` 是字节每秒，`{collection} / 1 sec` 是次数每秒。
把 4174704472 当成「一次解析分配了这么多」是读错了行。

`dotnet-trace` 同一个版本、默认的 `cpu-sampling` 配置，对那个进程采集了两秒。
工具打印的是：

```text
No profile or providers specified, defaulting to trace profile 'cpu-sampling'
Provider Name                           Keywords            Level               Enabled By
Microsoft-DotNETCore-SampleProfiler     0x0000F00000000000  Informational(4)    --profile
Microsoft-Windows-DotNETRuntime         0x00000014C14FCCBD  Informational(4)    --profile
Trace Duration : 00:00:00:02
```

写出的文件是 `spin.nettrace`，这一次 952486 字节。
采样跟踪告诉你时间花在哪个方法上。
它不代替上面的分配列。
CPU 样本里看不到的分配，仍然会出现在 `Allocated` 和计数器里。
反过来，分配很少但算法是二次的，计数器很安静，跟踪里的样本会堆在那个方法上。

## 常见错误

- 不预热就读分配差。第一遍的 JIT 让「零分配」的方法看起来分配了。
- 在主线程上读计数器，工作发生在线程池里。差是 0，分配在别的线程。
- 把 ShortRun 的 39 ns 写成性能合同。Error 有 6.8 ns。稳的是 160 B 对没有分配。
- 用 0.15.8 在 .NET 11 上 `--run`。它在识别运行时版本时抛异常。这一章的项目用 0.16.0-preview.2。
- 把计数器的「字节每秒」和基准的「每次操作分配的字节」放进同一个句子里比较大小。
- 让基准项目参加 CI。基准要独立进程、要几秒钟，而且纳秒会随主机漂。正确性由测试锁住。

## 可运行的例子

示例：

```bash
dotnet run --project chapters/04-memory-performance/examples/MemoryDemo
```

它打印 `substring-1000=32000` 和 `slice-1000=0`，并以 `MemoryDemo: ok` 结束。
基准：

```bash
dotnet run -c Release --project benchmarks/ch04 -- --run
```

上面的表是 ShortRun 的一次真实输出，用来学习各列的含义。
你自己跑默认作业时，Mean 和 Error 会不同，Allocated 的 160 B 和横线应该还在。
计数器和跟踪要先装 `dotnet-counters` 和 `dotnet-trace`，再对着一个还活着的进程采集。
上面的速率和 provider 列表就是这样采来的。

## 检查点

1. 为什么分配差要在预热之后读？
2. Error 列是什么，为什么 ShortRun 的 6.8457 ns 让 39 ns 不可当作合同？
3. `Allocated` 的 160 B 和横线各表示什么？
4. 计数器那一行的单位是什么？
5. 为什么基准不进 CI？

<details>
<summary>答案</summary>

1. 第一遍包含分层编译。优化层之前，连会被删掉的分配都会出现在差里。
2. Error 是 99.9% 置信区间的一半。区间比均值的零头还宽，说明这三次迭代没有把时间钉死。
3. 160 B 是 `Split` 每次操作的托管分配。横线表示 span 路径没有记到分配。
4. `By / 1 sec` 是字节每秒，是那个进程的速率，不是一次调用的成本。
5. 基准要独立进程和更多时间，纳秒随主机变化。CI 锁的是行为：解析结果、分配差为 0、错误输入被拒绝。

</details>
