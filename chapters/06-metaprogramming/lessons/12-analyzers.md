# 分析器和代码修复

分析器在编译时看语法和符号，报告诊断。
代码修复把诊断变成一次源码编辑。
第 5 章的一个常见错误是 `task.Result`：它阻塞调用线程，在单线程同步上下文上会死锁，在线程池上会饿死工人。
这一章用分析器把那个错误标出来，并用修复把它换成 `await`。

## 诊断 CH0601

[`ResultAnalyzer`](../../../exercises/ch06-fix/ResultAnalyzer.cs) 的 id 是 `CH0601`，级别是警告。
它注册在 `SimpleMemberAccessExpression` 上。
名字不是 `Result` 就返回。
表达式的类型不是 `System.Threading.Tasks.Task`、`Task<T>` 或 `ValueTask` 也返回。
普通属性恰好叫 `Result` 不会响。
测试里的 `Box.Result` 因此没有 `CH0601`。
`task.Result` 会响，消息里包含 `task.Result`。
消息模板是 “Blocking on '{0}.Result'…”，`{0}` 是接收者的源码文本。

`Initialize` 里要 `ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None)` 和 `EnableConcurrentExecution()`。
扩展规则 RS1025 和 RS1026 要求这两句。
生成的代码不分析，避免和生成器互相触发。
并发执行意味着分析器不能把可变状态放在实例字段里。
诊断描述符是静态的，这是安全的。

分析器和生成器一样不能放在引用了 `Workspaces` 的程序集里给命令行编译器加载。
RS1038 说的就是这件事。
代码修复却必须引用 Workspaces，因为 `CodeFixContext` 和 `Document` 在那里。
真正的 NuGet 包通常把分析器和修复分成两个程序集。
这一章把它们放在 `ch06-fix` 里，并抑制 RS1038。
抑制的原因写在项目文件里：测试在进程内创建分析器，不把它交给 `csc` 加载。
你若要把修复发布成分析器包，应拆项目，而不是把抑制原样抄进产品。

## 语法节点不够，还要符号

`Result` 这三个字母在语法上只是一个标识符。
`box.Result` 和 `task.Result` 的语法树形状相同，都是 `SimpleMemberAccessExpression`。
分析器先看 `Identifier.ValueText == "Result"`，这是便宜的过滤。
然后用 `SemanticModel.GetTypeInfo` 看接收者的类型。
类型的原始定义在 `System.Threading.Tasks`，名字是 `Task` 或 `ValueTask`，才报告。
`Task<int>` 的 `OriginalDefinition` 仍是 `Task<T>`，名字还是 `Task`。
所以泛型任务和非泛型任务走同一条判断。
`Box.Result` 的类型是 `int`，到这里就返回。
诊断的位置标在标识符 `Result` 上，不是整段 `task.Result`。
波浪线只画在这个词下面。
消息模板里的 `{0}` 是接收者的源码，所以读到的是 `task.Result`，不是类型的显示名。

构建这个项目时，分析器规则本身也响过。
`Initialize` 里如果没有 `ConfigureGeneratedCodeAnalysis` 和 `EnableConcurrentExecution`，扩展规则报 RS1025 和 RS1026。
诊断 id 没有写进 `AnalyzerReleases.Unshipped.md` 时，RS2008 拒绝编译。
类上缺 `DiagnosticAnalyzer` 特性时，RS1001 拒绝编译。
这些不是 `CH0601` 的文本，它们是「你在写一个分析器」这件事的编译期合同。
练习桩把 `Initialize` 留成抛出，项目文件关掉这些规则，否则桩无法编译。
解答把两句配置调用写上，规则重新打开。

## 修复

[`ResultCodeFix`](../../../exercises/ch06-fix/ResultCodeFix.cs) 只处理 `CH0601`。
它找到成员访问，换成 `await` 接收者。
包含该方法的声明如果还没有 `async`，就加上这个修饰符。
已经是 `async` 的方法不会变成 `async async`。
测试覆盖这两种源码。
修复返回新的 `Document`，不改磁盘。
测试用 `AdhocWorkspace` 把源码放进文档，再读回文本。

