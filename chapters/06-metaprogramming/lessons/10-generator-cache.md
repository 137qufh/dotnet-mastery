# 生成器缓存

增量管道的每一步都有输入和输出。
输入相等，这一步的输出就用上一次的。
相等不是引用相等。
你放进管道的模型必须自己定义值相等。
否则每次编译都是「新对象」，步骤永远重跑，增量就只剩下名字。

## 模型必须相等

`AuditModel` 不是 record。
`netstandard2.0` 上 record 还要额外的 `IsExternalInit`。
它是一个实现了 `IEquatable<AuditModel>` 的类。
相等比较提示名、生成的源码，以及「有没有诊断」。
诊断对象本身不参与字段比较，因为 `Diagnostic` 带着位置，每次创建都是新实例。
源码文本相同，模型就相等。
无关文件的编辑不会改变这段源码，步骤就可以是 `Cached`。

管道上有 `.WithTrackingName("AuditModels")`。
输出步骤的名字是 `SourceOutput`。
测试用 `GeneratorDriverOptions` 打开 `trackIncrementalGeneratorSteps`。
第一次 `RunGenerators` 之后，把另一个文件从 `public class Other { public int X; }` 改成多一个 `Y`。
第二次运行：

`AuditModels` 和 `SourceOutput` 的 `IncrementalStepRunReason` 都是 `Cached`。

这就是「无关编辑不重跑输出」的证据。
再把带特性的类型从 `Entry` 改成别的名字，输出步骤不再是 `Cached`。
测试只断言它不是 `Cached`。
具体是 `Modified` 还是 `New`，随编译器对语法树替换的判断变化，不写死。

## 两本字典，不是一个名字

打开跟踪之后，结果上有两本字典。
`TrackedSteps` 是管道中间步骤。
这次能看见的键包括 `AuditModels`，还有 `ForAttributeWithMetadataName` 自己的内部步骤，名字里带 `compilationAndGroupedNodes` 和 `result_ForAttributeWithMetadataName`。
`TrackedOutputSteps` 只有真正登记过输出的步骤。
我们的 `RegisterSourceOutput` 在这本字典里叫 `SourceOutput`，不叫 `AuditModels`。
测试曾经用 `AuditModels` 去索引 `TrackedOutputSteps`，键不存在。
无关编辑之后，两本字典里我们关心的那一项都是 `IncrementalStepRunReason.Cached`。
`Cached` 表示这一步的输出对象被原样留下，比较函数认为输入没变。
`New` 是第一次运行，之前没有缓存。
测试不断言第一次是 `New`。
新建一个 `GeneratorDriver` 再跑，缓存是空的，第二次仍会像第一次。
必须把 `RunGenerators` 的返回值赋回同一个 `driver`。

## 为什么这值得测

生成器作者最容易犯的错是在 `Select` 里 `new` 一个没有值相等的类。
管道每次都认为输入变了，于是重新格式化源码、重新写文件。
大解决方案里，这会让每次按键都跑完整个生成器。
`ForAttributeWithMetadataName` 已经帮你过滤了不相关的语法。
如果模型不相等，这个过滤的好处在最后一步仍会丢光。
所以测试要有两半：无关编辑是 `Cached`，改了特性类型就不是。
只有前一半的测试，可能是管道根本没产出，看起来也像缓存。
后一半证明产出确实会在输入变化时更新。

诊断和源码走同一个模型。
有诊断时不调用 `AddSource`。
空的提示名表示「这个声明我们不处理」，输出回调直接返回。
这些空模型在管道里被 `HintName.Length > 0` 滤掉，不会变成一个空文件。

跟踪只在测试驱动里打开。
产品编译默认不记录每一步的原因。
打开跟踪有成本，所以它是测试选项，不是生成器里的常驻开关。

## 相等要覆盖会变的输入

模型里放了源码字符串。
源码由类型名、审计名和属性列表决定。
属性多一个、标签改一个字，字符串就不同，`Equals` 失败，步骤重跑。
这是对的。
不该放进模型的是编译过程的身份：语法树对象、`SemanticModel`、诊断的位置。
那些每次运行都是新的，即使文本没变。
`Select` 必须在返回模型之前把这些对象读成字符串和布尔值。
把 `GeneratorAttributeSyntaxContext` 存进模型，等于关闭缓存。

`HintName.Length > 0` 的过滤发生在跟踪名之前还是之后，会影响你在 `TrackedSteps` 里看见什么。
本章把过滤写在 `WithTrackingName` 之前。
空模型不会进入名为 `AuditModels` 的那一步。
测试因此能对 `Single()` 的输出谈 `Cached`，而不是在一堆空输出里找那一个。

## 常见错误

- 用引用类型当模型，却不实现 `Equals` 和 `GetHashCode`。步骤永远不是 `Cached`。
- 把 `Diagnostic` 放进相等比较。位置每次都不同，无关编辑也会变成 `Modified`。
- 只断言缓存，不断言「改了类型会重跑」。一个没有产出的管道也会看起来像缓存。
- 在 `Initialize` 里直接 `AddSource`，不经过增量值提供器。那就没有步骤可以缓存。
- 把跟踪选项留在产品路径上。测试需要它，用户的编译不需要。

## 可运行的例子

```bash
dotnet test --project chapters/06-metaprogramming/tests/Ch06.Tests.csproj -p:CourseMode=Solution --filter FullyQualifiedName~unrelated
dotnet test --project chapters/06-metaprogramming/tests/Ch06.Tests.csproj -p:CourseMode=Solution --filter FullyQualifiedName~Editing_the_audit
```

前一个断言两个步骤都是 `Cached`。
后一个断言输出步骤不是 `Cached`。
这是生成器的运行结果，不是文档里的示意图。

`GetHashCode` 必须和 `Equals` 一致。
两个源码相同的模型如果哈希不同，管道可能把它们放进不同的桶，缓存仍然失效。
本章的哈希只混合提示名、源码，以及「有没有诊断」这个位。
不要把 `RuntimeHelpers.GetHashCode` 用在模型上。
那是标识哈希，和值相等相反。

## 检查点

1. 无关编辑之后，`AuditModels` 的原因是什么？
2. 为什么不把 `Diagnostic` 的实例放进 `Equals`？
3. 为什么还要一个「修改审计类型」的测试？
4. `WithTrackingName` 和 `SourceOutput` 分别是什么？
5. 跟踪选项为什么不在生成器里默认打开？

<details>
<summary>答案</summary>

1. `Cached`。源码没变，模型相等，输出步骤也是 `Cached`。
2. 诊断带着源位置，每次创建都是新对象。相等会失败，缓存就失效。
3. 否则一个从不产生输出的管道也会通过「总是 Cached」的断言。改类型必须让步骤离开 `Cached`。
4. `WithTrackingName` 给转换步骤起名 `AuditModels`。真正写出源码的那一步在结果里叫 `SourceOutput`。
5. 它为了测试记录原因。产品编译不需要这份记录，打开它要花时间和内存。

</details>
