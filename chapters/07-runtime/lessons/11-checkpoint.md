# 检查点

这一章把「C# 之后发生什么」拆开。
编译器给 IL。
JIT 按层把它变成机器码，循环中途可以替换。
ReadyToRun 提前放一份本机码，但 JIT 还在。
Native AOT 不要 JIT。
裁剪决定 IL 还在不在。
程序集的身份是名字和令牌。
可收集上下文决定插件能不能卸。

## IL 和 JIT

`Add` 是 `Ldarg_0 Ldarg_1 Add Ret`。
`CallSealed` 仍是 `Callvirt`。
`RepeatInlined` 的 IL 有 `Call`，Tier1-OSR 的循环里只剩 `inc`。
`RepeatNoInline` 的 Tier1 仍 `call NoInlineAdd`。
接口调用的 Tier1 先比方法表，对不上再 `call`。

1. 为什么同一份 IL 可以对应有 `call` 和没有 `call` 的两份机器码？

## 映像

CoreLib 的令牌是 `7CEC85D7BEA7798E`，并且 `RTR` 签名在托管原生目录里。
本章普通构建两样都没有。
AOT 探针 1556720 字节，打印 `dynamic=False`。
自包含单文件大约 77418846 字节，启动仍和 JIT 同一量级。

2. ReadyToRun 和 Native AOT 哪个进程里 `IsDynamicCodeSupported` 仍为 true？

## 裁剪和插件

未标注的 `GetMethod` 是 IL2070。
`LoadFrom` 是 IL2026。
`DefineDynamicAssembly` 是 IL3050，AOT 进程里变成 `PlatformNotSupportedException`。
标了 `PublicMethods` 的裁剪库构建是 0 个警告。
`Run(4)` 的可收集插件得到 `5`，收集之后弱引用是死的。

3. 功能开关的 `AppContext.SetSwitch` 会不会改已经发布的 dll？
4. 卸载之后为什么还要 `GC.Collect`？

## 该锁什么

操作码名字、公钥令牌、`RTR` 是否存在、`dynamic=False`、警告编号、弱引用是否死去：这些在两套操作系统上应该相同。
微秒、Tier1 的字节数、单文件的精确字节：这些写在课文里作为这一次 SDK 的测量，不写进 `Assert.Equal`。
`Max` 的完整分支列表连 Debug 和 Release 都不相同。
测试只要求 `Bgt_s`。

反汇编要在进程启动前设 `DOTNET_JitDisasm`。
示例进程不设它，否则清单会冲掉 `RuntimeDemo: ok` 那一行，自检会把退出码看成失败。

## 锻坊

探针报告读文件，不加载插件进默认上下文。
AOT 发布的是没有 `LoadFromStream` 的那份目录。
宿主留在 JIT 进程里。

5. 为什么这两份代码不能放进同一个 `IsAotCompatible` 程序集？

## 常见错误

- 用 Debug 的 `Max` 操作码去对 Release。中间多一个 `Br_s`。
- 用 `GetCustomAttribute` 读 `MethodImpl`。标志在 `MethodImplementationFlags`。
- 把单文件、R2R 和 AOT 说成同一种「本机发布」。启动、体积和 `dynamic` 三个数都不一样。
- `Unload` 之后不收集就断言卸载失败。

## 可运行的例子

```bash
dotnet run --project chapters/07-runtime/examples/RuntimeDemo
dotnet run --project chapters/07-runtime/examples/AotProbe
dotnet test --project chapters/07-runtime/tests/Ch07.Tests.csproj -p:CourseMode=Solution
```

两个示例都以 `: ok` 结束。
`AotProbe` 在 `dotnet run` 下 `dynamic=True`。
`dynamic=False` 只出现在 AOT 发布测试里。

<details>
<summary>答案</summary>

1. JIT 可以选择内联。IL 保留调用，Tier1 可以把它收成 `inc`。
2. ReadyToRun。AOT 进程打印 `dynamic=False`。
3. 不会。它只影响这次进程。要删 IL，发布时得 `Trim="true"`。
4. `Unload` 去掉运行时的根。对象要等收集才死，弱引用才变 false。
5. 插件加载是未标注的动态代码。AOT 库必须把反射要求写在签名上，并且不能再 JIT。

</details>
