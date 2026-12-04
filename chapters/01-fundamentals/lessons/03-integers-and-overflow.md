# 整数、溢出、向零截断

`int` 是 32 位二进制补码。
它能表示的最大正数是 `2147483647`，再加 1 没有「下一个 int」。
默认情况下加法绕回到 `int.MinValue`。
`checked` 把同一条源码变成另一条会抛异常的 IL。
你选择的是失败方式，不是「开不开某个运行时开关」。

## 除法向零，不是向负无穷

```csharp
-7 / 2    // -3
-7 % 2    // -1
```

示例断言了这两行。
向负无穷的商是 `-4`。
那是地板除法，不是 `/`。

[`DivideTruncating`](../../../exercises/ch01/Integers.cs) 就是语言的运算符。
不要把它「修正」成地板。
旁边的 `TryDivideFloor` 才是向负无穷：余数非零且两数符号不同时，向零的商再减 1。

| 被除数 | 除数 | `/` | 地板 |
| --- | --- | --- | --- |
| -7 | 2 | -3 | -4 |
| 7 | -2 | -3 | -4 |
| -7 | -2 | 3 | 3 |
| -8 | 3 | -2 | -3 |

`-8 / 3` 向零是 `-2`，地板是 `-3`。
符号相同且能整除时，两种除法重合。
只测正数的实现会在这里漏掉。

常量 `1 / 0` 是编译错误 **CS0020**，到不了运行时。
常量 `int.MinValue / -1` 是 **CS0220**，因为常量折叠发生在检查溢出的上下文里。
换成变量之后，除数 0 抛 `DivideByZeroException`；`int.MinValue / -1` 抛 `OverflowException`，即使用 `unchecked` 包住也一样。
除法指令自己会陷阱。
这两条都在 SDK 11.0.100 上核对过。
练习用参数，就是为了让这些异常真的发生。

`TryDivideFloor` 对除数 0 和 `int.MinValue / -1` 返回 `false`，`out` 写 0。
失败是调用者该准备的情况，所以用 `Try`，不把异常甩出去。
什么时候抛、什么时候返回 `false`，取决于失败是不是契约的一部分。

## checked 选择 IL

未检查的 `left + right` 发出 `add`（`0x58`）。
`checked` 里的加法发出 `add.ovf`（`0xD6`）。
示例在每次运行时读取这两个字节。
编译器还可以在旁边插入 `nop` 或临时局部变量，所以不要把整段字节序列背下来。
要认的是：溢出时一条绕回，一条抛 `OverflowException`。

[`TryAddChecked`](../../../exercises/ch01/Integers.cs)、[`TryMultiplyChecked`](../../../exercises/ch01/CheckedOps.cs)、`TrySubtractChecked`、`TryNegateChecked` 把 `add.ovf` 一类指令的失败变成 `false`，并把 `out` 设为 0。

`TryNegateChecked(int.MinValue)` 必须失败。
`int.MinValue` 的相反数是 `2147483648`，装不进 `int`。
这和表达式求值器里「不能对 `int.MinValue` 再取反」是同一条规则。

[`Sequences.Sum`](../../../exercises/ch01/Sequences.cs) 和 [`Calls.Sum`](../../../exercises/ch01/Calls.cs) 故意不检查。
`int.MaxValue + 1` 的和是 `int.MinValue`。
测试锁住绕回，防止有人「好心」加上 `checked` 却改了契约。
两种选择都诚实。
混在一个名字里就不诚实。

## 字面量 `-2147483648`

正数 `2147483648` 不是 `int`。
负数 `int.MinValue` 却是合法的 `int`，它的写法是一元负号直接加在这个数字上。
[`ExpressionEvaluator`](../../../exercises/ch01/ExpressionEvaluator.cs) 必须接受 `"-2147483648"`，拒绝 `"2147483648"`，也拒绝 `"--2147483648"`（那是对 `MinValue` 再取反）。
`"1-2147483648"` 是减法，右边那个数作为正数装不进 `int`，所以失败。
不要把减法和一元负号收成同一种「看到减号就取反」。

中间结果也算。
`"2147483647+1-1"` 的数学值是 `2147483647`，但加法已经溢出。
检查过的求值必须失败，不能偷偷用 `long` 把中间结果救回来再转回 `int`。
那是另一种语言。
这个求值器说的是 `int`。

## 和 JavaScript 比一句

Node 上 `Number.MAX_SAFE_INTEGER + 1 === Number.MAX_SAFE_INTEGER + 2` 为真。
超过 `2^53` 的整数在双精度里没有独立的表示。
C# 的 `int` 在 `2^31` 就到边，而且你能选择绕回或抛异常。
把 JavaScript 的「数字就是数字」搬过来，会既错过溢出，又错过向零截断。

## 检查点

1. `-7 / 2` 和地板除法差在哪一个方法？
2. `add` 和 `add.ovf` 谁会绕回？
3. 为什么 `TryNegateChecked(int.MinValue)` 是 `false`？
4. 为什么 `2147483647+1-1` 在检查过的求值器里不能得到 `2147483647`？

<details>
<summary>答案</summary>

1. `DivideTruncating` 是 `/`，结果 `-3`。`TryDivideFloor` 得到 `-4`。
2. `add`（`0x58`）绕回。`add.ovf`（`0xD6`）抛 `OverflowException`。
3. 相反数是 `2147483648`，不是 `int`。
4. 加法这一步已经溢出。求值器承诺的是检查过的 `int`，不是任意精度。

</details>

练习：[Integers](../../../exercises/ch01/Integers.cs)、[CheckedOps](../../../exercises/ch01/CheckedOps.cs)、星号 [ExpressionEvaluator](../../../exercises/ch01/ExpressionEvaluator.cs)。
