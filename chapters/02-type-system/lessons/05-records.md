# 记录：相等、with、解构

类默认按引用相等。
两个 `new` 出来的对象，字段就算一样，`==` 通常也是假的，除非你自己写。
记录把「按值比较公开状态」变成默认。
这适合没有身份、只有数据的类型：金额、坐标、一次校验的结果。

## 类记录和结构记录

```csharp
sealed record DemoPoint(int X, int Y);
```

两个 `new DemoPoint(1, 2)` 用 `==` 比较为真，`ReferenceEquals` 为假。
示例断言了这一点。
它们是两个对象，内容被当成相等。

`record struct` 是值类型的同一套约定。
赋值仍然复制字段。
相等比较字段，不比较「是不是同一块栈空间」。
结构记录不会被共享，除非你把它装箱。

## with 是复制再改一个字段

```csharp
var moved = point with { Y = 9 };
```

`point.Y` 仍是原来的值。
`moved` 是一份新记录。
示例断言原对象的 `Y` 不变。
`with` 不是可变 setter。
对类记录，它调用复制构造函数再改初始化器。
对结构记录，它复制值再改字段。

[`Money.Add`](../../../exercises/ch02/Money.cs) 在货币相同的时候返回 `new Money(总和, 货币)`。
货币按序数比较，构造时 Trim。
`100` 分的 `CNY` 加上 `50` 得到 `150`，并且和另一份 `new Money(150, "CNY")` 相等。
不同货币抛 `ArgumentException`。
相加使用 `checked`，`int.MaxValue` 再加 1 抛 `OverflowException`。
空货币在构造时就被拒绝，记录不会带着空白货币存在。

## 解构

位置记录会生成 `Deconstruct`。
示例里的 `DemoPoint(int X, int Y)` 可以写成 `var (x, y) = point`。
这只是把属性读出来。
`Money` 不是位置记录。
它的构造函数是手写的，编译器没有生成 `Deconstruct`。
对它写 `var (cents, currency) = money` 是 **CS8129**。
要读字段，就读 `Cents` 和 `Currency`。

## 数组字段会破坏「按值相等」

记录比较的是字段。
如果字段是数组，比较的是数组引用，不是元素。
两个内容相同的数组仍然不相等。
所以锻坊的接受结果 [`AcceptedEntry`](../../../exercises/ch02/EntryRules.cs) 保存标题和标签个数，不把 `string[]` 放进记录。
标签内容的校验在 `Decide` 里做完。
相等只需要回答「是不是同一次接受」。

## Money 为什么不用位置记录一行写完

位置记录会生成构造函数和相等。
`Money` 还要 Trim 货币、拒绝空白、在相加时检查货币和溢出。
生成的构造函数做不到这些，所以构造函数是手写的。
相等仍然是记录生成的：比较 `Cents` 和 `Currency`。
`new Money(100, " CNY ")` 和 `new Money(100, "CNY")` 相等，因为空白在构造时已经被去掉。
`Add` 在货币不同时抛 `ArgumentException`，不返回一个「货币为空」的第三态。
相加使用 `checked`。
`int.MaxValue` 分再加 1 分抛 `OverflowException`。

`money with { }` 能复制一份。
`money with { Cents = 1 }` 不能编译，错误是 **CS0200**，属性是只读的。
`Money` 的属性只有 getter，没有 `init`。
改变金额的唯一办法是 `Add` 或再 `new` 一次。
这是故意的。
金额不是一个可以随便改其中一个字段的袋子。
位置记录上的 `with` 才能改对应的 `init` 属性，而且改的是副本。
示例里的 `DemoPoint` 就是这样：`with { Y = 9 }` 之后，原对象的 `Y` 仍是 2。
两个 `new DemoPoint(1, 2)` 用 `==` 比较为真，`ReferenceEquals` 为假。
示例把这两件事和 `with` 放在同一次运行里。

## 检查点

1. 两个内容相同的类记录，`==` 和 `ReferenceEquals` 各是什么？
2. `with` 会不会改原对象？
3. 为什么不要把数组放进需要按值相等的记录？
4. `Money` 的货币比较用哪一种 `StringComparison`？

<details>
<summary>答案</summary>

1. `==` 为真，`ReferenceEquals` 为假。相等看内容，身份仍然是两个对象。
2. 不会。`with` 产生新值，原记录保持原样。
3. 数组的默认相等是引用相等。内容一样的两份数组会被当成不同。
4. `Ordinal`。货币代码是标识，不是文化相关的文字。

</details>

练习：[Money](../../../exercises/ch02/Money.cs)。
