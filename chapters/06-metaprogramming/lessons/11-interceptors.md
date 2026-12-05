# 拦截器

在 .NET 11 / C# 15 上，拦截器不是稳定的手写语言功能。
SDK 11.0.100、语言版本 15、Roslyn 包 5.12.0 上实际编出来的结果是：默认关闭，而且手写的文件行号构造函数不受支持。
给生成器用的 `InterceptableLocation` 类型存在，但调用点替换仍然要按命名空间打开。
这一章不把拦截器当成练习。

拦截器的想法是在编译期用一个方法替换另一个调用点。
位置由编译器编码进 `InterceptsLocation` 特性。
那份编码不是你可以维护的源码。

## 默认编译会得到 CS9137

示例把一段带 `[InterceptsLocation("File0.cs", 1, 1)]` 的代码交给 `CSharpCompilation`。
项目没有打开拦截器命名空间。
诊断 id 是：

```text
interceptor-ids=CS9137
```

完整文字是：拦截器功能在这个命名空间里没有启用，需要把

```xml
<InterceptorsNamespaces>$(InterceptorsNamespaces);Interceptors</InterceptorsNamespaces>
```

加进项目。
注意属性名是 `InterceptorsNamespaces`，不是早期文档里的 `InterceptorsPreviewNamespaces`。
不写这个属性，特性即使被你自己定义出来，调用也不会被替换。

把命名空间打开之后，`(string, int, int)` 这个构造函数另外给出 CS9270：

```text
warning CS9270: 'InterceptsLocationAttribute(string, int, int)' is not supported.
Move to 'InterceptableLocation'-based generation of these attributes instead.
```

行号和列号会指向错误的记号，例如 CS9141 说那个位置是标识符 `C` 而不是可拦截的方法名。
即使你对准了方法名，CS9270 仍说这个构造函数不受支持。
支持的路径是生成器调用 `GetInterceptableLocation`，再把 `Version` 和 `Data` 写进特性。
Roslyn 5.12.0 里这个类型是 `Microsoft.CodeAnalysis.CSharp.InterceptableLocation`。
`CSharpSyntax` 扩展方法 `GetInterceptsLocationAttributeSyntax` 能给出要发出的特性文本。
也就是说，拦截器是给生成器写的，不是给手写源码写的。

## 这一章不把它当成练习

手写拦截器依赖编码后的位置数据。
那个编码不是公开的稳定文本。
CS9270 指向 Roslyn 的问题 72133，说明 API 仍在把「人写的行号」迁到「编译器给出的位置」。
课程如果要求你填行号，下一版 SDK 就会让练习无法编译。
所以这里只要求你认出 CS9137，并知道启用之后仍不要手写旧构造函数。
审计描述用普通的源生成，不拦截调用。
生成器写出的 `ToString` 就是你调用的方法，没有第二份「替换」。

拦截器适合的场景是库想把 `logger.Log("text")` 换成零分配的生成代码，而调用点保持原样。
那是生成器作者的工具。
应用代码直接写生成后的形状，或者调用生成的方法，更清楚。
第 5 章的 `.Result` 也不会被拦截器静默换掉。
那种错误用分析器说出来，见下一课。

## 生成器才是位置的来源

`InterceptableLocation` 上能读到 `Version` 和 `Data`。
这两个值不是行号的另一种写法。
它们把语法节点在这次编译里的身份编码进去。
生成器在 `RegisterSourceOutput` 里发出特性，特性的构造参数就是这对数据。
手写时你没有语义模型，也就没有这份数据。
所以 CS9270 不是一条可以忽略的风格警告。
它说明你用的构造函数已经不在支持的路径上。

即使将来行号构造函数回来，课程仍然不把列号写进测试。
源码多一个空格，列就变了。
`CSharpGeneratorDriver` 可以对生成器做稳定的文本断言。
对拦截器位置做文本断言会把测试绑在格式化上。
这一课的测试只断言功能未启用时的 CS9137。
那条诊断不依赖列号。

`GetInterceptableLocation` 在语义模型上，输入是一个调用的语法节点。
节点如果不是调用，返回 null。
生成器应跳过 null，而不是发出空的特性。
本章不写这个生成器。
测试如果要覆盖它，必须把位置数据当成不透明字符串比较，不能拆开成行号。
那会把测试写成对编译器内部格式的快照，SDK 一升级就碎。

CS9137 的文本里已经给出要添加的属性名。课文引用 id，项目文件不要凭记忆写旧名字。

## 常见错误

- 把 `InterceptorsPreviewNamespaces` 写进 .NET 11 的项目，以为功能已经打开。这个 SDK 的错误信息要的是 `InterceptorsNamespaces`。
- 自己定义 `(string, int, int)` 的特性并填行号。CS9270 说它不受支持。
- 没看 CS9137 就调试「为什么调用没有被替换」。功能根本没启用。
- 用拦截器修改别人的程序集里的调用，当作热补丁。位置编码绑定的是这一次编译的语法树。
- 在课程练习里断言某一行某一列。格式化一变，列就变了。

## 可运行的例子

`MetaDemo` 在进程里编译那段特性，打印 `interceptor-ids=CS9137`，并断言这个 id 存在。
它不启用命名空间，所以不会真正替换调用。
[`InterceptorTests`](../tests/InterceptorTests.cs) 用同一段源码做同样的断言。

示例把诊断 id 拼成一行 `interceptor-ids=CS9137`。
编译里如果还有别的错误，这一行可能变成逗号分隔的多个 id。
断言只要求包含 `CS9137`，不要求它是唯一诊断。
这样多一个无关警告不会让示例退出码变成 1。
课文引用的是这一次运行里实际出现的那个 id。

## 检查点

1. 默认编译拦截器特性时，诊断 id 是什么？
2. 项目属性的名字是什么？
3. CS9270 拒绝的是哪一种构造函数？
4. 支持的位置从哪个 Roslyn 类型来？
5. 为什么这一章不用拦截器做审计描述？

<details>
<summary>答案</summary>

1. `CS9137`。功能在该命名空间没有启用。
2. `InterceptorsNamespaces`。错误信息里写的就是这个。
3. `(string filePath, int line, int column)`。它让你手写行号。
4. `InterceptableLocation`。生成器从语义模型取出 `Version` 和 `Data`。
5. 审计文本是新方法，不是去替换一个已有调用。普通源生成更稳定，也不依赖仍在迁移的位置编码。

</details>
