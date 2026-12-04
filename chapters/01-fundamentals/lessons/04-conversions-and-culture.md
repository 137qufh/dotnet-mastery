# 转换和文化

数字在内存里没有小数点，也没有千分位。
小数点和千分位是格式化时按某种文化画上去的。
当前线程的文化会在你没注意的时候参加这场绘画。
日志、协议和文件如果吃进这场绘画，换一台机器就解不开。

## 插值用的是当前文化

```csharp
$"{1.5}"
```

把 `CultureInfo.CurrentCulture` 设成 `tr-TR` 时，这个插值是 `1,5`。
示例在 `finally` 里把文化改回去，避免污染后面的断言。
不变文化下用：

```csharp
string.Create(CultureInfo.InvariantCulture, $"{1.5}")
```

结果是 `1.5`。

整数的默认 `ToString()` 通常不加千分位，所以这个坑在 `int` 上看不出来，在 `double` 和自定义格式上一出来就进了协议。
要稳定的小数点，把格式化放在 `InvariantCulture` 上，或者干脆不用浮点。

## 不要用 double 来格式化十进制

`0.1 + 0.2` 在 JavaScript 里不是 `0.3`。
Node 上 `toFixed(20)` 给出 `0.30000000000000004441`。
C# 的 `double` 是同一套 IEEE 二进制浮点。
用它来表示「123.45 元」会在某一次进位上偏。

[`FormatTenths`](../../../exercises/ch01/Text.cs) 因此只用整数。
`15` 表示 15 个十分之一，输出 `"1.5"`。
`-5` 输出 `"-0.5"`。
实现是除以 10 和取余，再拼一个点。
测试在 `tr-TR` 下仍要求点号。
范围是闭区间 `[-1000000, 1000000]`，外面抛 `ArgumentOutOfRangeException`。

星号 [`InvariantFormat.FormatScaled`](../../../exercises/ch01/InvariantFormat.cs) 把这件事做成一般形式。
`scaled` 是真实数值乘以 `10^fractionDigits` 之后的整数。
`fractionDigits` 只能是 0 到 8。

```text
FormatScaled(12345, 2, false)  => "123.45"
FormatScaled(1234567, 2, true) => "12,345.67"
FormatScaled(-5, 2, false)     => "-0.05"
FormatScaled(0, 2, true)       => "0.00"
```

分组逗号只出现在整数部分。
小数部分永远是恰好 `fractionDigits` 位，不足补 0。
`fractionDigits` 为 0 时没有小数点。
负号是 ASCII `-`，不是当前文化的负号。

`long.MinValue` 不能先取反再转正：相反数装不进 `long`。
幅度要放进 `ulong`。
`1UL << 63` 就是这个幅度。
分组之后是：

```text
-9,223,372,036,854,775,808
```

测试锁住了这一行。
用 `scaled.ToString("N")` 会走当前文化，土耳其语下小数点变成逗号，这一题就会失败。
那是题目的目的。

## 解析也要指定文化

[`TryParsePositive`](../../../exercises/ch01/Calls.cs) 使用 `NumberStyles.None` 和 `InvariantCulture`。
因此：

| 输入 | 结果 |
| --- | --- |
| `42` | 42 |
| `0` | 失败，不是正数 |
| `-1` | 失败，不允许符号 |
| `+1` | 失败 |
| ` 1` | 失败，不允许空白 |
| `1.0` | 失败 |

`NumberStyles.Integer` 会允许空白和符号。
那是另一种契约。
这里要的是「只由数字组成、并且大于 0」。
失败时 `out` 写 0。
`null` 抛 `ArgumentNullException`。

## 标识符不要用当前文化比较

`"i".ToUpper(new CultureInfo("tr-TR"))` 是 `İ`，`"I".ToLower(...)` 是 `ı`。
示例断言了这两个结果。
用当前文化比较配置名、标签、文件键，会在一台土耳其语机器上把不相等的字符串判成相等，或相反。

标签和标题用 `StringComparison.Ordinal`：按码元，区分大小写，不查文化表。
`A` 和 `a` 是两个标签。
配置名用 `OrdinalIgnoreCase`，因为 `Debug` 和 `DEBUG` 应当是同一个配置，而且这个比较不走土耳其语的点。
`OrdinalIgnoreCase` 不是 `CurrentCultureIgnoreCase` 的更快版本。
它是另一张表。

`string.Equals` 不传比较方式的旧重载使用当前文化。
新代码传 `StringComparison`。
分析器会催你。
这不是风格，是结果会变。

## 检查点

1. 为什么 `FormatTenths` 不用 `double`？
2. `FormatScaled(-5, 2, false)` 为什么是 `-0.05` 而不是 `-.05`？
3. `NumberStyles.None` 拒绝了 `+1` 的哪一部分？
4. 土耳其语的 `i` 说明 `OrdinalIgnoreCase` 和当前文化忽略大小写不是一回事。哪一边应该用于配置名？

<details>
<summary>答案</summary>

1. 二进制浮点不能精确表示很多十进制小数，而且默认格式化走当前文化。
2. 整数部分仍然要印出来。`-5` 个百分之一是负的零点零五，整数部分是 0。
3. 前导正号。`None` 只接受数字。
4. 配置名用 `OrdinalIgnoreCase`。它不把 `i` 和 `İ` 折成同一类。

</details>

练习：[Text.FormatTenths](../../../exercises/ch01/Text.cs)、[Calls.TryParsePositive](../../../exercises/ch01/Calls.cs)、星号 [InvariantFormat](../../../exercises/ch01/InvariantFormat.cs)。
