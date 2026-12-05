# 检查点

这一章把「运行时才知道调用谁」拆成几条可以测试的路。
反射能做，但会分配，也会挡住裁剪。
特性只存数据。
生成器在编译期把数据变成方法。
表达式树适合按类型拼出来的本地代码。
拦截器在这个 SDK 上还不是手写的稳定 API。

## 查找和泛型

`DeclaredOnly` 去掉继承的方法。
`IsSpecialName` 去掉属性访问器。
同名同参数个数的重载是 `AmbiguousMatchException`。
`List<>` 是定义，`List<int>` 不是。
`Close` 拒绝错误的元数和已经封闭的类型。
示例打印 `closed=List`1` 和 `is-definition=True`。

1. 为什么 `Substring` 不能用来演示 `GetMethod(string)`？

## 调用成本

十万次调用的一次输出：

```text
calls=100000 invoke-us=3616 delegate-us=219 expression-us=125
invoke-1000-bytes=24000 delegate-1000-bytes=0
```

24 字节是装箱后的 `int`。
`UnsafeAccessor` 对私有 `Add` 打印 `unsafe-accessor=4 total=4`。

2. 为什么委托路径的分配是 0？

## 特性和裁剪

派生类 `inherit: true` 得到 `base`，`inherit: false` 得到 none。
重写的方法和属性在继承查找下看得到基成员的特性。
未标注的 `Type` 传给 `GetMethod`，在 `IsAotCompatible` 的库里是 IL2070。
`DynamicallyAccessedMembers(PublicMethods)` 去掉这条警告，并让链接器保留全部公共方法。

3. IL2070 缺的标注在哪一侧？

## 树、生成器和缓存

`value + 2 + 3` 被访问器换成减，对 10 得到 5。
属性复制跳过 init-only 和索引器，表达式版本和反射版本结果相同。
生成器只为 `partial class` 写出 `ToString` 和 `AuditEquals`。
非 partial 是 `AUDIT001`，没有源码。
无关编辑后 `AuditModels` 和 `SourceOutput` 都是 `Cached`。
改了审计类型，输出步骤不再是 `Cached`。

4. 为什么模型不能把 `Diagnostic` 实例放进相等比较？

## 拦截器和分析器

示例编译手写的 `InterceptsLocation` 得到 `CS9137`。
旧的行号构造函数在功能打开后是 CS9270，要改用 `InterceptableLocation`。
`CH0601` 只报告 `Task` 和 `ValueTask` 上的 `.Result`。
修复把它换成 `await`，并在需要时加上一个 `async`。

5. 为什么 `Box.Result` 不是 `CH0601`？

## 和锻坊怎么接

日志类型标 `[AuditDescribe]`，生成器写出给人看的文本和给测试用的相等比较。
导入管道仍然负责并发和背压，它不反射这些类型。
复制一条已有日志用 `PropertyCopier`，不要在导入工人里 `GetProperties`。
工人若在循环里 `Invoke`，就会回到示例里那 24000 字节的装箱。
`.Result` 留在导入代码里时，`CH0601` 应该在编译期响，而不是等到第 5 章那种死锁出现在 UI 线程上。

这些层各做一件事。
生成器不调用反射，复制器不读特性，分析器不生成审计文本。
混在一个 `Initialize` 里会让缓存和诊断都难测。

重跑示例时，微秒数可以变，诊断 id 不应该变。
`CS9137` 如果消失，说明 SDK 把拦截器改成了默认开启，课文要改。
`IL2070` 如果改编号，裁剪那一课的引用也要改。
这些 id 是这一次 SDK 11.0.100 的事实。
测试不把微秒写死，所以时间抖动不会让 CI 失败。
id 写在测试和示例的断言里，因为它们是合同。

示例进程和测试进程不是同一个。示例引用解答程序集，所以桩不会让 `MetaDemo` 失败。
测试在练习模式下应该失败。这是双模式的合同，不是生成器特有的。
微秒、诊断 id、缓存原因分属三次不同的观察。不要把它们写成一个表格上的同一列。
`Invoke` 的 24 字节和 `Cached` 没有换算关系。一个是运行时分配，一个是编译管道的步骤状态。

练习模式失败是预期。解答模式和示例必须通过。
生成器桩抛在 `Initialize` 里，驱动一跑就会红。
不要把桩改成返回空模型来让测试变绿。那会把「没写」伪装成「没有审计类型」。

缓存原因和微秒不要写进同一个断言。一个描述编译管道，一个描述这次进程的速度。

## 常见错误

- 用这一页的 3616 微秒当性能合同。它是一次运行。稳定的是 `Invoke` 分配、委托不分配。
- 生成器写成 `net11.0`。RS1041 会拒绝。
- 手写拦截器行号。CS9270 说那个构造函数不受支持。
- 在热路径上为了审计字符串做反射。生成器已经把文本写成了方法。

## 可运行的例子

```bash
dotnet run --project chapters/06-metaprogramming/examples/MetaDemo
dotnet test --project chapters/06-metaprogramming/tests/Ch06.Tests.csproj -p:CourseMode=Solution
```

示例以 `MetaDemo: ok` 结束。
测试覆盖复制、生成器缓存、`AUDIT001` 和 `CH0601`。

<details>
<summary>答案</summary>

1. `Substring` 有多个重载。`GetMethod(string)` 抛 `AmbiguousMatchException`。测试用只有一个的 `ToUpperInvariant`。
2. 委托的签名返回 `int`，没有装箱。`Invoke` 的返回类型是 `object`，每个 `int` 24 字节。
3. 在传入的 `Type` 那一侧。`GetMethod` 已经要求公共方法必须保留，来源的参数没有做出同样的保证。
4. 诊断带源位置，每次都是新对象。无关编辑也会被看成变化，`Cached` 就不会出现。
5. 那个 `Result` 的类型是 `int`，不是任务。分析器看名字，也看类型。

</details>
