# 01 C# 基础

状态：**已完成**。

这一章建立「能预测表达式、字符串和对象在运行时会变成什么」的语言表面。类型系统、集合、LINQ、异步还没到。解答不用 LINQ，自检会拒绝 `.Where(`、`.Select(` 这一类调用。

示例 [`FundamentalsDemo`](examples/FundamentalsDemo/Program.cs) 把整数除法、驻留、字素、异常筛选器的顺序、以及 `add` / `add.ovf` / `rethrow` 的操作码断言进同一次运行。它以 `FundamentalsDemo: ok` 结束。失败时退出码是 1。

## 阅读顺序

1. [程序与变量](lessons/01-programs-and-variables.md)
2. [运算符和优先级](lessons/02-operators-and-precedence.md)
3. [整数和溢出](lessons/03-integers-and-overflow.md)
4. [转换和文化](lessons/04-conversions-and-culture.md)
5. [控制流](lessons/05-control-flow.md)
6. [switch 表达式](lessons/06-switch-expressions.md)
7. [方法](lessons/07-methods.md)
8. [参数：ref、out、in、params](lessons/08-parameters.md)
9. [字符串、相等、驻留](lessons/09-strings.md)
10. [格式化和插值](lessons/10-formatting.md)
11. [StringBuilder](lessons/11-stringbuilder.md)
12. [Rune 和字素](lessons/12-unicode.md)
13. [数组](lessons/13-arrays.md)
14. [异常](lessons/14-exceptions.md)
15. [类和属性](lessons/15-classes.md)
16. [值和引用](lessons/16-values-and-references.md)
17. [检查点](lessons/17-checkpoint.md)
18. [项目：锻坊日志](lessons/18-project-journal.md)

## 动手

```bash
dotnet run --project chapters/01-fundamentals/examples/FundamentalsDemo
dotnet test --project chapters/01-fundamentals/tests/Ch01.Tests.csproj
```

练习在 [`exercises/ch01`](../../exercises/ch01)，解答在 [`solutions/ch01`](../../solutions/ch01)。不传 `CourseMode` 时测试打在练习上，桩抛 `NotImplementedException`。

## 交给锻坊的一层

内存日志：添加、按标签查找、汇总、改标题、一行文本。星号题是检查过的表达式求值器、不变文化的定点格式化，以及按字素反转的 Unicode 工具。它们还不是服务的接口，它们是内核里不能算错的那几块。
