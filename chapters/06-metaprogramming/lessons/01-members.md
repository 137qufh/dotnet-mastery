# Type、MemberInfo 和 BindingFlags

`Type` 是运行时的类型对象。`MemberInfo` 是它上面的一个成员：方法、属性、字段、构造函数。
你拿到的不是源码里的名字，是已经加载的程序集里的元数据。
名字写错、重载对不上、标志位漏了，都要到调用时才失败。
这一节结束时，你应该能说出一次查找看见了哪些成员，以及为什么看不见。

## 标志位是过滤器，不是建议

`Type.GetMethods` 和 `GetMethod` 的结果由 `BindingFlags` 决定。
不传标志时，公共实例方法的查找还有一套默认值，它包含继承来的方法。
[`Members.DeclaredPublicInstanceMethods`](../../../exercises/ch06/Members.cs) 显式使用 `Public | Instance | DeclaredOnly`。
`DeclaredOnly` 去掉基类的方法。
`IsSpecialName` 再去掉属性访问器。
`get_Title` 和 `set_Title` 是编译器生成的方法，名字特殊，不是你想列给读者的 API。
测试类型继承 `List<int>` 并声明 `OnlyHere`。
结果列表只有 `OnlyHere`。
`Add`、`Clear` 这些继承来的名字不在里面。
列表按序数排序，所以顺序不随元数据表的偶然排列变化。

私有方法要用另一组标志。
`NonPublic | Instance | DeclaredOnly` 能看见 `Hidden`，看不见公共的 `OnlyHere`。
把 `Public` 和 `NonPublic` 同时打开，两类都在。
只开 `NonPublic` 时，公共方法不在。
静态方法还要 `Static`。
漏掉 `Static` 是「方法明明在，查找返回 null」最常见的原因。

`GetMethod(string)` 在有多个同名公共实例方法时抛 `AmbiguousMatchException`。
`Twins.Pick(int)` 和 `Pick(string)` 的参数个数都是 1。
[`Members.Invoke`](../../../exercises/ch06/Members.cs) 只按名字和参数个数匹配，所以这次调用抛这个异常，而不是猜其中一个。
要消歧，应把参数类型也放进查找。
`GetMethod(name, types)` 按类型数组匹配。
这一章的 `Invoke` 故意不猜，让重载错误在测试里可见。

找不到方法时抛 `MissingMethodException`，异常里带着类型全名和方法名。
`target` 为 null 抛 `ArgumentNullException`。
空名字抛 `ArgumentException`。
这些都发生在 `Invoke` 之前，不是 CLR 在调用时才说的含糊失败。

## 实例方法和开放委托

公共实例方法的 `MethodInfo` 上，第一个概念参数是 `this`，但它不在 `GetParameters()` 里。
`CreateDelegate<Func<Adder, int, int, int>>()` 把目标对象留在委托的第一个参数。
这和下一课的计时有关：绑定一次，调用很多次。
每次 `MethodInfo.Invoke` 都重新做可见性检查、参数装箱和返回值装箱。

反射看见的是元数据，不是可访问性在源码里的那个印象。
`BindingFlags.NonPublic` 能拿到 private 方法。
这不表示你应该调用它。
私有方法没有稳定合同，下一版就可以改名。
需要碰私有状态时，优先 [`UnsafeAccessor`](06-unsafe-accessor.md)，它在编译期绑定名字，失败是编译错误或缺失成员异常，而不是散落在字符串里。

## 默认查找和显式标志不是同一套

不传 `BindingFlags` 的 `GetMethod(string)` 只看公共实例方法，并且包含基类。
它不会返回私有方法，也不会返回静态方法。
显式传入 `Public | Instance` 而不加 `DeclaredOnly`，结果和这个默认很接近，但你把规则写在了调用点上。
以后读代码的人不用去查重载的默认值。
`DeclaredPublicInstanceMethods` 把 `DeclaredOnly` 写上，就是为了让「这个类型声明了什么」成为一个可以断言的列表，而不是「这个对象能调用什么」。
能调用的集合更大，包含 `object.Equals`。
那份更大的集合用另一个方法表示，不要混在声明列表里。

`Invoke` 使用的是 `Public | Instance`，没有 `DeclaredOnly`。
因此派生对象可以调用基类的公共实例方法。
这和「列出声明」是两个问题。
列出时要窄，调用时要能找到实际会派发的那个方法。
如果两个基类方法在参数个数上撞车，调用仍应失败，而不是挑一个。

程序集里的类型用 `Assembly.GetType` 按全名查找。
全名不含程序集限定名。
`List`1` 这种名字要写成运行时的拼写，不是 `List<>`。
找不到时返回 null，不抛。
本章的练习从已经拿到的 `Type` 开始，所以测试用 `typeof`。
从字符串加载类型是裁剪不友好的另一条路，留在下一章的 AOT 讨论里。
`MemberInfo.Name` 对显式接口实现包含接口名。
用普通名字去比对会失败。
声明列表如果要把这种名字排进来，排序仍然用序数，避免文化把下划线排到不同位置。

查找结果可以缓存到静态字段。类型卸载在普通应用里不会发生，缓存不会过期。

## 常见错误

- 忘掉 `DeclaredOnly`，把基类的 `ToString` 和 `Equals` 算进「这个类型声明的方法」。
- 只开 `Public`，然后说私有方法不存在。它存在，只是这组标志看不见。
- 用一个字符串名字调用重载。参数个数相同就会 `AmbiguousMatchException`。
- 把属性访问器当成普通方法列出来。`IsSpecialName` 就是为了把它们分开。
- 在热路径上每次 `GetMethod`。查找结果应该缓存。方法表不会因为你再次查找而变便宜。

## 可运行的例子

```bash
dotnet run --project chapters/06-metaprogramming/examples/MetaDemo
```

示例用的就是实例方法上的 `CreateDelegate`。
它打印的 `delegate-us` 远小于 `invoke-us`。
成员列表的精确合同在 [`MemberTests`](../tests/MemberTests.cs)：声明的公共实例方法只有 `OnlyHere`，私有查找看见 `Hidden`。

`MemberInfo.ReflectedType` 是你从哪个类型开始找的，`DeclaringType` 是成员写在哪个类型上。
对继承来的方法，两者不同。
`DeclaredOnly` 让这份差别不再出现在列表里，因为基类方法根本不返回。
调试「为什么调用的是基类实现」时，看 `DeclaringType`，不要只看你传入 `GetMethod` 的那个类型。

## 检查点

1. `DeclaredOnly` 去掉的是什么？
2. 为什么属性 getter 不会出现在 `DeclaredPublicInstanceMethods` 里？
3. `Pick(int)` 和 `Pick(string)` 为什么不能靠参数个数区分？
4. `NonPublic` 单独使用时，公共方法还在不在结果里？
5. 为什么不要在每次调用前都 `GetMethod`？

<details>
<summary>答案</summary>

1. 从基类继承来的成员。只留下这个类型自己声明的。
2. 它们的 `IsSpecialName` 为真。名字是 `get_` 或 `set_` 开头的编译器方法。
3. 两者都只有一个参数。按个数匹配会碰到两个方法，于是抛 `AmbiguousMatchException`。
4. 不在。公共和私有是两组不同的标志。
5. 查找走元数据。结果对一个已加载的类型是稳定的，重复查找只是重复付钱。

</details>
