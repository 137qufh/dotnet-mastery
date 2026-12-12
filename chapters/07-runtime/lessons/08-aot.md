# Native AOT

Native AOT 在发布时把程序编成本机文件。
进程里没有 JIT。
`RuntimeFeature.IsDynamicCodeSupported` 在这份文件里是 false。
反射、`Assembly.LoadFrom` 和 `Reflection.Emit` 不会跟着「还能动态编译」这条假设走。
这一节用一次真实的 `dotnet publish -p:PublishAot=true` 说明体积、启动和两条警告。

## 这次发布

[`AotProbe`](../examples/AotProbe/Program.cs) 调用裁剪库的 `KnownCount`，然后打印动态代码开关。

```bash
dotnet publish chapters/07-runtime/examples/AotProbe/AotProbe.csproj \
  -c Release -r linux-x64 \
  -p:PublishAot=true -p:InvariantGlobalization=true
```

发布日志是 `Generating native code`，然后退出码 0。
没有 `warning IL` 行。
产物 `AotProbe` 是 1556720 字节。
跑起来：

```text
known=2
dynamic=False
AotProbe: ok
```

连续五次从进程启动到打出第一行，大约 1.8、1.9、1.7、1.7、1.6 毫秒。
这是这个 Linux 进程的测量，不是可写进测试的纳秒合同。
测试只断言 `dynamic=False`、`known=2` 和退出码 0。
同一份源码用 `dotnet run` 时 `dynamic=True`，因为那是 JIT。
示例自检走 `dotnet run`，所以它不断言 `dynamic=False`。
断言在发布测试里。

`InvariantGlobalization` 去掉文化数据，体积才是这一档。
不设它，发布仍然能成，但文件更大，而且可能多出全球化警告。
课程把这个开关写在测试的发布命令里，不写进日常 `dotnet run` 的项目文件。
否则本地运行也会变成不变文化。

## 发布日志里要看的那一行

成功的发布在编译 IL 之后打印 `Generating native code`，然后把文件写到 `-o` 目录。
没有 `warning IL`，也没有 `: error`。
`dotnet publish` 在零警告时不一定再打印 `0 Warning(s)` 那句总结。
`dotnet build` 会打。
所以裁剪库的测试找 `0 Warning(s)`，AOT 测试找的是日志里没有警告行，并且本机文件自己打印 `dynamic=False`。
两套断言对应两种命令的真实输出。

本机文件旁边可以有 `.dbg`。
调试信息不是你要拷贝给用户的那一个可执行文件。
体积合同看的是没有扩展名的 `AotProbe`，1556720 字节。
启动那五次是从进程创建到第一行 `known=2`，不是函数内部的 `Stopwatch`。
函数内部的计时不包含加载器。

## 不兼容的 API

一个调用 `AssemblyBuilder.DefineDynamicAssembly` 和 `Assembly.LoadFrom` 的小程序，发布时打出：

```text
warning IL3050: Using member 'System.Reflection.Emit.AssemblyBuilder.DefineDynamicAssembly(AssemblyName, AssemblyBuilderAccess)' which has 'RequiresDynamicCodeAttribute' can break functionality when AOT compiling. Defining a dynamic assembly requires dynamic code.
warning IL2026: Using member 'System.Reflection.Assembly.LoadFrom(String)' which has 'RequiresUnreferencedCodeAttribute' can break functionality when trimming application code. Types and members the loaded assembly depends on might be removed.
```

发布退出码仍是 0，因为那次构建没有把警告当错误。
跑生成的文件：

```text
Unhandled exception. System.PlatformNotSupportedException: Dynamic code generation is not supported on this platform.
```

进程以中止结束。
IL3050 不是风格问题。
它说的就是这次异常。
IL2026 说的是裁剪可能已经把 `LoadFrom` 要的类型删掉。
本章的探针没有这两次调用，所以发布日志里没有这两条警告。
插件宿主有 `LoadFromStream`，因此留在没有 `PublishAot` 的库里。

CI 会发布 `AotProbe`。
这个探针在本机大约两秒。
若某个系统没有本机 AOT 工具链，发布会失败，测试也会失败。
不要用跳过测试来掩盖缺少工具链。
单文件那种几十兆的打包不在这条测试里，见 [单文件](10-single-file.md)。

## 常见错误

- 用 `dotnet run` 的 `dynamic=True` 证明 AOT 也支持动态代码。那是另一个进程。
- 把 IL3050 留在警告里仍去发布。运行时是 `PlatformNotSupportedException`。
- 把 ReadyToRun 的 publish 参数当成 AOT。R2R 进程里 `IsDynamicCodeSupported` 仍是 true。
- 在库上标 `IsAotCompatible` 却调用 `LoadFromStream`。分析器会报，而且应该报。
- 用一次启动的 1.7 毫秒当性能合同。测试锁的是 `dynamic=False`。

## 可运行的例子

```bash
dotnet run --project chapters/07-runtime/examples/AotProbe
```

JIT 下打印 `dynamic=True` 和 `AotProbe: ok`。
AOT 发布由 [`AotTests`](../tests/AotTests.cs) 执行，并检查警告文本没有出现。

## 检查点

1. AOT 探针为什么打印 `dynamic=False`？
2. IL3050 对应哪一类 API？
3. IL2026 对应哪一类 API？
4. 为什么插件宿主不跟 `AotProbe` 一起发布？
5. 测试为什么不锁 1.7 毫秒？

<details>
<summary>答案</summary>

1. 这个进程没有 JIT，动态代码不受支持。
2. `RequiresDynamicCode`，例如 `Reflection.Emit`。
3. `RequiresUnreferencedCode`，例如 `Assembly.LoadFrom`。
4. 它要 `LoadFromStream`，那条 API 和 AOT 的静态闭包冲突。
5. 启动时间随机器变。合同是警告数为 0，以及输出里的 `dynamic=False`。

</details>
