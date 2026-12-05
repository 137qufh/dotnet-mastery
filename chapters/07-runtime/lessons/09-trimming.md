# 裁剪、功能开关和 DynamicDependency

裁剪器从入口能走到的 IL 留下，其余删掉。
反射用字符串找成员时，入口看不见那些成员。
`DynamicallyAccessedMembers` 把要求写在参数上。
`DynamicDependency` 把一个已知类型的成员标成必须留下。
功能开关让一条分支在发布时变成常量，整段反射可以删掉。
第 6 章已经见过 IL2070。
这一课把那条警告放进一个必须零警告的库，并看开关关掉之后文件里还剩什么。

## 零警告的库

[`ProbeCatalog`](../../../exercises/ch07-trim/ProbeCatalog.cs) 标了 `IsAotCompatible`。
`PublicMethodNames` 的 `Type` 参数带 `PublicMethods`。
它调用 `GetMethods`，再丢掉 `IsSpecialName`，按序数排序。
`ProbeTarget` 只有 `Add` 和 `Negate`，所以结果是这两个名字。
`KnownCount` 上有：

```csharp
[DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(ProbeTarget))]
```

然后对 `typeof(ProbeTarget)` 调用 `PublicMethodNames`。
`typeof` 是编译期常量，分析器看得到公共方法。
`DynamicDependency` 再写一遍「这些方法要留下」，给那些只按名字反射、分析器跟不到的路径。
本章这条路径分析器跟得到，所以依赖特性是加在合同上的，不是用来压警告的。

```bash
dotnet build solutions/ch07-trim/Ch07.Trim.csproj -c Release
```

输出是 0 个警告。
测试断言退出码 0、文本里有 `0 Warning(s)`、并且没有 `warning IL`。
同一套分析对未标注的 `GetMethod`：

```text
warning IL2070: 'this' argument does not satisfy
'DynamicallyAccessedMemberTypes.PublicMethods' in call to
'System.Type.GetMethod(String)'. The parameter 'type' of method
'Catalog.Find(Type, String)' does not have matching annotations.
The source value must declare at least the same requirements as
those declared on the target location it is assigned to.
```

这是 IL2070，不是 IL2026。
IL2026 是 `RequiresUnreferencedCode`，上一课的 `LoadFrom` 才是它。
测试在临时目录里构建这份未标注代码，断言 IL2070 出现。
那份项目不进解决方案，否则警告会让整仓构建失败。

## 功能开关

`FeatureSwitchDefinition` 只能标在属性上，不能标在方法上。
这次 SDK 对方法直接给出 CS0592。
[`IsReflectionEnabled`](../../../exercises/ch07-trim/ProbeCatalog.cs) 因此是属性：

```csharp
[FeatureSwitchDefinition("DotNetMastery.Chapter07.ProbeReflection")]
public static bool IsReflectionEnabled =>
    !AppContext.TryGetSwitch("DotNetMastery.Chapter07.ProbeReflection", out bool enabled) || enabled;
```

没人设置时它是 true。
`EnabledNames` 在 false 时返回空数组，不去调用 `GetMethods`。
运行时 `AppContext.SetSwitch(..., false)` 得到空数组。
测试把开关设回去，避免进程里别的断言看见 false。

发布时删掉分支要另一条配置。
一个同样形状的程序，项目里写：

```xml
<RuntimeHostConfigurationOption Include="DotNetMastery.EnableProbeReflection" Value="false" Trim="true" />
```

`PublishTrimmed` 之后程序打印 `reflect=off`。
关掉开关的 `f.dll` 是 4096 字节，文件里找不到 `GetMethod`。
不关开关时程序打印 `reflect=IsNullOrEmpty`，dll 是 4608 字节，里面有 `GetMethod`。
MSBuild 属性名不能带 `.`，所以开关不能用 `-p:DotNetMastery.EnableProbeReflection=false` 这种形式传入。
它是 `RuntimeHostConfigurationOption`。
旧文档里的 `rd.xml` 是 .NET Framework 链接器的根描述。
这个 SDK 用的是特性和这项配置，不是那份 XML。

`UnconditionalSuppressMessage` 能把 IL2070 消掉。
本章不用。
能标注的调用就标注。
不能标注的加载留在插件宿主，不进这份库。

## 常见错误

- 在方法上写 `FeatureSwitchDefinition`。编译器只接受属性和索引器。
- 用 `#pragma` 消掉 IL2070，然后说库是 AOT 兼容的。成员仍会被删。
- 把 IL2070 和 IL2026 当成同一个编号。一个是数据流不匹配，一个是整个方法声明自己未标注。
- 只在运行时把开关设成 false，就以为发布物里没有 `GetMethods`。运行时开关不改已经发布的 IL。`Trim="true"` 才会。
- 给每个参数标 `All`。那等于不裁这个类型。

## 可运行的例子

`AotProbe` 和 `RuntimeDemo` 都打印 `known=2`。
零警告的构建和 IL2070 的对照在 [`TrimTests`](../tests/TrimTests.cs)。
功能开关删 IL 的那次发布是上面的独立程序，不进每次 `dotnet test`，因为完整裁剪发布比分析构建慢。
分析构建本身在 CI 里。

## 检查点

1. `PublicMethodNames` 的参数上必须有什么？
2. IL2070 的后半句在要求谁？
3. 为什么功能开关是属性？
4. `Trim="true"` 和 `AppContext.SetSwitch` 各做什么？
5. `DynamicDependency` 在 `KnownCount` 上多保证了什么？

<details>
<summary>答案</summary>

1. `DynamicallyAccessedMembers(PublicMethods)`。`GetMethods` 需要它。
2. 传入的 `Type` 要声明至少和 `GetMethod` 一样的保留要求。
3. 特性的目标就是属性。标在方法上是 CS0592。
4. 前者让裁剪器在发布时删掉死分支。后者只改变这一次进程的返回值。
5. `ProbeTarget` 的公共方法被点名为依赖，即使分析器某次跟不到 `typeof`，链接器仍留下它们。

</details>
