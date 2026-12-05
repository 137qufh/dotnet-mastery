# 本章项目：审计描述生成器

锻坊要显示一条日志为什么被记下。
手写每条类型的 `ToString` 会漏属性，运行时反射又贵，还妨碍裁剪。
这一章的项目是 [`AuditGenerator`](../../../exercises/ch06-audit/AuditGenerator.cs)：读 `[AuditDescribe]`，为 partial 类写出 `ToString` 和 `AuditEquals`。
另外两个星号是表达式树属性复制，以及把第 5 章的 `.Result` 标成 `CH0601` 并修成 `await`。

## 生成器的合同

特性可以放在类和属性上。
类上的构造参数是审计名。
属性上的构造参数是显示标签。
没有标签时用属性名。
生成的 `ToString` 以审计名开头，每个被标记的属性接 ` 标签=值`。
值用不变文化的 `Convert.ToString`。
`AuditEquals` 对同一个类型的另一实例按这些属性做 `EqualityComparer<T>.Default`。
对方是 null 则 false。
没有标记属性时，非 null 即相等。
未标记的属性不参加这两份输出。
测试里的 `Ignored` 不得出现在生成源码中。

类型必须是非嵌套的 `partial class`。
不是 partial：诊断 `AUDIT001`，不生成源码。
嵌套类：忽略。
模型按源码文本相等。
无关文件多一个字段时，`AuditModels` 和 `SourceOutput` 都是 `Cached`。
改了带特性的类型，输出步骤不是 `Cached`。
生成器程序集是 `netstandard2.0`，不引用业务项目。
特性类型留在 `DotNetMastery.Chapter06`，生成器按这个元数据名查找。

## 属性复制

[`PropertyCopier.Copy`](../../../exercises/ch06/PropertyCopier.cs) 为每个 `T` 编译一次赋值委托。
[`CopyByReflection`](../../../exercises/ch06/PropertyCopier.cs) 用 `PropertyInfo` 做同一件事。
两者都跳过非公共 setter、静态属性、索引器和 init-only。
测试要求两种方式把 `Title` 和 `Count` 复制成一样，并且 `Label` 保持原值。
复制后修改源对象，目标不变。
null 抛 `ArgumentNullException`。
十万次调用的比较在示例里：`Invoke` 3616 微秒并每次装箱，编译后的调用是 125 或 219 微秒且委托路径分配为 0。
复制器选择编译后的委托，就是为了避开那 24 字节。

## 分析器

[`ResultAnalyzer`](../../../exercises/ch06-fix/ResultAnalyzer.cs) 报告任务上的 `.Result`。
[`ResultCodeFix`](../../../exercises/ch06-fix/ResultCodeFix.cs) 换成 `await`，并在方法还不是异步时加上 `async`。
这是第 5 章「不要阻塞」的编译期版本。
它不替代那一章的测试。
人仍可能忽略警告。
警告的文字要让人想起死锁和线程池饥饿，而不是只说「风格」。

拦截器不参与这个项目。
CS9137 和 CS9270 说明它还要命名空间开关，并且不能手写行号。
审计方法由生成器直接写出来，调用点就是普通方法调用。

## 三份程序集

`ch06` 是 `net11.0` 的运行时库：查找、特性、复制、`UnsafeAccessor`。
`ch06-audit` 是生成器，`netstandard2.0`。
`ch06-fix` 是分析器和修复，也是 `netstandard2.0`，并引用 Workspaces。
测试项目按 `CourseMode` 同时引用三份练习或三份解答。
生成器不引用 `ch06`，否则业务程序集再引用生成器时会成环。
特性按全名匹配，这个全名就是 `DotNetMastery.Chapter06.AuditDescribeAttribute`。
改名必须同时改生成器里的字符串和特性类。
测试编译会把 `ch06` 当作元数据引用，所以用户源码里的 `using DotNetMastery.Chapter06` 能解析。

修复项目抑制了 RS1038，因为修复 API 离不开 Workspaces，而这条规则禁止编译器扩展依赖它。
抑制写在这个项目上，不写在业务库上。
业务库没有分析器特性，也不该出现这条抑制。

生成的源码使用全局限定的 `EqualityComparer` 和 `Convert`。
用户文件里的 `using` 不会影响生成文件。
生成文件自己不写 `using System`。
这样即使用户有一个同名的 `Convert` 类型，审计方法仍然调用框架的那一个。
测试只检查关键片段，不把整份生成文本冻结成快照文件。
片段断言在改格式时更不容易误伤，该在的名字不在时仍然会失败。

## 常见错误

- 生成器里遍历所有属性。`Ignored` 会漏进审计文本，测试会失败。
- 非 partial 仍 `AddSource`。编译会因为重复定义失败，而不是一条清楚的 `AUDIT001`。
- 模型用引用相等。无关编辑不会是 `Cached`，增量测试失败。
- 复制 init-only 属性。反射 `SetValue` 抛异常，树则生成不能在普通方法里执行的赋值。
- 把 `.Result` 修成 `GetAwaiter().GetResult()`。阻塞还在。
- 把生成器项目的目标框架改成 `net11.0` 以便「和别的项目一致」。RS1041 会失败，编译器也加载不了它。

## 可运行的例子

```bash
dotnet test --project chapters/06-metaprogramming/tests/Ch06.Tests.csproj -p:CourseMode=Solution
dotnet run --project chapters/06-metaprogramming/examples/MetaDemo
```

测试里和这一课直接相关的事实：生成源码含 `ToString` 和 `AuditEquals`、不含 `Ignored`、非 partial 只有 `AUDIT001`、无关编辑是 `Cached`、两种复制结果一致、`CH0601` 能被修成 `await`。
示例打印调用成本和 `CS9137`，并以 `MetaDemo: ok` 结束。

生成器和复制器不要互相调用。
生成的 `ToString` 是给日志看的短文本。
复制器是给「再做一条相似记录」用的，它复制可写属性，不管那些属性有没有审计特性。
一条记录可以两者都用：复制出新对象，再 `ToString` 写进审计日志。
如果复制器只复制带特性的属性，没标记但必须保留的字段会丢。
合同分开，才不会为了显示文本而漏掉数据。

## 检查点

1. 生成的相等比较覆盖哪些属性？
2. 为什么特性类型不放在生成器程序集里？
3. `Copy` 和 `CopyByReflection` 为什么要同时存在？
4. 无关编辑的 `SourceOutput` 应该是什么原因？
5. 代码修复为什么必须加 `async`，而不是只删掉 `.Result`？

<details>
<summary>答案</summary>

1. 只覆盖带 `AuditDescribe` 的可读属性。其他属性不参加 `ToString`，也不参加 `AuditEquals`。
2. 业务程序集要使用特性，生成器又会被业务程序集当作分析器引用。特性若只在生成器里，用户代码无法写出那个特性，还会形成循环引用。
3. 它们是同一合同的两种实现。测试用结果相等防止树漏掉属性。热路径用编译后的那一个，因为它不在每次调用时装箱。
4. `Cached`。那个文件不带审计特性，模型的源码没有变。
5. 去掉 `.Result` 后表达式仍然是任务，不能当 `int` 用。`await` 需要方法是异步的。已经异步的方法只加 `await`，不能再加一个 `async`。

</details>
