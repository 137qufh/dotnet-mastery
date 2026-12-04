# 继承、虚调用、sealed

类的继承表达的是「可以替换」：基类变量可以持有派生对象，调用虚方法时执行派生类的实现。
这不是免费的。
它让一份调用点对应多种实现，也让「这个类型不会再有子类」变成一个需要写下来的决定。

## 虚方法

```csharp
public abstract class Shape
{
    public abstract int Area();
}

public sealed class Rectangle : Shape
{
    public override int Area()
    {
        checked { return Width * Height; }
    }
}
```

`Shape shape = new Rectangle(3, 4)` 时，`shape.Area()` 是 12。
变量的编译时类型是 `Shape`，运行时对象是 `Rectangle`。
`override` 替换的是虚槽里的实现。
`sealed` 放在类上，表示这个类不能再被派生。
矩形的面积公式不打算被改写，所以类是密封的。

宽或高不是正数时构造函数抛 `ArgumentOutOfRangeException`。
面积用 `checked` 乘法。
`int.MaxValue` 乘 2 抛 `OverflowException`，而不是绕成负数。
非法的形状不会以对象的形式存在。

## IL 里的 callvirt

示例在 SDK 11.0.100 上检查了三个调用点，它们的方法体都含有 `callvirt`（`0x6F`）：

- 通过基类参数调用虚方法。
- 对密封类上的非虚实例方法 `Read()`。这个方法体里没有 `call`（`0x28`）。
- 对密封重写 `Dog.Voice` 的直接调用。

`callvirt` 在这里同时承担两件事：虚分派，以及对实例方法做空引用检查。
非虚方法也用它，是因为空引用要在调用前被发现。
不要根据「类是 sealed」就断言 IL 一定变成 `call`。
这次测量没有变成 `call`。
JIT 以后仍可能去虚拟化。
那是运行时那一章的事，不是 C# 编译器在 IL 里给你的保证。

在密封类上把一个方法声明成 `virtual`，而基类里没有同名虚方法，是编译错误 **CS0549**。
要覆盖，就覆盖基类已经是虚的方法。
密封只禁止再派生，不把已有的虚方法从虚表里删掉。

## new 不是 override

派生类用 `new` 隐藏基类方法时，通过基类变量调用的仍是基类方法。
那不是多态，是两个同名方法。
本章的练习用 `override`。
如果你发现必须用 `new` 才能编译，说明签名没有匹配虚方法，先改签名，不要隐藏。

## 和 Java 比一句

Java 的实例方法默认是虚的。
C# 的实例方法默认不是虚的，必须写 `virtual` 或 `abstract`，派生类写 `override`。
忘记 `override`、只写一个同名方法，在 C# 里是隐藏，并且编译器会警告。
警告在本仓库是错误。
所以「我写了同名方法」不等于「我覆盖了虚方法」。

## 面积这条路径

`Rectangle` 的宽和高在构造时必须是正数。
`0` 和负数抛 `ArgumentOutOfRangeException`，对象不会被构造出来。
`Area` 用 `checked` 做乘法。
`int.MaxValue` 乘 2 抛 `OverflowException`。
未检查的乘法会绕成负数，调用者会把一块非法面积当成合法数据继续加。
测试把变量的编译时类型写成 `Shape`，所以通过的是虚调用，不是「我知道它是矩形所以直接算」。

如果 `Area` 忘了 `override`，本仓库把隐藏警告当错误，练习编译不过。
如果乘法不放进 `checked`，溢出测试失败。
两处都是这一课的内容，不是额外的风格要求。

`Shape` 本身不能 `new`。
测试用 `Shape shape = new Rectangle(3, 4)`，调用的是矩形的面积。
把 `Rectangle` 再派生出 `Square` 在这个程序集里会被 `sealed` 拒绝。
需要另一种形状时，写另一个密封的派生类，而不是在矩形上打洞。

## 检查点

1. `Shape shape = new Rectangle(3, 4); shape.Area()` 执行谁的方法？
2. 为什么 `Rectangle` 是 `sealed`？
3. `callvirt` 是否只出现在虚方法上？
4. `new` 和 `override` 通过基类变量调用时有什么差别？

<details>
<summary>答案</summary>

1. `Rectangle.Area`。运行时对象决定虚方法的实现。
2. 面积公式不需要再被派生类替换。密封把这个决定写进编译器。
3. 不是。非虚实例方法也可以是 `callvirt`，用来做空检查。本 SDK 上测到的就是这样。
4. `override` 会执行派生实现。`new` 隐藏后，基类变量仍执行基类方法。

</details>

练习：[Rectangle](../../../exercises/ch02/Shapes.cs)。
