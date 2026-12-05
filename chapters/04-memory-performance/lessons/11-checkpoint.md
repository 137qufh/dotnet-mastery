# 检查点

这一章的合同分散在代、释放、span 和测量里。
下面每一条都对应一次在 SDK 11.0.100 上跑过的输出，或一个测试已经锁住的行为。
先自己答，再打开折叠。
答不上来的那一条，回到对应的课，不要在这里把答案抄成笔记就算学过。

## 放置

没用的 `new object()` 在优化层就绪之后，一万次和一百万次都只分配固定的 23976 字节。
读过字段的对象，一百万次是 24000000 字节，一次 24 字节。
装箱一万次是 240000 字节。
逃逸分析可以删掉没有人读的分配。
它没有在这次测量里把用过的对象挪到栈上。
要保证不进堆，用 `stackalloc` 和 `Span<T>`。

1. 优化层删掉的分配，为什么不能叫对象栈分配？
2. 为什么方法的第一次调用经常比后来更「费分配」？

## 代和模式

安静进程里，`byte[84975]` 和 `string('x', 42485)` 在 0 代。
`byte[84976]` 和 `string('x', 42486)` 在 2 代。
`LOHThreshold=85000` 量的是对象字节，对象头算在里面。
忙碌的测试进程里，小的一侧可能已经是 1 代。
合同是 `< 2` 对 `== 2`。
`GC.Collect(0)` 在新进程里把计数从 `0,0,0` 变成 `1,0,0`。
`GenerationInfo` 有 5 个槽，后两个是大对象堆和固定对象堆。
`GetGeneration` 对两者都返回 2。
这次进程是 `ServerGC=False`、`ConcurrentGC=True`、`GCDynamicAdaptationMode=1`。
测试不断言服务器 GC 的开关。
段大小的增量也不是合同，Windows 上那段内存可以早已存在。

3. 为什么空字符串不能当 0 代的例子？
4. 卡表让 0 代回收不必做什么？
5. `GCDynamicAdaptationMode=1` 以外的值，这一章为什么不解释？

## 释放

`using` 声明的一次真实顺序是 `inside`、`disposed`、`after block`。
`SafeHandle` 第一次 `Dispose` 打印 `released`，第二次不打印，之后 `IsClosed` 是 `true`。
故意复活并重新注册的终结器跑了两次，输出两行 `finalizer resurrect`。
这个程序不进 CI。
`Dispose` 必须幂等。
未密封类型在 `Dispose` 里 `SuppressFinalize`。
终结器里不碰其他托管对象，也不要把 `this` 存进静态字段。

6. 第二次 `Dispose` 如果再次归还池里的数组，会发生什么？
7. 为什么复活不能写成测试？

## Span 和栈

一千次四字符 `Substring` 是 32000 字节，一千次 `Slice` 是 0。
`"abc"u8` 打印 `97,98,99`。
返回 `stackalloc` span 是 CS8352。
返回普通局部的 `ref` 是 CS8168。
经 `Identity` 再返回，是 CS8352 加 CS8347。
`CollectionsMarshal.AsSpan` 之后让列表增长，列表下标 0 仍是 9，旧 span 下标 0 是 77，span 长度仍是 3。
`stackalloc` 放在循环外。
超过 128 个 `int` 的 `SumFirst` 直接拒绝。

8. `scoped` 是放宽逃逸范围，还是收紧？
9. 列表的 span 为什么会过期？

## 池、字符串、布局

`Rent(17)` 这次返回 32，`Rent(4097)` 返回 8192。
合同只保证至少那么长。
`Shared.Return` 两次不抛。
包装类型必须自己拒绝第二次归还，并且 `clearArray: true`。
`string.Intern` 之前，内容相同的新字符串和字面量不是同一引用；之后是。
不要对用户输入驻留。
默认插值会分配，`TryFormat` 的差是 0。
不要把某一次的 32 字节写进断言。
`byte, long, byte` 是 24，`long, byte, byte` 是 16，`Pack = 1` 是 10。
`Marshal.SizeOf` 和 `Unsafe.SizeOf` 一致。
`in` 参数读字段的 IL 是 `02 7B 02 00 00 04 2A`，中间的 `7B` 是 `ldfld`。
伪共享那一课量的是 128 字节的体积，不是两个核的时间差。

10. 为什么有效长度不能用 `array.Length`？
11. `Pack = 1` 什么时候才值得？

## 测量和报表

ShortRun 里 `Split` 的 Mean 是 39.070 ns，Error 是 6.8457 ns，Allocated 是 160 B。
`Span` 的 Allocated 是横线，Ratio 是 0.22。
Error 太宽，纳秒不是合同。
160 B 对 0 才是。
计数器对一个空转进程报过每秒约 25 次 0 代回收、每秒约 4.17 GB 分配。
那是速率，不是一次解析的成本。
`LineParser` 预热后 200 次分配差为 0。
`ReportText` 对两行文档求和 100 次，总和 300，分配差为 0。
两行 `int.MaxValue` 的和是 `2L * int.MaxValue`，用 `long` 累加，不会在 `int` 里溢出。
`BenchmarkDotNet` 0.15.8 在 .NET 11 上不能跑，项目用 0.16.0-preview.2，而且不进解决方案。

12. 为什么 CI 只锁分配差和解析结果，不锁 39 ns？

## 常见错误

- 用这一页的数字代替上一课的机制。32000、24、84976 都是某一次运行的结果，背后的规则才是要记住的。
- 把短跑基准的纳秒抄进代码注释，当成以后不能变的性能。
- 在忙碌进程里断言代恰好是 0。
- 让 span、栈缓冲区或 `in` 的临时量活过它们的范围。编译器报 CS8352 或 CS8347 的时候，不要用 `unsafe` 绕过去。

## 可运行的例子

```bash
dotnet run --project chapters/04-memory-performance/examples/MemoryDemo
dotnet test --project chapters/04-memory-performance/tests/Ch04.Tests.csproj
```

示例以 `MemoryDemo: ok` 结束，并打印 `substring-1000`、`slice-1000`、`rent-17`、`utf8`、`stale-span` 和 GC 配置。
失败时退出码是 1，标准错误里是失败项的名字。
测试覆盖的是合同。
示例覆盖的是新进程里才能看见的代和分配差。

<details>
<summary>答案</summary>

1. 栈分配意味着对象还在，只是活在帧里。次数增加而字节不变，说明对象被删了。用过的对象仍然按 24 字节增长。
2. 分层编译的第一层还没做那些优化。先调用一次，再测量。
3. 它是驻留对象，`GetGeneration` 不是普通的 0 代结果。
4. 不必扫描整个 2 代。写屏障把老对象到年轻对象的引用记在卡上。
5. 这次只观察到 1。没有测量过的值不写进解释。
6. 同一块数组会进池两次，之后两个租用者共享它。`Shared` 不为此抛异常。
7. 终结器的时机不是合同。那两行输出只说明复活会让它再跑，不适合放进 CI。
8. 收紧。返回 `scoped` 参数仍然是 CS8352。
9. `Add` 更换内部数组。span 还指着旧数组。
10. `Rent` 可以返回更长的数组。多出来的槽不是这次的数据。
11. 线协议或文件格式规定没有填充时。平时的对齐通常更快。
12. 三次迭代的 Error 有 6.8 ns，而且换机器就变。分配列和解析结果在两套操作系统上都稳。

</details>

练习从 [Heaps](../../../exercises/ch04/Heaps.cs) 到 [ReportText](../../../exercises/ch04/ReportText.cs)。
下一课把它们收成一份报表。
