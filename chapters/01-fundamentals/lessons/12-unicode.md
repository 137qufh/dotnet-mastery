# Rune 和字素

`string` 的 `Length` 数的是 UTF-16 码元，也就是 `char` 的个数。
一个用户看到的「字」可能是一个码元、一对代理项、一个基字加组合标记，或者一串用零宽连接符粘起来的 emoji。
星号练习 [`UnicodeText`](../../../exercises/ch01/UnicodeText.cs) 把这三层分开计数，并按最外层反转。

## 三层

| 文本 | Length | Rune | 字素 | 原因 |
| --- | --- | --- | --- | --- |
| `你好` | 2 | 2 | 2 | 两个基本平面标量，各占一个 `char` |
| U+1F600 | 2 | 1 | 1 | 一个增补平面标量，一对代理项 |
| `e` + U+0301 | 2 | 2 | 1 | 两个标量，显示成一个字 |
| 点赞 + 肤色 | 4 | 2 | 1 | 两个标量组成一个扩展字素 |
| 家庭 ZWJ 序列 | 11 | 7 | 1 | 四个 emoji 用三个 ZWJ 粘成一个 |

这些数字来自 SDK 11.0.100 上的 `EnumerateRunes` 和 `StringInfo.GetTextElementEnumerator`，并写进了示例和测试。
家庭序列的码点是男人、ZWJ、女人、ZWJ、女孩、ZWJ、男孩。
不要用「我屏幕上看到一个图标」来代替计数。
屏幕上的字体可能把序列画成一个图，也可能画成几个。
计数以 Unicode 的文本元素为准。

## Rune

`foreach (Rune rune in text.EnumerateRunes())` 按 Unicode 标量遍历。
一对高低代理算一个 `Rune`。
落单的代理不会和旁边的字符合并。
第 1 章早先的 `CountScalarValues` 用手工判断高低代理，得到的是同一种计数。
`Rune` 把边界情况收进了库。
新代码用 `Rune`。
手工循环留在那里，是为了让你看见库在数什么。

## 字素

`StringInfo.GetTextElementEnumerator` 走的是扩展字素簇。
组合用重音、肤色修饰、ZWJ 序列各算一个元素。
`CountGraphemes` 就是这些元素的个数。

`ReverseGraphemes` 反转的是元素，不是 `char`。
`"a" + 肤色点赞 + "b"` 反转之后，点赞仍是一个整体，位于中间。
如果按 `char` 反转，代理项和修饰符会被拆开，结果是无效的 UTF-16 或者另一个完全不同的序列。
测试把家庭序列放在末尾再反转，要求整个序列仍然粘在一起出现在开头。

实现可以先把元素收进数组，再倒序追加到 `StringBuilder`。
不要为了反转去调用 LINQ。
本章的解答不允许那些方法链，自检会看。

## 落单代理不要放进 InlineData

测试宿主会把 `[InlineData]` 的字符串重新编码。
落单的高代理过不了这一趟，期望为 1 的计数会变成别的长度。
这是在本机上看到的失败，不是 `char` 的定义变了。
字素和 emoji 在测试里用 `\U` 转义或 `char.ConvertFromUtf32` 构造。

## 把家庭序列数完

码点依次是：

1. U+1F468 男人，增补平面，2 个 `char`，1 个 Rune。
2. U+200D ZWJ，1 个 `char`，1 个 Rune。
3. U+1F469 女人，2 个 `char`，1 个 Rune。
4. U+200D。
5. U+1F467 女孩，2 个 `char`，1 个 Rune。
6. U+200D。
7. U+1F466 男孩，2 个 `char`，1 个 Rune。

`char` 合计 2+1+2+1+2+1+2 = 11。
Rune 合计 7。
`StringInfo` 把整段当成 1 个字素。
这三个数都在测试里。
少算一个 ZWJ，Rune 数会变成 6，测试失败。

反转 `"家庭" + "x"` 时期望是 `"x" + "家庭"`。
实现若先把字符串转成 `char` 数组再 `Array.Reverse`，男人的高低代理会被拆到序列两端，结果既不等于期望，也不再是合法的那个字素。
先用 `GetTextElement` 收集，再倒序 `Append`。

肤色点赞是 U+1F44D 加 U+1F3FD：4 个 `char`，2 个 Rune，1 个字素。
`"a" + 点赞 + "b"` 反转后是 `"b" + 点赞 + "a"`。
点赞两个 Rune 的相对顺序不能变。

## 检查点

1. 为什么 emoji 的 `Length` 是 2，Rune 数是 1？
2. `e` + 组合重音的 Rune 数和字素数为什么不同？
3. 按 `char` 反转肤色点赞会破坏什么？
4. 为什么家庭序列的测试不用「一个看起来像家庭的字符」这种描述？

<details>
<summary>答案</summary>

1. 它在增补平面，UTF-16 用两个码元表示一个标量。
2. 两个标量，一个字素。组合标记不单独显示。
3. 高低代理和肤色修饰符的顺序。结果不再是一个字素。
4. 字体怎么画不稳定。稳定的是码点序列和 `StringInfo` 的切分。

</details>

练习：星号 [UnicodeText](../../../exercises/ch01/UnicodeText.cs)。
## 空字符串和 null

`CountRunes("")` 和 `CountGraphemes("")` 都是 0。
`ReverseGraphemes("")` 是空字符串，不是 null。
`null` 三种方法都抛 `ArgumentNullException`。
空文本是合法输入，没有元素可数。
null 是调用者没有给文本。
这和 `JoinNonEmpty` 把「没有可见部分」表示成空字符串是同一条纪律。
