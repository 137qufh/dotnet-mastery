# 用 System.Reflection.Metadata 读程序集

反射对象是已经加载之后的视图。
`System.Reflection.Metadata` 读的是文件里的表。
IL 谜题和探针报告都走这套表，这样测试不依赖 ildasm 是否安装。
SDK 里没有单独的 ildasm。
`ILOpCode`、`PEReader` 和 `MetadataReader` 在共享框架里。

## 表里有什么

[`DefinedTypeNames`](../../../exercises/ch07/AssemblyFacts.cs) 走 `TypeDefinitions`。
跳过名字以 `<` 开头的编译器类型，也跳过嵌套类型。
剩下的做成 `命名空间.名字`，按序数排序。
本章程序集的列表里有 `IlSamples`、`OpenOp`、`SealedOp`、`ICompute`、`PluginHost`、`ProbeReport`。
没有 `<Module>`。
裁剪库正好两个：`ProbeCatalog` 和 `ProbeTarget`。
CoreLib 的列表很长，但是排序的，并且包含 `System.Object`。

[`ReflectionMembers`](../../../exercises/ch07/AssemblyFacts.cs) 走 `MemberReferences`。
只留下一组固定名字：`GetMethod`、`GetMethods`、`GetType`、`LoadFrom`、`LoadFromStream`、`DefineDynamicAssembly`、`CreateInstance`。
结果按序数排序。
宿主程序集因为 [`PluginHost`](../../../exercises/ch07/PluginHost.cs) 而包含 `GetMethod`、`GetType`、`LoadFromStream` 和 `CreateInstance`。
一个只有 `Run(int)` 的插件一条都没有，报告行是 `reflection=`。
裁剪库调用的是 `GetMethods`，所以那一行里有这个名字。
这是静态引用，不是运行时真的调用过。
裁剪器也是在看这种引用。

## 操作数长度是解码的一半

`IlReader` 先读一个字节。
值是 `0xFE` 就再读一个字节，拼成两字节操作码。
然后按操作码跳过操作数，否则下一个操作数会被当成指令。
一字节操作数包括 `Ldarg_s`、`Ldc_i4_s` 和 `Bgt_s` 这种短分支。
两字节操作数是完整的 `Ldarg` / `Ldloc`。
四字节操作数是 `Call`、`Callvirt`、`Box`、`Ldstr`、`Ldc_i4` 和普通分支。
八字节是 `Ldc_i8` 和 `Ldc_r8`。
`Switch` 先读分支个数，再跳过每个四字节目标。
本章的谜题没有 `Switch`。
跳过的字节不出现在返回的名字里。
所以 `Box` 的类型 token 看不见，列表只剩 `Ldarg_0 Box Ret`。
`Call` 的方法 token 同样看不见。
要知道调用了谁，得另读成员表，而不是从操作码名字里找。

方法定义和成员引用是两张表。
`DefinedTypeNames` 走定义。
`ReflectionMembers` 走引用。
插件的 `Run` 在它自己的定义表里，不在引用表的那组反射名字里。
宿主对 `GetMethod` 的使用在宿主的引用表里，不在插件里。
把两张表合成一个「这个程序集的方法」，会把框架 API 和你写的类型数成一类。

## 谜题锁的是操作码，不是机器码

[`IlTests`](../tests/IlTests.cs) 和表驱动测试预测的是 IL：

- 加法是 `Add`，检查溢出是 `Add_ovf`。
- 装箱是 `Box`。
- 静态调用是 `Call`，实例调用是 `Callvirt`，包括 sealed。
- `int` 数组元素是 `Ldelem_i4`。
- 接口方法没有方法体。

这些序列在 Debug 和 Release 下对过，除了 `Max` 的分支写法。
`Max` 只要求有 `Bgt_s`。
JIT 清单不进测试。
同一份 IL 可以编出有 `call` 和没有 `call` 的两份机器码，那是上一课的事。

读元数据要打开文件。
`Assembly.Location` 为空时，`IlReader` 直接拒绝。
单文件或动态程序集没有这条路径。
损坏的文件抛 `BadImageFormatException`。
空路径抛 `ArgumentException`，null 抛 `ArgumentNullException`。

## 常见错误

- 用 `GetTypes()` 代替类型表。前者要先加载，还会执行模块初始化。
- 把成员引用的名字当成「这个方法在这次运行里被调用了」。它只是清单里有这条引用。
- 不排序就比较类型名。表的顺序不是合同。
- 把嵌套类型的 `+` 和命名空间的 `.` 混在一次分割里。本章的列表只收顶层类型。
- 用 ildasm 的文本格式写断言。课程锁的是 `ILOpCode` 的名字，工具输出会改空格。

## 可运行的例子

`RuntimeDemo` 通过 `IlReader` 打印 `Add` 和 `CallSealed` 的操作码。
[`ReportTests`](../tests/ReportTests.cs) 锁报告的五行。
[`MetadataTests`](../tests/MetadataTests.cs) 锁类型名和反射成员。

## 检查点

1. 为什么跳过 `<` 开头的类型名？
2. `reflection=` 表示什么？
3. 成员引用和一次真实调用差在哪？
4. 为什么 IL 谜题不锁 JIT 清单？
5. `Location` 为空时为什么不能读 IL？

<details>
<summary>答案</summary>

1. 那是编译器生成的类型，例如模块或显示类，不是你写的合同。
2. 清单里没有那组反射成员引用。
3. 引用是编译期写下的名字。调用要到运行才发生，也可以被裁掉。
4. 机器码随分层和内联变。操作码是编译器的合同。
5. 读取从磁盘上的 PE 开始。没有路径就没有表。

</details>
