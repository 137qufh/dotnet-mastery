# 方法、重载、局部函数

方法是一段有名字的计算，加上调用约定：参数怎么进去，结果怎么出来。
名字属于可读性。
类型和参数种类（`ref`、`out`、`params`）才决定重载时选中谁。

## 签名里有什么

签名包含名字、类型参数、参数的类型和种类。
返回类型不参与重载区分：不能只靠返回 `int` 还是 `long` 来区分两个同名方法。
参数名字也不参与重载，但参与 `nameof` 和可读性。
`ArgumentNullException` 的 `ParamName` 应当是调用者写错的那个名字。
测试会检查它。

```csharp
public static int Sum(params int[] values)
```

`params` 让调用写成 `Calls.Sum(1, 2, 3)`。
编译器把实参收成数组。
不传任何实参时，数组是空的，不是 `null`，和是 0。
显式传入 `null` 才是 `null`，这时抛 `ArgumentNullException`。
溢出按不检查的加法绕回，和 `Sequences.Sum` 同一条契约。
`int.MaxValue` 再加 1 得到 `int.MinValue`。

空数组和 `null` 必须分开。
把两者都当成 0，会把「调用者明确传入了 null」吞掉。

## 局部函数能看见外层

局部函数写在方法里面。
它能使用外层的局部变量和参数，自己的名字不出这个方法。
适合把一段只在此处使用的计算命名，而不必把它提升成类型的公开成员。

```csharp
public static int Clamp(int value, int low, int high)
{
    if (low > high)
    {
        throw new ArgumentException("Range is reversed.", nameof(high));
    }

    return Bounded(value);

    static int Bounded(int value) => value;
}
```

上面的 `static` 局部函数不能捕获外层变量。
不加 `static` 就可以捕获。
捕获不是免费的：编译器可能把它变成一个闭包对象。
本章不测量这个分配。
规则是：不需要外层变量时加上 `static`，让捕获变成编译错误，而不是一次安静的分配。

递归的局部函数可以写阶乘，但 `int` 会很快溢出。
本章不把递归当默认工具。
能用循环写清的，用循环。

## 表达式体

```csharp
static int Square(int n) => n * n;
```

这只是一个表达式当方法体。
它并不更高效。
方法里出现第二条语句，就回到花括号。
解答里两种都有。
选择标准是读的人要不要在脑子里补分号。

## 重载决议看的是调用点

调用 `Sum(1, 2)` 和 `Sum(new[] { 1, 2 })` 都能进 `params` 数组。
如果旁边还有一个 `Sum(int[] values)` 而没有 `params`，数组那个更精确。
本章的练习没有这种成对重载。
你在读库代码时会遇到：编译器选择的是最具体的可行签名，不是「文件里写在上面的那个」。
看不懂时，把实参类型写全，重载通常就只剩一个。

## 检查点

1. 为什么不能靠返回类型区分重载？
2. `Sum()` 和 `Sum(null!)` 有什么不同？
3. `static` 局部函数禁止什么？
4. 表达式体适合什么方法，不适合什么方法？

<details>
<summary>答案</summary>

1. 调用点可以不使用返回值。编译器那时无法靠返回类型选择。
2. 无实参得到空数组，和是 0。`null` 抛 `ArgumentNullException`。
3. 捕获外层的局部变量和参数。需要捕获就不要加 `static`。
4. 适合单个表达式。出现第二条语句或需要提前返回时用块。

</details>

练习：[Calls.Sum](../../../exercises/ch01/Calls.cs)、[Calls.Repeat](../../../exercises/ch01/Calls.cs)。
`Repeat` 用 `StringBuilder`，下一组课文会讲它为什么不是 `+=`。
## 把 Sum 的两种空分开

`Calls.Sum()` 没有实参。
编译器传入空数组，循环不跑，结果是 0。
`Calls.Sum(null!)` 传入的就是 null。
方法第一行抛 `ArgumentNullException`，参数名是 `values`。
若实现把 null 当成空数组，第二个测试失败，调用者失去了「我传错了」的信号。
`Calls.Sum(int.MaxValue, 1)` 使用不检查的加法，结果是 `int.MinValue`。
这和 `Sequences.Sum` 同一条契约。
检查过的加法在 `CheckedOps`，不要混进 `Sum`。
