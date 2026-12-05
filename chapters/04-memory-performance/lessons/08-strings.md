# 字符串、驻留和插值处理器

字符串是不可变的堆对象。
拼接、`Substring`、默认的 `$"..."` 都会分配新对象。
热路径上要避免的不是「用了字符串」这一件事，而是循环里的每一次都新做一份。
边界上分配一次，把结果留住，这是合理的。

## 驻留

字面量 `"hello"` 在程序集里，加载后进驻留池。
同一个字面量在各处是同一个引用。
`new string("hello".ToCharArray())` 内容相同，引用不同。
一次 Release 运行：

```text
intern-before=False
intern-after=True
```

`ReferenceEquals(a, "hello")` 在 `string.Intern(a)` 之前是 `false`。
`Intern` 返回池里的那一份，之后是 `true`。
`Intern` 会把字符串留到进程结束。
拿用户输入去 `Intern`，就是把不受你控制的数据钉在池里，池只增不减。
只对编译期就有的、集合很小的标记这样做，或者根本依赖字面量本身已经驻留这一事实。
比较内容用 `StringComparison.Ordinal`，不要用 `ReferenceEquals` 判断两个运行时拼出来的字符串「是不是同一个」。

空字符串是驻留的。
这就是 [代](02-generations.md) 那一课不用长度 0 当 0 代样本的原因。

## string.Create 和默认插值

`string.Create` 按最终长度分配一次，然后往这块内存里写。
它避免的是 `a + b + c` 那种中间字符串，不是「零分配」。
一次运行里，`string.Create(CultureInfo.InvariantCulture, $"n={7}")` 得到 `n=7`，并且这次分配发生了。
默认插值 `$"v={42}"` 在预热之后测到：

```text
direct=v=42
interp-bytes=32
```

32 字节是这一次小字符串的对象，不是一个可以写进测试的永恒常数。
字符串对象的大小随长度变。
测试只断言默认插值的分配差 `> 0`。
示例也只断言这一点。
把 32 抄进 `Assert.Equal`，下一个运行时的对象头一对齐就会红。

文化很重要。
`ToString()` 默认使用当前文化。
小数点和日期格式会随机器变。
[`TextFormat.Pair`](../../../exercises/ch04/TextFormat.cs) 用不变文化的 `string.Create` 写出 `left:right`。
`int.MaxValue` 和 `int.MinValue` 必须按不变文化出现，不能出现组分隔符。

## 自定义 InterpolatedStringHandler

`$"..."` 可以不经过 `string`。
参数类型是一个带 `[InterpolatedStringHandler]` 的 `ref struct` 时，编译器把字面量片段和插值孔分别交给 `AppendLiteral` 和 `AppendFormatted`。
处理器自己决定写到哪。
一个把字符写进自备数组的处理器，一次运行的结果是：

```text
handler=v=42
appends=2
```

`AppendLiteral("v=")` 一次，`AppendFormatted(42)` 一次。
最终字符串只在你显式要它的时候才分配。
如果调用方要的是写入已有缓冲区，处理器可以一直不分配那份字符串。

这是编译器的重写，不是运行时的魔术。
处理器是 `ref struct`，所以它遵守 [span](05-span.md) 的逃逸规则，不能放进异步状态机。
构造函数的 `literalLength` 和 `formattedCount` 是编译器统计的，用来让你一次租够缓冲区。
写错 `AppendFormatted` 的类型，那个孔会退回 `ToString()`，分配就回来了。
对 `int` 提供 `AppendFormatted(int)`，内部用 `TryFormat`。

## TryFormat

值类型实现 `ISpanFormattable`。
`TryFormat` 把字符写进你给的 span，空间不够就返回 `false`。
一次运行：

```text
tryformat-bytes=0
tryformat=42 ok=True
```

[`TextFormat.TryWritePair`](../../../exercises/ch04/TextFormat.cs) 把两个整数和一个冒号写进调用方的缓冲区。
写得下就返回 `true` 和写入的字符数。
写不下返回 `false`，并且把写入数设为 0，不留下半行。
只放得下一个冒号的缓冲区必须失败。
这是零分配的那条路径。
示例断言它的分配差是 0，同时断言 `Pair` 的分配差大于 0。

选择很具体。
要一份可以放进字典、活过方法的字符串，用 `Pair` 或 `string.Create`，接受一次分配。
要在循环里写每一行，用 `TryWritePair` 或解析器自己的 span，不要在循环里插值。

## 常见错误

- 对用户输入调用 `string.Intern`。池不会缩小，这是内存泄漏的一种。
- 用 `ReferenceEquals` 比较两个 `Substring` 或两个插值结果。内容相同也不必是同一个对象。`intern-before=False` 就是内容相同、引用不同。
- 把某一次测到的 32 字节写死成插值的合同。长度一变，对象大小就变。合同是「默认插值会分配」。
- 在循环里 `$"{title}:{minutes}"`。每一次都是新字符串。行数上来就是 [切片那一课](05-span.md) 的 32000 字节这个量级，而且更差。
- 自定义处理器里对整数调用 `ToString()`。孔应该 `TryFormat` 进已有缓冲区。
- `TryFormat` 失败时仍报告一个非 0 的写入长度。调用方会把半行当成数据。

## 可运行的例子

驻留、默认插值和处理器的四行输出来自一次 Release 程序：`new string(char[])`、`string.Intern`、插值 `v={42}`，以及带两个 `Append` 方法的 `ref struct`。
仓库里的 [`TextFormat`](../../../exercises/ch04/TextFormat.cs) 把「分配一次」和「写进已有缓冲区」分成两个方法。
示例打印的是稳定的那一半：插值分配大于 0，`TryFormat` 的分配差是 0。
不要在示例里断言 32。

## 检查点

1. 为什么 `Intern` 之前 `ReferenceEquals` 是 `false`，之后是 `true`？
2. `string.Create` 省掉的是哪一种分配，哪一种还在？
3. 为什么测试不断言插值恰好 32 字节？
4. 自定义处理器的 `appends=2` 对应哪两次调用？
5. `TryWritePair` 在空间不够时，写入数为什么必须是 0？

<details>
<summary>答案</summary>

1. `new string(char[])` 是新对象。`Intern` 返回驻留池里的字面量，和 `"hello"` 是同一个引用。
2. 它省掉中间字符串，最终那一份仍然要分配。测到的 `create=n=7` 是结果，不是零分配。
3. 32 是这一次、这个长度、这个运行时的对象大小。合同是默认插值会分配，`TryFormat` 不会。
4. `AppendLiteral("v=")` 和 `AppendFormatted(42)`。编译器把插值拆成这两次，而不是先做一份字符串再解析。
5. 失败必须像没写过。非 0 会让调用方把不完整的内容当成一行。

</details>
