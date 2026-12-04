# 字符串：不可变、相等、驻留

`string` 是 UTF-16 码元的序列，并且不可变。
你以为的「改字符串」都是在制造新对象。
相等有两种：`==` 比较内容，`ReferenceEquals` 比较是不是同一个对象。
驻留（intern）让某些内容相同的字符串变成同一个对象。
这三句话要分开，否则你会用 `==` 去证明「没有分配」，或者用 `ReferenceEquals` 去证明「内容不同」。

## 别名不会跟着变

```csharp
string original = "a";
string alias = original;
original += "b";
```

`alias` 仍是 `"a"`。
`+=` 产生新字符串。
示例断言了 `alias` 不变，并且两个变量不再是同一引用。
循环里反复 `+=` 会按结果长度一次次复制。
`StringBuilder` 把追加摊到一块缓冲上，下一课讲。
本章不报一个没有测量过的倍数。

## == 比的是内容

```csharp
string literal = "hello-intern";
string made = string.Concat("hello-", "intern");
bool sameText = literal == made;                 // true
bool sameObject = object.ReferenceEquals(literal, made); // false
```

示例把这两条都断言了。
C# 的 `string` 重载了 `==`。
Java 的 `String` 用 `==` 比较的是引用，内容要走 `equals`。
把 Java 的习惯带进 C#，你会以为内容不同。
把 C# 的习惯带进 Java，你会把两个不同对象看成同一个。

## 驻留不是「所有相同内容都是一个对象」

两个相同的字面量是同一引用。
编译期就能拼起来的 `"hello-" + "intern"` 也和字面量 `"hello-intern"` 是同一引用。
IL 里字面量是 `ldstr`，指向程序集的用户字符串堆。

`string.Concat` 在运行时做出的对象不是那个字面量。
但是 `string.IsInterned(made)` 仍然非 null，而且返回的是字面量那个对象，不是 `made`。
池里已经有相等的内容，查找就找到它。
`made` 自己并没有被放进池。

```csharp
object.ReferenceEquals(string.IsInterned(made), literal)  // true
object.ReferenceEquals(string.IsInterned(made), made)     // false
```

全新的内容则不在池里。
`string.Concat("zz-", 某个 Guid)` 的 `IsInterned` 是 null。
示例断言了这一点。
`string.Intern` 才会把你这个实例放进池，并返回池中的引用。
之后它才和字面量是同一个对象。

不要用 `IsInterned != null` 来证明「这次拼接没有分配」。
它只证明池里有相等的内容。

## 计数先停在码元

`"你好".Length` 是 2。
一个增补平面的 emoji，`Length` 是 2，因为它用一对代理项。
`e` 加上组合用重音，`Length` 也是 2，但那是两个标量。
`Length` 既不是「用户看到的字数」，也不总是标量数。
Rune 和字素在 [Unicode](12-unicode.md)。
这里先记住：把 `Length` 当成字符数，会在 emoji 上切坏字符串。

[`CountOrdinal`](../../../exercises/ch01/TextMore.cs) 按码元做不重叠计数。
`"aaa"` 里的 `"aa"` 算 1 次，不是 2 次。
空针抛 `ArgumentException`。
重叠计数是另一种算法，本章不把它藏进默认行为。

## 检查点

1. `+=` 之后，原来的别名为什么不变？
2. `==` 为真能否说明没有新对象？
3. `IsInterned` 返回的引用可能不是你传进去的那个。这证明了什么，没证明什么？
4. `Length` 在 emoji 上为什么不可靠？

<details>
<summary>答案</summary>

1. 字符串不可变。`+=` 把新对象赋回变量，旧对象还在，别名仍指向旧对象。
2. 不能。`Concat` 的结果和字面量内容相等，但是另一个对象。
3. 证明池里已有相等内容。没证明这次调用返回的就是池中对象。
4. 一个标量可以占两个 `char`。按 `Length` 切开会把代理项拆开。

</details>

练习：[TextMore.CountOrdinal](../../../exercises/ch01/TextMore.cs)。
## 三行同时成立

设 `literal` 为 `"hello-intern"`，`made` 为 `string.Concat("hello-", "intern")`。

1. `literal == made` 为真，因为 `==` 比较码元序列。
2. `ReferenceEquals(literal, made)` 为假，因为 `Concat` 分配了新对象。
3. `ReferenceEquals(string.IsInterned(made), literal)` 为真，而 `ReferenceEquals(string.IsInterned(made), made)` 为假。
池里命中的是字面量，不是这次拼接的结果。
`string.Concat("zz-", Guid)` 的 `IsInterned` 为 null。
池里没有这份新内容。
示例把这三步都断言了。
