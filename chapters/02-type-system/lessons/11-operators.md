# 运算符和转换

运算符是方法。
`a + b` 可以解析成某个类型上的 `op_Addition`。
转换运算符是另一类方法：`implicit` 或 `explicit`。
它们让类型读起来像内置数字，也让错误更容易藏进一个符号里。
只在含义和内置运算一样自然时才写。

## 加法

```csharp
public static Meters operator +(Meters left, Meters right)
{
    checked { return new Meters(left.Value + right.Value); }
}
```

[`Meters`](../../../exercises/ch02/Meters.cs) 的 `+` 在溢出时抛 `OverflowException`。
`int.MaxValue` 米再加 1 米不是一个负数长度。
两个操作数类型相同，结果仍是 `Meters`，不是裸 `int`。
单位留在类型里。

`Money.Add` 没有用 `+`，因为还要检查货币是否相同。
一个符号表达不了「货币不同就拒绝」。
方法名把这份额外的失败写在调用点。
运算符做不到这一点时，就不要用运算符。

## 显式转换

```csharp
public static explicit operator int(Meters value) => value.Value;
```

`(int)meters` 是调用者在说「我现在要裸的个数」。
不要写成 `implicit`。
隐式转换会让 `Meters` 悄悄变成 `int`，然后和别的整数相加，单位消失。
显式转换强迫调用点写一个转换。

`Meters` 的构造函数不拒绝负数。
这一类型只负责把个数留在类型里，并在相加时检查溢出。
「长度不能为负」是调用者的领域规则，没有写进这个练习。
转换成 `int` 也不再检查范围，因为 `Value` 本来就是 `int`。

## 和泛型数学的关系

`INumber<T>` 的加法是静态抽象运算符。
`NumberStats` 里的 `sum + value` 解析到 `T` 自己的运算符。
你自己的 `Meters` 没有实现 `INumber<Meters>`。
它只有米和米相加这一个运算，不需要成为通用的数字。
不要为了一个练习去实现整份 `INumber<T>`。
那份接口很大，漏一个成员，类型就不完整。

## 调用点长什么样

```csharp
Meters sum = new Meters(2) + new Meters(3);
int count = (int)sum;
```

`sum` 的 `Value` 是 5。
测试把转换结果和 5 比较。
`new Meters(int.MaxValue) + new Meters(1)` 抛 `OverflowException`。
如果加法不放进 `checked`，这个测试失败，而且失败的方式是得到一个负数，断言还没来得及看到异常。

`Money.Add` 保持方法，是因为货币不同要抛 `ArgumentException`。
`+` 的习惯是「算出一个值」，不是「先检查一份额外的标识再算」。
读到 `a + b` 的人不会去找货币异常。
读到 `a.Add(b)` 的人至少知道这是一次可能失败的操作。

运算符是静态方法。
左操作数不会被当成 `this`。
两边都是值，加法返回新的 `Meters`，不修改 `left`。
`readonly struct` 让这种「不修改」成为类型的性质，而不只是加法方法的性质。
读方法如果需要改字段，编译器会拒绝，而不是像可变结构体那样悄悄复制一份。
`Meters` 没有修改自身的方法。
防御性副本在这个类型上不会出现。
转换成 `int` 是显式的。
调用点必须写 `(int)sum`。
隐式转换会让米在没有转换记号的地方变成裸整数，然后和别的 `int` 相加，单位消失。
测试用的就是这个显式转换，结果是 5。
`Meters` 不实现 `INumber<Meters>`。
它只有米和米相加，没有通用数字那一整套运算。
泛型统计那一题用的是 `int` 和 `double` 已经实现的接口。

## 检查点

1. `Meters` 的加法为什么放在 `checked` 里？
2. 为什么转换成 `int` 是显式的？
3. 什么情况下不该用运算符，而该用方法？
4. `Meters` 为什么不实现 `INumber<Meters>`？

<details>
<summary>答案</summary>

1. 长度溢出应该抛，而不是绕成负数。
2. 隐式转换会在调用者没有写转换的地方丢掉单位。
3. 运算还有额外的失败条件时，例如货币必须相同。符号藏不住那个条件。
4. 它不是通用数字，只定义了同单位相加。`INumber<T>` 要求一整套运算。

</details>

练习：[Meters](../../../exercises/ch02/Meters.cs)、[Money.Add](../../../exercises/ch02/Money.cs)。
