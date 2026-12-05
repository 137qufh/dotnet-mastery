# 07 运行时：JIT、IL、程序集、AOT 与裁剪

状态：**已完成**。

C# 编译成 IL。JIT 按层把热方法变成机器码，循环中途可以替换。ReadyToRun 提前放一份本机码，但 JIT 还在。Native AOT 不要 JIT。裁剪决定哪些 IL 还留在发布物里。程序集的身份是名字和公钥令牌。可收集的 `AssemblyLoadContext` 决定插件能不能卸掉。

示例 [`RuntimeDemo`](examples/RuntimeDemo/Program.cs) 打印 `Add` 的操作码、CoreLib 的令牌和 ReadyToRun 头、四个循环的结果、一次插件卸载，以及裁剪库的 `known=2`。它以 `RuntimeDemo: ok` 结束。[`AotProbe`](examples/AotProbe/Program.cs) 在普通 `dotnet run` 下 `dynamic=True`。同一份程序 `PublishAot` 之后是 `dynamic=False`。

## 阅读顺序

1. [IL](lessons/01-il.md)
2. [JIT：分层、OSR 和 PGO](lessons/02-jit.md)
3. [内联和去虚拟化](lessons/03-inlining.md)
4. [ReadyToRun](lessons/04-readytorun.md)
5. [程序集和强名称](lessons/05-assemblies.md)
6. [用 System.Reflection.Metadata 读程序集](lessons/06-metadata.md)
7. [可收集的 AssemblyLoadContext](lessons/07-load-context.md)
8. [Native AOT](lessons/08-aot.md)
9. [裁剪、功能开关和 DynamicDependency](lessons/09-trimming.md)
10. [单文件发布](lessons/10-single-file.md)
11. [检查点](lessons/11-checkpoint.md)
12. [项目：探针的 AOT / 裁剪记录](lessons/12-project-probe.md)

## 动手

```bash
dotnet run --project chapters/07-runtime/examples/RuntimeDemo
dotnet run --project chapters/07-runtime/examples/AotProbe
dotnet test --project chapters/07-runtime/tests/Ch07.Tests.csproj
```

不传 `CourseMode` 时测试引用练习，桩会失败。对照解答：

```bash
dotnet test --project chapters/07-runtime/tests/Ch07.Tests.csproj -p:CourseMode=Solution
```

运行时练习在 [`exercises/ch07`](../../exercises/ch07)。可以 AOT 的目录在 [`exercises/ch07-trim`](../../exercises/ch07-trim)。解答在同名的 `solutions/` 目录。

## 交给锻坊的一层

[`ProbeReport`](../../exercises/ch07/ProbeReport.cs) 对一个程序集文件写出名字、公钥令牌、有没有 ReadyToRun 头，以及清单里的反射引用。[`ProbeCatalog`](../../exercises/ch07-trim/ProbeCatalog.cs) 是零裁剪警告的目录，`AotProbe` 能把它编成 `dynamic=False` 的本机文件。插件宿主留在 JIT 一侧。
