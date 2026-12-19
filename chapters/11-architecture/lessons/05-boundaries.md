# 模块边界和架构测试

命名空间会漂移。
有人在领域文件里加一个 `using`，编译器不会拒绝，因为都在同一个程序集里。
架构测试读的是依赖，不是文件夹。

NetArchTest 看程序集里的类型引用。
`ArchitectureTests` 有三条：

- `DotNetMastery.Chapter11.Domain` 不能依赖 `Application` 或 `Infrastructure`。
- `Application` 不能依赖 `Infrastructure`。
- `Infrastructure` 必须依赖 `Application`。第三条是为了端口真的被实现，不是为了禁止别的东西。

失败时 `FailingTypeNames` 会列出类型。
断言把它们拼进消息，而不是只说 false。

这不是多项目。
多项目让错误的引用无法编译。
同一程序集里的测试在 CI 上抓住已经写进去的引用。
两条可以同时有。
这一章先用测试，因为类型数量还不值得四个 csproj，而自检要求练习和解答各有一个主项目。

手写反射只能看见字段和签名。
方法体里的局部变量它看不见。
NetArchTest 看的是 IL 里的类型引用，所以方法体里 new 一个基础设施类型也会失败。
这就是用它而不是只扫属性的原因。

模块单体的边界是部署仍是一个进程，代码仍按模块拒绝乱引用。
拆成服务是以后的事。
先能在一个进程里说清谁不能调用谁。

测试项目引用 `NetArchTest.Rules` 1.3.2。
练习项目和解答项目都不引用它。
规则属于裁判，不属于被测代码。
`TestResult` 要写成 `NetArchTest.Rules.TestResult`。
不限定的话，会和 xUnit 的 `TestResult` 撞名。

## 测试实际检查的程序集

`typeof(JournalEntry).Assembly` 在解答模式是 `DotNetMastery.Chapter11` 的解答构建。
练习模式是同名的练习构建。
两边的命名空间必须一样，否则测试在练习里会因为找不到类型而失败，那不是架构失败，是桩没编译。
练习里的方法体是抛出，类型引用仍在签名上。
`MemoryEntryStore` 仍实现 `IEntryStore`。
所以「基础设施依赖应用层」在练习模式也成立。
领域文件里没有应用层的 using。
有人在练习里为了少写类型而加上那个 using，解答模式和练习模式会一起红。

`HaveDependencyOnAny` 接受两个命名空间。
一条规则覆盖应用和基础设施。
不要拆成两条却只断言第一条。
漏掉的那条会在有人引用存储时保持绿色。

失败消息用逗号拼类型名。
空的失败列表表示成功。
不要把 `IsSuccessful` 取反来「证明测试能失败」。
那是变异时临时做的事，提交前要恢复。

`ResideInNamespace` 匹配的是命名空间，不是文件夹名。
把文件挪到别的目录，只要命名空间不变，规则仍在。
把类型改到 `DotNetMastery.Chapter11` 根命名空间，它就不再受这三条约束。
所以新类型要放进三个命名空间之一，不要丢在根上。

熔断、缓存、追踪的命名空间不在这三条里。
它们可以依赖 Polly、`HttpClient`、OpenTelemetry。
它们不可以被领域引用。
这一章没有第四条去禁止领域引用 `Resilience`。
若有人把 `JournalBreaker` 写进 `JournalEntry`，现有的「领域不依赖应用和基础设施」抓不住它。
模块再多一个时，把那条规则补上。
现在先把已经划开的三层钉死。

## 常见错误

- 测试只检查文件名包含 `Domain`。
- 失败时不打印类型名。修的人不知道是哪一个。
- 为了让测试通过把基础设施类型挪进领域命名空间。
- 把「必须依赖 Application」理解成基础设施可以跳过领域。存储仍使用 `JournalEntry`。
- 不限定 `TestResult`，编译失败，看起来像架构测试坏了。

## 练习

规则在 `chapters/11-architecture/tests/ArchitectureTests.cs`，不在练习项目里。
练习项目没有 NetArchTest 引用。
测试项目引用它，并对当前 `CourseMode` 指向的那个程序集做检查。

你改领域类型时，不要为了方便引用 `MemoryEntryStore`。
存储只在基础设施文件里 new。
应用层只看见接口。
这就是测试要保持的形状。

`HaveDependencyOn` 匹配的是命名空间前缀的依赖，不是类名包含单词。
把类型命名成 `InfrastructureHelper` 放在领域命名空间里，测试不会因此变红。
把真正的 `DotNetMastery.Chapter11.Infrastructure` 类型用在领域方法里，才会红。
名字不是边界。引用才是。

## 可运行的例子

示例不跑 NetArchTest。
`dotnet test` 的 `ArchitectureTests` 才是这条规则的输出。
绿，表示当前程序集的三个命名空间符合上面三条。

## 检查点

1. 为什么同一程序集仍要测依赖？
2. NetArchTest 比反射签名多看见什么？
3. 领域不能依赖哪两个命名空间？
4. 基础设施为什么必须依赖应用层？
5. 这和拆微服务是一回事吗？
6. 为什么 `TestResult` 要写全名？

<details>
<summary>答案</summary>

1. 编译器不区分命名空间的方向。
2. 方法体里的类型引用。
3. `Application` 和 `Infrastructure`。
4. 端口 `IEntryStore` 在应用层，实现必须看见它。
5. 不是。这是一个进程里的模块边界。
6. 不限定会和 xUnit 的 `TestResult` 撞名。

</details>
