# ref、out、in、params、命名参数

参数的默认方式是按值复制。
对 `int`，复制的是 32 位。
对 `class`，复制的是引用，不是对象。
`ref`、`out`、`in` 改变的是「传的是不是地址」。
`params` 改变的是调用写法。
命名参数改变的是调用点的可读性。
四件事不要收成「高级参数」。

## ref 写回调用者

```csharp
public static void Swap(ref int left, ref int right)
{
    int held = left;
    left = right;
    right = held;
}
```

IL 上，`ref int` 的自增是间接读（`ldind.i4`）、加一、间接写（`stind.i4`）。
地址来自调用者的变量。
所以 `Swap` 能交换调用者的两个局部变量。
去掉 `ref`，方法交换的是副本，调用者什么都看不到，测试失败。

`ref` 要求变量在传入前已经赋值。
它不是 `out`。

## out 是「你必须写」

`out` 在进入方法时可以还没有值。
方法必须在每条正常返回的路径上给它赋值。
`Try` 方法在失败路径写 0，就是为了满足这一点。

```csharp
public static bool TryParsePositive(string text, out int value)
```

成功时 `value` 是解析结果，并且必须大于 0。
失败时 `value` 是 0，返回 `false`。
调用处可以写成：

```csharp
if (Calls.TryParsePositive(text, out int value))
{
    // value 在这个块里一定被赋过
}
```

`null` 文本抛 `ArgumentNullException`，那不是 `Try` 的失败。
`Try` 的 `false` 留给「形状不合法」和「不是正数」。
调用者没给字符串，是另一类错误。

## in 是只读地址

`in int` 也传地址，IL 用 `ldind.i4` 读取，但编译器不允许你写。
对一个 `int` 来说，按值复制通常更简单，也更不容易延长那块存储必须活着的时间。
本章不要求你为了 `int` 去写 `in`。
要认识它，是因为库方法的签名里会出现，而且它不是 `ref` 的别名：你不能通过它修改调用者。

大结构体才值得用 `in` 避免复制。
结构体在类型系统那一章。
现在把 `in` 当成「我拿到地址，但我承诺只读」。

## params 和命名

`params` 已经在方法那一课。
这里补调用点。
命名参数 `exceptIndex: -1` 在实参多、或者旗标的含义从位置上看不出来时有用。
顺序仍然要能对上类型。
命名不是随意换位的借口。

可选参数的默认值是常量，编进调用方。
第 0 章的实验：库把默认值从 1 改成 42，只重编译库，旧程序仍输出 1。
不要用默认参数传递「以后可能会改」的策略。
要改策略，用显式参数或新的重载。

## 检查点

1. `Swap` 为什么必须是 `ref`？
2. `out` 和 `ref` 在「进来时有没有值」上差在哪？
3. `in` 的 IL 为什么仍有间接读？
4. 默认参数存在哪里？

<details>
<summary>答案</summary>

1. 否则交换的是副本。调用者的变量不变。
2. `ref` 进来时必须已赋值。`out` 由方法负责在正常返回前赋值。
3. 传的是地址。读取要通过 `ldind.i4`。只是编译器禁止写出 `stind`。
4. 在调用方被编译时抄走的常量里，不在运行时的库里。

</details>

练习：[Calls.Swap](../../../exercises/ch01/Calls.cs)、[Calls.TryParsePositive](../../../exercises/ch01/Calls.cs)。
## 调用点

```csharp
int left = 1;
int right = 2;
Calls.Swap(ref left, ref right);
```

调用之后 `left` 是 2，`right` 是 1。
去掉签名和调用两边的 `ref`，代码仍可能编译，但两个变量保持 1 和 2。
测试断言的是调用之后的变量，不是方法内部的临时值。
`TryParsePositive(" 1", out int value)` 返回 false，`value` 被写成 0。
`NumberStyles.None` 不吃前导空格。
若改成 `NumberStyles.Integer`，这个输入会变成成功，测试失败。
