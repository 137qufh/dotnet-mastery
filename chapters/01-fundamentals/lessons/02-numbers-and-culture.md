# 整数、溢出、文化

## 除法向零截断

对 `int`，`/` 向零截断，不是向负无穷取整。`-7 / 2` 是 `-3`，不是 `-4`。余数的符号跟被除数走：`-7 % 2` 是 `-1`。示例 [`FundamentalsDemo`](../examples/FundamentalsDemo/Program.cs) 把这两条断言死了。

两个**常量**相除，编译器在编译期就算。`1 / 0` 是 **CS0020**，到不了运行时。`int.MinValue / -1` 作为常量表达式是 **CS0220**，因为常量折叠发生在检查溢出的上下文里。换成变量之后，除数是 0 会在运行时抛 `DivideByZeroException`；`int.MinValue / -1` 会抛 `OverflowException`，即使用 `unchecked` 包住也一样。这两条都在 SDK 11.0.100 上核对过。除法指令自己会陷阱，不是你的 `if` 多虑了。

练习 [`DivideTruncating`](../../../exercises/ch01/Integers.cs) 就是这个运算符。不要「修正」成向负无穷，那是旁边的 `TryDivideFloor`。

地板除法：余数非零且两数符号不同时，向零的商还要再减 1。`-7 / 2` 的地板是 `-4`，`7 / -2` 的地板也是 `-4`，`-8 / 3` 的地板是 `-3`。除数为 0，或 `int.MinValue / -1`，`Try` 方法返回 `false` 并把 `out` 写成 0，不把异常甩给调用者。什么时候抛、什么时候用 `Try`，取决于失败是不是调用者该准备的正常情况。除以用户输入的 0 很常见，所以这里用 `Try`。

## checked

默认上下文是不检查溢出的。`int.MaxValue + 1` 会绕回 `int.MinValue`。`checked { }` 里同样的加法抛 `OverflowException`。[`Sum`](../../../exercises/ch01/Sequences.cs) 选择绕回，并且测试锁住 `MaxValue + 1` 的结果，避免有人「好心」加了 `checked` 却改了契约。[`TryAddChecked`](../../../exercises/ch01/Integers.cs) 选择报告失败。两种都诚实，混在一个方法里就不诚实。

## 文化区不是格式化的背景噪音

`$"{1.5}"` 使用**当前文化**。把 `CurrentCulture` 设成 `tr-TR` 时，这个插值是 `1,5`，不是 `1.5`。示例在 `finally` 里把文化改回去，避免影响后面的断言。

整数的默认 `ToString()` 通常不加千分位，所以这个坑在 `int` 上不显眼，在 `double` 和自定义格式上一显眼就进了日志和协议。要稳定的小数点，把格式化放在 `CultureInfo.InvariantCulture` 上，或者干脆不用浮点。`FormatTenths` 用整数除法和余数拼出 `"1.5"`、`"-0.5"`，测试在土耳其语文化下仍要求点号。范围是闭区间 `[-1000000, 1000000]`，外面抛 `ArgumentOutOfRangeException`。

土耳其语还有另一条：`"i".ToUpper(tr-TR)` 是 `İ`（带点的大写），`"I".ToLower(tr-TR)` 是 `ı`。用当前文化做标识符、配置名、标签的大小写，会在一台土耳其语机器上翻车。配置名那一题用的是 `StringComparison.OrdinalIgnoreCase`。标签和标题用 `Ordinal`，区分大小写，也不走文化表。

`string.Equals`、`StartsWith` 这些重载里，不传比较方式的旧重载会使用当前文化。新代码传 `StringComparison`。分析器会催你。这不是风格，是结果会变。
