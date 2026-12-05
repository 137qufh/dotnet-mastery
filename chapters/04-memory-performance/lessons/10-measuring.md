# 怎么读一次测量

`GC.GetAllocatedBytesForCurrentThread` 是当前线程上的分配计数。
两次读取的差，是这两次读取之间这个线程分配的字节。
它不是停顿时间，也不是堆的总大小。
别的线程的分配不会出现在这个差里。

## 先预热

第一次调用一个泛型方法、第一次跑一条新的 IL，运行时可能分配辅助对象。
测试因此先调用一次，再把计数器读进来，然后再调用要测的循环。
[`TextFormat`](../../../exercises/ch04/TextFormat.cs) 的测试预热一次 `TryWritePair`，然后比较 100 次写入和 100 次 `Pair`。
[`LineParser`](../../../exercises/ch04/LineParser.cs) 对同一行解析 200 次，差是 0。
[`ReportText.SumForTag`](../../../exercises/ch04/ReportText.cs) 对一份两行的文档求和 100 次，差是 0，总和是 300。
不预热时，这些差里会混进第一次调用的成本，零分配的路径也会看起来在分配。

这个计数器适合回答「有没有在循环里分配」。
它不适合回答「哪个算法的停顿更短」。
停顿要看分布：中位数、尾部、以及是不是某一次 GC 把平均值拉高了。

## BenchmarkDotNet

[`benchmarks/ch04`](../../../benchmarks/ch04/Program.cs) 用 BenchmarkDotNet 0.15.8 比较 `string.Split` 和 `LineParser`。
`[MemoryDiagnoser]` 会在表里给出分配的字节数。
`Baseline = true` 的那一列是 `Split`。
读表时先看 Allocated，再看 Mean。
Mean 旁边的误差如果和差值一样大，就还不能说谁更快。
分配从「每行一个数组加三块字符串」变成 0，这个差别不依赖误差条也能看见。

CI 不跑这个项目。
它不在解决方案里，`dotnet test` 不会启动它。
本地要跑：

```bash
dotnet run -c Release --project benchmarks/ch04 -- --run
```

不带 `--run` 时，程序只打印这句用法，退出码是 0。
基准要在 Release 下看。
Debug 没有优化，内联和寄存器分配都和用户会运行的代码不一样。
跑的时候不要同时开着别的重负载。
一次结果不是结论。
表里的多次迭代才是。

## 检查点

1. `GetAllocatedBytesForCurrentThread` 的差不包含什么？
2. 为什么零分配的测试要先调用一次？
3. 基准表上应先看哪一列来判断解析路径？
4. 为什么 CI 不跑 BenchmarkDotNet？

<details>
<summary>答案</summary>

1. 其他线程的分配，以及停顿时间。它只计当前线程新分配的字节。
2. 第一次调用可能分配运行时的辅助对象。那不是循环本身的成本。
3. Allocated。`Split` 每行都分配，span 解析应当是 0。
4. 基准要跑很多轮，结果随机器变。CI 守的是行为断言，包括分配差的方向和零。

</details>

练习：[TextFormat](../../../exercises/ch04/TextFormat.cs)、基准项目 [benchmarks/ch04](../../../benchmarks/ch04/ParseBench.cs)。
