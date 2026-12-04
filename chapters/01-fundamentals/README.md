# 01 C# 基础

状态：**已完成**。

这一章建立「能读、能改、能预测」的最小语言。类型系统、集合、LINQ、异步都还没到。练习和解答故意不用 LINQ，自检会拒绝 `.Where(`、`.Select(` 这一类调用。你如果写了，构建也许能过，自检不会过。仓库在解答上执行这条约束；你的练习项目没有这条扫描，但测试不会因为你用了 LINQ 就放宽行为。

## 阅读顺序

1. [程序、变量、赋值](lessons/01-programs-and-variables.md)
2. [整数、溢出、文化](lessons/02-numbers-and-culture.md)
3. [控制流](lessons/03-control-flow.md)
4. [方法](lessons/04-methods.md)
5. [字符串](lessons/05-strings.md)
6. [数组](lessons/06-arrays.md)
7. [异常](lessons/07-exceptions.md)
8. [对象，以及它和 int 的差别](lessons/08-objects.md)
9. [检查点](lessons/09-checkpoint.md)
10. [本章项目：锻坊日志内核](lessons/10-project-journal.md)

## 动手

```bash
dotnet run --project chapters/01-fundamentals/examples/FundamentalsDemo
dotnet test --project chapters/01-fundamentals/tests/Ch01.Tests.csproj
```

示例以 `FundamentalsDemo: ok` 结束。失败时退出码是 1，仓库自检会抓住它。练习在 [`exercises/ch01`](../../exercises/ch01)，解答在 [`solutions/ch01`](../../solutions/ch01)。

## 交给锻坊的一层

内存里的工作日志：添加、按标签查找、汇总、改标题，以及一行文本的解析。没有数据库，没有 `List<T>` 的封装。数组怎么长大，要自己看见。第 3 章再把这件事收进集合类型。
