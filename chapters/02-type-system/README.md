# 02 类型系统

状态：**已完成**。

这一章解释第 1 章看见的复制：值类型复制字段，引用类型复制引用，装箱再复制一次到堆上。
在此之上是虚调用、接口、记录、泛型、可空分析、模式、标志、相等和运算符。
C# 15 的 `closed` 和 `union` 用来把锻坊的接受和拒绝收成一个必须穷尽的类型。

示例 [`TypeSystemDemo`](examples/TypeSystemDemo/Program.cs) 断言结构体复制、防御性副本、记录的 `==` 与 `with`、封闭 switch、联合 switch，以及 `box`（`0x8C`）、`unbox.any`（`0xA5`）、`callvirt`（`0x6F`）和 `constrained`（`FE 16`）。
它以 `TypeSystemDemo: ok` 结束。
失败时退出码是 1。

## 阅读顺序

1. [复制：值、引用、防御性副本](lessons/01-copying.md)
2. [装箱](lessons/02-boxing.md)
3. [继承、虚调用、sealed](lessons/03-inheritance.md)
4. [接口、默认实现、静态抽象](lessons/04-interfaces.md)
5. [记录：相等、with、解构](lessons/05-records.md)
6. [泛型、约束、变体](lessons/06-generics.md)
7. [可空引用类型](lessons/07-nullable.md)
8. [模式匹配](lessons/08-patterns.md)
9. [枚举和标志](lessons/09-enums.md)
10. [相等和哈希](lessons/10-equality.md)
11. [运算符和转换](lessons/11-operators.md)
12. [封闭类型和联合](lessons/12-unions.md)
13. [检查点](lessons/13-checkpoint.md)
14. [项目：锻坊的封闭决定](lessons/14-project-forge-types.md)

## 动手

```bash
dotnet run --project chapters/02-type-system/examples/TypeSystemDemo
dotnet test --project chapters/02-type-system/tests/Ch02.Tests.csproj
```

练习在 [`exercises/ch02`](../../exercises/ch02)，解答在 [`solutions/ch02`](../../solutions/ch02)。
不传 `CourseMode` 时测试打在练习上，桩抛 `NotImplementedException`。

## 交给锻坊的一层

`EntryDecision` 是接受或拒绝。
空白标题、非法标签、重复标签是拒绝码。
null 仍是 `ArgumentNullException`。
可空注解和联合一起用，这一层不靠「返回 null 表示失败」。
