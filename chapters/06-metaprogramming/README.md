# 06 反射、特性、源生成器与表达式树

状态：**已完成**。

反射把「调用哪个方法」推迟到运行时。特性只是挂在声明上的数据。源生成器在编译期读这些数据，写出普通的 C#。表达式树是可以检查、改写、再编译成委托的代码。

示例 [`MetaDemo`](examples/MetaDemo/Program.cs) 打印 `MethodInfo.Invoke` 和编译后委托的耗时与分配、`UnsafeAccessor` 的结果、开放泛型，以及拦截器在默认项目里的编译错误号。它以 `MetaDemo: ok` 结束。

## 阅读顺序

1. [Type、MemberInfo 和 BindingFlags](lessons/01-members.md)
2. [开放泛型和 MakeGenericType](lessons/02-generics.md)
3. [Invoke 和编译后的委托](lessons/03-invoke.md)
4. [特性和 AttributeUsage](lessons/04-attributes.md)
5. [裁剪、AOT 和 DynamicallyAccessedMembers](lessons/05-trim.md)
6. [UnsafeAccessor](lessons/06-unsafe-accessor.md)
7. [构造和编译表达式树](lessons/07-expressions.md)
8. [ExpressionVisitor](lessons/08-visitor.md)
9. [增量源生成器](lessons/09-generators.md)
10. [生成器缓存](lessons/10-generator-cache.md)
11. [拦截器](lessons/11-interceptors.md)
12. [分析器和代码修复](lessons/12-analyzers.md)
13. [检查点](lessons/13-checkpoint.md)
14. [项目：审计描述生成器](lessons/14-project-audit.md)

## 动手

```bash
dotnet run --project chapters/06-metaprogramming/examples/MetaDemo
dotnet test --project chapters/06-metaprogramming/tests/Ch06.Tests.csproj
```

运行时练习在 [`exercises/ch06`](../../exercises/ch06)。生成器在 [`exercises/ch06-audit`](../../exercises/ch06-audit)。分析器和修复在 [`exercises/ch06-fix`](../../exercises/ch06-fix)。解答在同名的 `solutions/` 目录。

## 交给锻坊的一层

[`AuditGenerator`](../../exercises/ch06-audit/AuditGenerator.cs) 读 `[AuditDescribe]`，为 `partial class` 写出 `ToString` 和 `AuditEquals`。类型不是 partial 时给出 `AUDIT001`，不写出半份代码。
