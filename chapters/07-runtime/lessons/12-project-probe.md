# 本章项目：探针的 AOT / 裁剪记录

第 0 章的探针回答「这台机器能不能编译、TFM 对不对」。
这一章给同一条发布链路加上记录：程序集叫什么、有没有强名称、有没有 ReadyToRun 头、清单里有哪些反射引用，以及一份能 AOT 发布且零警告的目录。
记录读文件。
它不把插件装进默认上下文，也不在报告进程里 `PublishAot`。

## 报告的五行

[`ProbeReport.Describe`](../../../exercises/ch07/ProbeReport.cs) 对一个 PE 路径返回：

```text
name=DotNetMastery.Chapter07
token=
readytorun=false
types=...
reflection=CreateInstance,GetMethod,GetType,LoadFromStream
```

`name` 来自 `AssemblyName.GetAssemblyName`，不加载。
`token` 为空表示未签名。
`readytorun` 是托管原生目录里的 `RTR` 签名。
`types` 是顶层类型个数。
`reflection` 是那组固定成员引用的序数排序。
没有则是 `reflection=`。

对 CoreLib，同一函数给出 `name=System.Private.CoreLib`、`token=7CEC85D7BEA7798E`、`readytorun=true`。
对裁剪库，名字是 `DotNetMastery.Chapter07.Trim`，`readytorun=false`，反射行里有 `GetMethods`。
对一个只有 `Run(int)` 的插件，反射行为空，`types=1`。

这些行是测试锁住的合同。
类型个数不锁死，因为编译器可以多生成顶层类型。
名字、令牌、R2R 布尔值和反射名字锁死。

## 能进 AOT 的那一份

[`ProbeCatalog`](../../../exercises/ch07-trim/ProbeCatalog.cs) 是给发布物用的目录。
`KnownCount` 对 `ProbeTarget` 返回 2。
库项目打开 `IsAotCompatible`，Release 构建 0 警告。
[`AotProbe`](../examples/AotProbe/Program.cs) 引用它。
普通运行打印 `dynamic=True`。
`PublishAot` 之后打印 `dynamic=False`，文件 1556720 字节，发布日志没有 IL 警告。

功能开关默认开着。
`EnabledNames` 在开关为 false 时不调用 `GetMethods`。
发布期要删掉那次调用，得在发布项目上把 `RuntimeHostConfigurationOption` 的 `Trim` 设为 true。
那是发布配置，不是报告函数的运行时行为。

## 不能进 AOT 的那一份

[`PluginHost`](../../../exercises/ch07/PluginHost.cs) 用可收集上下文跑插件。
`Run(4)` 得到 5，收集后弱引用死去。
这份代码留在 JIT 进程。
锻坊如果以后要把探针本身 AOT 掉，插件加载仍应留在旁边的进程或明确放弃。
不要为了「一个程序集」把 `LoadFromStream` 和 `KnownCount` 编在一起。
警告会从 IL2026 变成发布失败，或者更糟，变成客户机器上的缺类型。

[`IlReader`](../../../exercises/ch07/IlReader.cs) 同样要求磁盘上的 PE。
AOT 文件不是一组等待解释的方法体。
报告在发布前对 IL 程序集做，不对已经生成的本机文件做操作码谜题。

## 常见错误

- 让报告函数 `Assembly.LoadFrom`。默认上下文会留下插件，弱引用测试也会变脏。
- 把 `types=` 后面的个数写死成「我数过的类」。编译器生成的类型会被跳过，但顶层类型个数仍不是跨版本的常量。测试锁的是名字在不在。
- 用 AOT 探针的 `dynamic=True`（那是 `dotnet run`）去更新报告里的「已本机化」。本机化看的是发布产物的 `dynamic=False` 和文件大小。
- 把 IL2070 的未标注样本放进解决方案。整仓把警告当错误，构建会红。对照样本只在测试的临时目录里。
- 为了单文件的 74MB 数字在 CI 里再发布一次。那次测量已经记在 [单文件](10-single-file.md)。CI 发布的是小的 AOT 探针。

## 可运行的例子

```bash
dotnet run --project chapters/07-runtime/examples/RuntimeDemo
dotnet test --project chapters/07-runtime/tests/Ch07.Tests.csproj -p:CourseMode=Solution
```

`RuntimeDemo` 打印操作码、CoreLib 令牌、`corelib-r2r=True`、四个循环的 `100000`、`plugin=5 alive=False`、`known=2`，然后 `RuntimeDemo: ok`。
解决方案测试覆盖 IL 谜题、卸载、零警告构建、IL2070，以及 AOT 发布。

## 检查点

1. 报告的 `token=` 后面为空，表示什么？
2. 为什么 `reflection` 用成员引用而不是调用次数？
3. `AotProbe` 在 `dotnet run` 和 `PublishAot` 下 `dynamic` 各是什么？
4. 插件宿主为什么单独一个程序集？
5. 锻坊以后要 AOT 探针时，插件加载应留在哪一侧？

<details>
<summary>答案</summary>

1. 程序集没有强名称。不是读取失败。
2. 报告在发布前回答「清单里有没有这些 API」。次数要到运行才有。
3. `dotnet run` 是 True。AOT 发布是 False。
4. 它调用 `LoadFromStream`。那和 `IsAotCompatible` 的裁剪库不能放在一起。
5. 留在 JIT 进程，或者从产品里拿掉。不要和零警告的目录编进同一个 AOT 文件。

</details>
