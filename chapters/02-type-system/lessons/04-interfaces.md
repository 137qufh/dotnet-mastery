# 接口、默认实现、静态抽象

接口是一份能力合同，不是一个基类。
一个类可以实现多份接口。
接口不负责给你字段，也不负责给你「这是一种矩形」这种身份。
身份用类或记录。
能力用接口。

## 默认实现

从 C# 8 起，接口方法可以有方法体。

```csharp
interface ILog
{
    string Name();
    string Extra() => Name() + "!";
}
```

实现类只写 `Name` 时，通过接口调用 `Extra` 得到 `Name()` 再加 `!`。
在 SDK 11.0.100 上，`Logger.Name` 返回 `log`，`Extra` 返回 `log!`。
默认实现让接口可以加方法而不立刻打断每一个实现类。
它也让「这个方法到底谁写的」变得不那么明显。
调试时要看调用点的编译时类型是接口还是类。
类自己若没有这个方法，调用必须经过接口。

默认实现不是多重继承。
接口仍然不能有实例字段。
状态留在类或结构体里。

## 静态抽象和 INumber&lt;T&gt;

`INumber<T>` 用静态抽象成员描述「这个类型自己的加法和零」。
约束 `where T : INumber<T>` 之后，`T.Zero`、`+`、`/` 可以写在泛型方法里。
方法只编译一次，但每个 `T` 有自己的实现。
这和 Java 的类型擦除不同。
.NET 的泛型在运行时保留 `T`。
`List<int>` 和 `List<string>` 是不同的运行时类型，值类型元素不会为了放进列表而被装箱。

[`NumberStats`](../../../exercises/ch02/NumberStats.cs) 就是这份合同的练习。
`Sum` 从 `T.Zero` 开始累加。
`MeanTruncating` 用 `T.CreateChecked(length)` 把个数变成 `T`，再做除法。
`int` 的平均是向零截断：`1, 2, 4` 的和是 7，平均是 2。
`double` 的 `1, 2, 3` 平均是 2。
空数组抛 `ArgumentException`。
`null` 抛 `ArgumentNullException`。
不要为 `int` 和 `double` 各写一份循环。

## 显式实现

一个类可以显式实现接口方法，使该方法只能通过接口调用。
这用来解决两个接口有同名方法、含义却不同的情况。
本章的练习不需要显式实现。
认得出 `ILog.Extra` 这种「类型上没有、接口上有」的调用即可。

## 把平均写完

`MeanTruncating` 先调用 `Sum`。
空数组和 `null` 因此只在一个地方被拒绝。
`Sum` 从 `T.Zero` 开始，而不是从 `default`。
`default` 对 `int` 是 0，碰巧等于 `Zero`。
对以后可能出现的自定义数字，`Zero` 才是接口保证的加法单位元。

个数要变成 `T`，用 `T.CreateChecked(values.Length)`。
`Length` 是 `int`。
`CreateChecked` 在装不下时抛，而不是静默截断。
然后做 `sum / count`。
`int` 的 `[1, 2, 4]`：和是 7，个数是 3，商是 2。
`double` 的 `[1.0, 2.0, 3.0]`：和是 6，商是 2。
测试把后者写成 `2.0`，避免和整数 2 的重载搞混。

`Min` 和 `Max` 取第 0 个元素当起点，再向后扫描。
不要用 `T.Zero` 当最小值的起点。
全是负数时，零比它们都大，结果会错。
空数组在读第 0 个元素之前就已经被 `Require` 拒绝。

## 默认实现容易看错调用点

`Extra` 的方法体在接口里。
实现类如果没有声明 `Extra`，通过类的编译时类型可能调不到它。
通过接口调用才会用默认实现。
调试时先看编译时类型。
本章不把带方法体的接口方法放进练习。
练习桩必须是 `throw new NotImplementedException()`。
默认实现留在课文和你自己的实验里。

## 检查点

1. 默认接口方法解决什么，不解决什么？
2. `INumber<T>` 的 `T.Zero` 为什么能出现在泛型方法里？
3. `MeanTruncating` 对 `int` 数组 `[1, 2, 4]` 为什么是 2 不是 2.333？
4. .NET 泛型和 Java 擦除的一个可见差别是什么？

<details>
<summary>答案</summary>

1. 它让接口可以追加带默认行为的方法。它不提供实例字段，也不是多重继承。
2. 静态抽象成员由约束保证：每个 `T` 都必须提供自己的零。
3. `int` 除法向零截断。7 / 3 是 2。
4. `List<int>` 在运行时仍是 int 的列表，元素不必装箱。擦除做不到这一点。

</details>

练习：[NumberStats](../../../exercises/ch02/NumberStats.cs)、[Generics.MaxOf](../../../exercises/ch02/Generics.cs)。
