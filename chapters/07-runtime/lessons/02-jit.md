# JIT：分层、OSR 和 PGO

IL 要等方法被调用才变成机器码。
运行时不是一次编到最好。
第一次用一份便宜的代码把方法跑起来，热起来再换一份。
循环中间也可以换，这叫 OSR（on-stack replacement）。
分层编译会插入计数器，动态 PGO 用这些计数决定内联和去虚拟化。
这一节的证据是 `DOTNET_JitDisasm` 打出来的清单，不是秒表。

## 怎么看

对一个只调用 [`IlSamples`](../../../exercises/ch07/Samples.cs) 四个循环的小程序：

```bash
DOTNET_JitDisasm='*' DOTNET_JitDisasmDiffable=1 dotnet run -c Release
```

`DOTNET_JitDisasmDiffable=1` 把地址换成占位，清单才能比较。
这次没有设置 `DOTNET_ReadyToRun=0`。
框架程序集已经是 ReadyToRun，JIT 不去重编它们。
清单里出现的是我们自己的方法。
把 `DOTNET_ReadyToRun=0` 打开，同一条 `*` 会把 `System.Object` 构造函数也打出来，输出立刻变长。
那是观察开关，不是日常运行的方式。

环境变量要在进程启动前设置。
进程内部再改，这一轮 JIT 已经读过配置。

## 分层和 OSR

`RepeatInlined` 先出现一份插桩的 Tier0：

```text
; Assembly listing for method DotNetMastery.Chapter07.IlSamples:RepeatInlined(int):int (Instrumented Tier0)
; compiling with minopt
```

循环跑到门槛之后，同一方法再出现一份：

```text
; Assembly listing for method DotNetMastery.Chapter07.IlSamples:RepeatInlined(int):int (Tier1-OSR)
; Tier1-OSR code
; OSR variant for entry point 0x21
; optimized code
; optimized using Synthesized PGO
; with Synthesized PGO: fgCalledCount is 1
```

Tier0 清单里能看见三样帮助调用。
`CORINFO_HELP_COUNTPROFILE32` 给调用计数。
`CORINFO_HELP_CLASSPROFILE32` 出现在 `RepeatInterface` 和 `RepeatSealed` 的插桩版本里，记下接收者的方法表。
`CORINFO_HELP_PATCHPOINT` 是 OSR 的补丁点。
计数越过门槛之后，运行时从这里跳进 Tier1 版本。
没有补丁点的方法只能等下一次调用再换代码。

Tier0 是 `minopt`，尽快出代码。
Tier1-OSR 是循环还在栈上时换上的优化版本。
入口点 `0x21` 是插桩版本里补丁点的位置，不是源码行号。
`RepeatNoInline`、`RepeatSealed`、`RepeatInterface` 都有同样的两份标题。
没有循环的 `InlinedAdd` 只有 Tier0。
它太小，调用方把它折进去了，自己不再升到 Tier1。

OSR 的意义是：一个跑了很久的循环不必等下次调用才变快。
你在方法入口外面量第一次和第十次，可能量不到这次替换。
替换发生在循环体内。

## 动态 PGO 这次写出了什么

Tier0 插桩会调用 `CORINFO_HELP_COUNTPROFILE32`。
接口调用还会调用 `CORINFO_HELP_CLASSPROFILE32`，记下实际类型。
Tier1 的标题写的是 `optimized using Synthesized PGO`，并且 `0 inlinees with PGO data`。
合成 PGO 是没有真实计数时的静态估计。
这次循环在一次调用里就通过 OSR 升了级，标题没有改成「使用了配置文件数据」。
接口的 Tier1 仍然有类型守卫，见 [内联](03-inlining.md)。
那份守卫来自插桩看到的方法表，即使标题仍写 Synthesized。
不要把标题里的 Synthesized 读成「没有收集类型」。
类配置帮助器在 Tier0 的清单里。

`.NET` 当前默认打开分层编译和动态 PGO。
这次进程没有设置 `DOTNET_TieredCompilation` 或 `DOTNET_TieredPGO`，清单里依然有 Instrumented Tier0 和 Tier1-OSR。
关掉它们的办法是启动前设 `DOTNET_TieredCompilation=0` 或 `DOTNET_TieredPGO=0`。
本章的测试不依赖这些变量。
测试锁 IL。
机器码随运行时变，不锁进断言。

## 常见错误

- 用第一次调用的时间代表稳态。那一次多半是 Tier0。
- 在代码里设置 `DOTNET_JitDisasm`。来不及。变量在启动时读。
- 把 `DOTNET_ReadyToRun=0` 留在环境里做性能比较。你在测量「重编框架」，不是在测量自己的方法。
- 把 OSR 入口点当成源码行号。它是插桩版本里的补丁偏移。
- 看到 Synthesized 就说动态 PGO 没工作。Tier0 里的计数和类配置调用已经发生了。

## 可运行的例子

[`RuntimeDemo`](../examples/RuntimeDemo/Program.cs) 把四个循环各跑 100000 次，结果都是 `100000`。
它不打开反汇编。
反汇编会把清单写进标准输出，和示例要断言的行混在一起。
要看机器码，用上面的环境变量跑一个只调用这些方法的程序。
示例自己的合同是结果相等，以及 `RuntimeDemo: ok`。

## 检查点

1. Instrumented Tier0 和 Tier1-OSR 各是什么？
2. 为什么 `InlinedAdd` 没有自己的 Tier1？
3. `DOTNET_JitDisasmDiffable` 改变了什么？
4. 为什么默认运行的反汇编里没有 `System.Object` 的构造函数？
5. OSR 发生在调用之间，还是循环还在跑的时候？

<details>
<summary>答案</summary>

1. Tier0 是插桩的快速编译。Tier1-OSR 是循环中途换上的优化版本。
2. 调用方把它内联了。单独的小方法没有再升层。
3. 地址变成占位，清单可以比较。语义不变。
4. 那些方法已经在 ReadyToRun 映像里，JIT 不必重编。
5. 循环还在栈上的时候。入口点是补丁偏移。

</details>
