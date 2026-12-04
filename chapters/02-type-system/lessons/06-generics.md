# 泛型、约束、变体

泛型把类型参数留到使用时再填。
约束告诉编译器这个参数至少能做什么。
变体告诉编译器，已经构造好的泛型类型可以朝哪个方向替换。

## 约束是能力，不是继承

```csharp
public static T MaxOf<T>(T left, T right)
    where T : IComparable<T>
```

`CompareTo` 能用，是因为约束。
没有约束，`T` 上只能做 `object` 能做的事。
`MaxOf("a", "b")` 是 `b`。
`MaxOf(3, 1)` 是 3。
`null` 作为引用类型的实参抛 `ArgumentNullException`。
值类型没有 null，这条路径只对类存在。

约束不是运行时检查。
不合约束的调用在编译期就被拒绝。

## 协变和逆变

`IEnumerable<out T>` 是协变的。
`IEnumerable<string>` 可以当成 `IEnumerable<object>`，因为你只会把元素读出来当 `object`。
[`Generics.AsObjects`](../../../exercises/ch02/Generics.cs) 直接返回原来的序列，不复制。
测试读到的第一个元素仍是 `a`。

`IComparer<in T>` 是逆变的。
能比较任意 `object` 的比较器，也能比较 `string`，因为字符串是对象。
方向不能反：`IEnumerable<object>` 不能当成 `IEnumerable<string>`，否则你可能读到一个不是字符串的元素。
`IComparer<string>` 也不能当成 `IComparer<object>`，否则有人会拿一个整数来比较。

数组的协变是早期的漏洞，第 1 章已经见过 `ArrayTypeMismatchException`。
泛型接口把方向写在 `in` 和 `out` 上，写入被禁止的那一侧就不会在运行时才爆炸。

## 再谈一次具体化

`NumberStats.Sum<int>` 和 `Sum<double>` 是不同的实例化。
`int` 版本的加法就是 `int` 加法，不是把每个元素装进 `object`。
这是 .NET 泛型保留类型参数的直接后果。
Java 的 `List<Integer>` 在运行时只是 `List`，元素是装箱的整数。
不要用那份经验预测这里的分配。

## 写得出来和写得对

`MaxOf` 在 `CompareTo` 大于等于 0 时返回左边。
相等时返回左边，这是稳定的选择，测试不依赖相等时返回哪一边，但两边都必须是合法的较大值。
`null` 不能拿去 `CompareTo`。
引用类型的实参先检查，抛 `ArgumentNullException`。
值类型没有 null，`MaxOf(3, 1)` 不会走那条分支。

`AsObjects` 返回原来的 `IEnumerable<string>`。
协变转换不复制元素。
测试读到的第一个元素仍是 `a`。
如果实现改成 `new object[] { ... }`，结果碰巧对，但不再是「同一次序列」。
题目要的是转换，不是拷贝。

`AsStringComparer` 用 `Comparer<string>.Create` 把比较转发给 `IComparer<object>`。
直接 `return comparer` 也能编译，因为 `IComparer<in T>` 允许把 `IComparer<object>` 当成 `IComparer<string>`。
包装一层是为了让返回值的比较方法签名就是字符串，调用点不必再想变体方向。
`Comparer<object>.Default` 认为 `"a"` 小于 `"b"`，测试只断言结果小于 0。

不能编译的方向：

```csharp
IEnumerable<string> texts = new object[] { "a" }; // 非法
IComparer<object> any = Comparer<string>.Default;  // 非法
```

第一行会在读取时遇到非字符串。
第二行会有人拿一个整数去调用字符串比较器。
变体注解把这两类错误留在编译期。
数组没有这份注解。
第 1 章的 `string[]` 赋给 `object[]` 能编译，写入整数时抛 `ArrayTypeMismatchException`。
泛型集合没有这条运行时检查，因为类型参数在运行时还在。
`List<string>` 的 `Add` 只接受字符串。
编译器在调用点就拒绝整数。
`NumberStats.Sum<int>` 和 `Sum<double>` 是两次实例化。
`int` 版本的 `+` 就是 `int` 加法。
元素不会为了进入方法而被装箱。
装箱只发生在你把值转成接口或 `object` 的时候。

## 检查点

1. 没有 `IComparable<T>` 约束时，`MaxOf` 为什么不能调用 `CompareTo`？
2. 为什么 `IEnumerable<string>` 可以传给要 `IEnumerable<object>` 的方法？
3. 为什么方向不能反过来？
4. `Sum<int>` 的元素会不会为了放进泛型方法而被装箱？

<details>
<summary>答案</summary>

1. 编译器只知道 `T` 是某种类型，不知道它有 `CompareTo`。约束把这个能力写进签名。
2. `IEnumerable<out T>` 只产出 `T`。把字符串当成 `object` 读出来是安全的。
3. 反过来会让你从一个对象序列里取出一个不一定是字符串的元素，或者拿非字符串去调用字符串比较器。
4. 不会。`T` 就是 `int`，加法是值类型运算。装箱发生在你把它转成接口或 `object` 的时候。

</details>

练习：[Generics](../../../exercises/ch02/Generics.cs)、[NumberStats](../../../exercises/ch02/NumberStats.cs)。
