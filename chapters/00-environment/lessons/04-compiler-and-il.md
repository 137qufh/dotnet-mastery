# 编译器发出的是 IL，不是机器码

`dotnet build` 成功只说明 C# 编译器接受了你的程序，并写出了中间语言（IL）。
CPU 还没看见这些指令。
运行时里的 JIT 以后会把热方法编译成本机代码，而且可能分阶段做（tiering）。
那是运行时那一章的内容。
现在要建立的模型是：你读到的 C# 和进程执行的指令之间，至少还隔着 IL。

第 1 章的示例 [`FundamentalsDemo`](../../01-fundamentals/examples/FundamentalsDemo/Program.cs) 用反射读自己的方法体，锁住下面这些字节。
示例退出码不是 0，就说明编译器的输出和课文不一致。

## 两条加法

对这两个方法反汇编（SDK 11.0.100，Release 同样成立，因为这里没有依赖优化把 `add` 换成别的）：

```csharp
static int AddUnchecked(int left, int right) => left + right;

static int AddChecked(int left, int right)
{
    checked { return left + right; }
}
```

未检查的方法体是：

```text
ldarg.0
ldarg.1
add
ret
```

字节是 `02 03 58 2A`。
`0x58` 是 `add`。
它会绕回，不抛异常。

检查过的方法体里出现 `0xD6`，也就是 `add.ovf`。
溢出时这条指令抛 `OverflowException`，而不是绕回。
`checked` 不是一个运行时开关，它选择编译器发出哪条 IL。
默认上下文是不检查的。
编译命令行上能看到 `/checked-`。
常量表达式是例外：编译器在编译期用检查过的算术折叠常量，所以常量 `int.MinValue / -1` 会得到 **CS0220**，根本到不了 IL。

这就是「同一行 `+`，两种程序」的原因。
第 1 章的 `TryAddChecked` 把 `add.ovf` 的失败变成 `false`。
`Sequences.Sum` 故意留下会绕回的 `add`，测试锁住 `int.MaxValue + 1` 的结果。

## 字符串字面量是 ldstr

```csharp
static string LoadLiteral() => "hello-intern";
```

方法体以 `0x72` 开头，这是 `ldstr`：把一个元数据标记压到栈上，那个标记指向程序集里的用户字符串堆。
它不是在每次调用时 `new` 一个由字符数组组成的对象。
字面量和编译期就能拼起来的 `"hello-" + "intern"` 因此可以是同一个实例。
`string.Concat` 在运行时拼接则是另一个对象。
第 1 章把引用相等和值相等分开测。

## ref 不是「传对象」

`in int` 的读取是 `ldarg.0` 然后 `ldind.i4`（`0x4A`）：参数是地址，再按 4 字节间接读取。
`ref int` 的自增是间接读、加一、`stind.i4`（`0x54`）间接写回。
按值传递的 `int` 不会出现 `ldind`，栈上就是那个数的副本。
第 1 章的 `Swap` 必须用 `ref`，否则你交换的是副本，调用者的变量不动。

## throw 和 rethrow 是两条指令

`throw;` 的方法体里有双字节指令 `FE 1A`，即 `rethrow`。
它把当前异常原样继续抛出。
`throw ex;` 再发一次 `throw`（`0x7A`），异常对象被重新抛出，栈跟踪从这一行算起。
分析器 CA2200 报的就是后者。
示例为了让你看见帧被丢掉，在那一行关掉了警告，并且给方法加上 `NoInlining`，否则 Release 可能把方法内联掉，两边都看不见 `Inner`。

这些字节不是要背的 opcodes 表。
要记住的是：C# 里看起来一样的符号，IL 可以不同；IL 不同，运行时的失败方式就不同。
后面讲 JIT、AOT 和裁剪时，裁掉的是这些 IL，不是你的 `.cs` 文件。

## 和别的语言比一句

Python 和 JavaScript 没有这一层你能稳定反汇编的、由 `checked` 选择的整数指令。
JavaScript 的数字是 IEEE 双精度，`Number.MAX_SAFE_INTEGER + 1` 和 `+ 2` 在 Node 上会比较为真，整数溢出这个概念本身不存在。
C# 的 `int` 是 32 位二进制补码，绕回还是抛异常由 IL 决定。
这是类型选择，不是「C# 更严格」的口号。

## 从一行 C# 走到字节

以 `left + right` 为例，未检查时编译器做的事可以压成四步：

1. `ldarg.0` 把第一个参数压栈。静态方法的参数从 0 开始，没有隐藏的 `this`。
2. `ldarg.1` 把第二个参数压栈。
3. `add`（`0x58`）弹出两个 int，压入和。溢出时按二进制补码绕回。
4. `ret`（`0x2A`）把栈顶当作返回值。

`checked` 把第 3 步换成 `add.ovf`（`0xD6`）。
前后的取参数和返回不变。
你在源码里多写的是一个上下文，不是一次运行时查询。

`in int` 则不是把 int 压栈。
它压的是地址，再用 `ldind.i4` 读出 4 个字节。
编译器拒绝你对 `in` 参数赋值，所以不会发出 `stind.i4`。
`ref` 自增会发出间接写。
按值传递的 `int` 没有这些间接指令。
第 1 章的 `Swap` 如果漏了 `ref`，IL 里交换的是副本，调用者的变量保持原样，测试会失败。

这些字节由 [`FundamentalsDemo`](../../01-fundamentals/examples/FundamentalsDemo/Program.cs) 在每次运行时重新读取。
课文不把某一次反汇编贴成永远正确的完整方法体，因为编译器可以在 `add.ovf` 前后插入 `nop` 或临时局部变量。
锁住的是操作码还在。

## 检查点

1. `checked` 改变的是哪一步？
2. 为什么常量 `1 / 0` 到不了 `DivideByZeroException`？
3. `throw;` 和 `throw ex;` 在 IL 上差在哪条指令？
4. `ldstr` 说明字面量字符串的什么？

<details>
<summary>答案</summary>

1. 编译器发出 `add` 还是 `add.ovf`。不是运行时临时打开一个全局开关。
2. 常量在编译期被折叠。除以常量 0 是 CS0020。`int.MinValue / -1` 作为常量是 CS0220。
3. `throw;` 发出 `rethrow`（`FE 1A`）。`throw ex;` 再发一次 `throw`。
4. 字面量来自元数据里的字符串堆，编译期拼好的常量可以和另一个字面量是同一实例。运行时 `Concat` 则不是。

</details>

对应练习在第 1 章：[CheckedOps](../../../exercises/ch01/CheckedOps.cs)、[Calls.Swap](../../../exercises/ch01/Calls.cs)。
第 0 章先把「构建产物不是源码」这件事放稳。