修复不试图处理属性 getter 或本地函数以外的所有位置。
找不到方法声明时，不登记修复。
诊断仍然在。
不是每一个警告都有自动修复。
没有修复的警告仍然有价值：它指出第 5 章那个死锁。

`BatchFixer` 作为 `FixAllProvider`，让一次修复能处理文件里的多处 `Result`。
测试只覆盖一处。
批量修复的合同是同一诊断 id。

## 修复必须能在工作区里圆回来

`CodeAction` 收到的是 `Document`，不是字符串。
替换节点之后，方法的跨度会变。
按原来的 `SpanStart` 再找方法可能找错。
修复按方法名在替换后的树里再找一次。
测试源码里只有一个方法，所以名字足够。
生产级修复应该按原始节点的身份跟踪，而不是按名字。
本章的测试源码保证只有一个 `M`。
如果修复把两个方法改乱，断言里的 `async Task<int> M()` 或 `await task` 会对不上。

诊断的位置标在 `Result` 这个标识符上，不是整段成员访问。
修复从标识符的父节点拿回成员访问，再替换整段。
只替换标识符会留下 `.` 和接收者，源码变成 `task.await` 这种非法文本。
测试断言源码里不再有 `.Result`，并且出现 `await task`。

`SupportedDiagnostics` 必须包含你报告的每一条规则。
报告一个没有登记的 id，宿主可以丢掉它。
本章只有 `CH0601`，构造函数里放进 `ImmutableArray`。
修复器的 `FixableDiagnosticIds` 是同一个 id。
两边不一致时，灯会亮，但灯泡里没有修复。
测试通过真的应用修复来确认两边接上了。

警告默认开启。调用方可以用 pragma 抑制 `CH0601`，那是他们接受阻塞的记录。
修复不删除抑制。它只改还没有被抑制的诊断所在的源码。

## 常见错误

- 只看名字 `Result`，不看类型。任何叫 `Result` 的属性都会被误报。
- 分析器实例字段里累加计数。并发执行时这是数据竞争。
- 修复时无条件再加一个 `async`。已经异步的方法会变成非法的 `async async`。
- 把分析器和 Workspaces 放在同一个给编译器加载的程序集里，又不看 RS1038。命令行编译可能加载失败。
- 用修复把 `.Result` 换成 `.GetAwaiter().GetResult()`。那仍然是同步阻塞。这一课的修复是 `await`。

## 可运行的例子

```bash
dotnet test --project chapters/06-metaprogramming/tests/Ch06.Tests.csproj -p:CourseMode=Solution --filter FullyQualifiedName~AnalyzerTests
```

四个测试分别是：任务上的 `Result` 被报告、普通属性安静、修复加上 `async` 和 `await`、已异步的方法不会加两次。
示例程序不触发这个分析器。
它演示的是反射和拦截器诊断。
分析器的「输出」就是诊断和改写后的源码。

诊断描述符的标题和消息格式是给人和修复器用的稳定文本。
改消息会让快照测试失败，也会让已经抑制 `CH0601` 的项目看起来像新规则。
id 一旦发布就不要改含义。
本章把规则记在 `AnalyzerReleases.Unshipped.md`，表示它还没有随包发布。
真正发布时要移到 `Shipped.md`，id 保持不变。

## 检查点

1. 为什么 `Box.Result` 没有 `CH0601`？
2. `ConfigureGeneratedCodeAnalysis(None)` 在避免什么？
3. RS1038 为什么会出现在带 Workspaces 引用的分析器项目上？
4. 修复对已经是 `async` 的方法做什么？
5. 为什么不能把 `.Result` 修成 `GetResult()`？

<details>
<summary>答案</summary>

1. 它的类型不是 `Task` 或 `ValueTask`。分析器先看名字，再看类型。
2. 避免分析生成器写出的代码，否则生成器和分析器会互相触发。
3. 命令行编译器不附带 Workspaces。分析器如果依赖它，在命令行下行为不确定。
4. 只把 `.Result` 换成 `await`，不再添加第二个 `async`。
5. `GetResult` 仍然阻塞当前线程。第 5 章的问题是阻塞，不是拼写。

</details>
