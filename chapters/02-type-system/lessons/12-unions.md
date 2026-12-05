# 封闭类型和联合

一组相关的结果如果用基类加若干子类表示，编译器不知道你是否已经写全。
以后加一个子类，旧的 switch 仍能编译，然后在运行时掉进默认臂。
C# 15 的 `closed` 和 `union` 把成员名单交给编译器。
漏一个分支，就是编译错误。

## closed record

```csharp
closed record class Gate;
sealed record ShutGate : Gate;
sealed record OpenGate(int Percent) : Gate;
```

在 SDK 11.0.100 上，对 `Gate` 的 switch 只写 `ShutGate` 和 `OpenGate` 就能编译。
不需要默认臂。
示例构造 `OpenGate(1)`，匹配臂读出 `Percent`，结果是 `open:1`。
数字用不变文化，避免当前文化把小数点印成逗号。
再加一个派生记录而不改 switch，编译会失败。
这就是穷尽。

`closed` 只能约束同一程序集里的继承。
它不是运行时的访问检查。
不要把它理解成安全边界。

## union

```csharp
public readonly record struct Success<T>(T Value);
public readonly record struct Failure(string Message);
public union Outcome<T>(Success<T>, Failure);
```

`union` 是一个能且只能装进其中一个成员的值。
[`Outcomes.TryGet`](../../../exercises/ch02/Outcomes.cs) 在 `Success<T>` 上返回 true 并写出值，在 `Failure` 上返回 false 并把输出设为 null。
`Describe` 对成功返回 `ok:` 加值的文本，对失败返回 `err:` 加消息。
测试使用字符串，避免值的格式化再引入文化问题。
`Fail` 拒绝 null 和空白消息。
没有消息的失败无法被调用者展示。

示例里的 `DemoResult` 是同一语法的非泛型版本。
`DemoOk(3)` 走到 ok 臂，`DemoErr("no")` 走到 err 臂。
示例在每次运行时执行这两次 switch。

## 和 bool 加 out 的差别

`TryGet` 仍然返回 bool，因为有的调用者只想要值。
`Outcome<T>` 本身可以传给只接受这一种结果的方法，不会在半路把成功和失败拆成两个容易对不齐的变量。
`bool TryGet` 单独存在时，调用者可能忘记看返回值。
联合把两种结果放进一个类型，忘记处理时编译器会叫。

## Outcome 的两条路

`Ok("go")` 得到 `Success<string>`。
`TryGet` 返回 true，输出是 `go`。
`Describe` 返回 `ok:go`。
`Fail<string>("nope")` 得到 `Failure`。
`TryGet` 返回 false，输出是 null。
`Describe` 返回 `err:nope`。
`Fail<int>("  ")` 抛 `ArgumentException`。
`null` 消息抛 `ArgumentNullException`。
类型参数要写出来，因为失败臂上没有 `T` 的值，编译器无从推断。

`TryGet` 的 `switch` 语句带了一条默认臂，把输出设为 default 并返回 false。
在 SDK 11.0.100 上，语句形式只写两个成员时，编译器仍报告 **CS0161**（不是所有路径都返回）和 **CS0177**（`out` 没有赋值）。
它没有把这个联合当成已经穷尽。
`Describe` 用 switch 表达式，只写两个成员就能编译。
示例里的 `DemoResult` 同样只有 `DemoOk` 和 `DemoErr` 两臂。
`DemoOk("go")` 取出 `Text`，结果是 `go`。

默认臂不是业务上的第三种结果。
如果联合以后多了一个成员，表达式形式会编译失败，语句形式会掉进默认臂并假装失败。
新成员应该变成一次编译错误，而不是一次安静的 false。
练习的 `Describe` 因此不用默认臂。
示例每次运行都执行 `DemoOk("go")` 和这条封闭的 `Gate` switch。
失败时示例退出码是 1，成功时打印 `TypeSystemDemo: ok`。
`closed` 只约束同一程序集里能看见的继承。
它不是运行时的访问检查，也不是安全边界。
别的程序集不能再派生 `Gate`，是因为记录的继承名单在编译这份程序集时已经关闭。
不要把「编译器会报漏掉的分支」理解成「运行时不可能出现别的值」。

## 检查点

1. `closed` 比普通基类多给了编译器什么？
2. `union Outcome<T>` 为什么比 `bool` 加一个可能为 null 的值更难用错？
3. `Fail(" ")` 为什么不能构造出失败？
4. 穷尽检查会不会在运行时阻止别的程序集做奇怪的转换？

<details>
<summary>答案</summary>

1. 完整的派生名单。switch 漏了成员就不能编译。
2. 成功和失败是同一个值的两种形态。调用者必须分支，不能只拿一个可能为 null 的值继续走。
3. 空白消息无法展示。构造时就拒绝，联合里不会出现没有文本的失败。
4. 不会。它是编译期对已知成员的检查，不是运行时的安全边界。

</details>

练习：[Outcomes](../../../exercises/ch02/Outcomes.cs)。
