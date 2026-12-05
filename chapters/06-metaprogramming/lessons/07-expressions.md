# 构造和编译表达式树

表达式树是用对象表示的代码。
`Expression.Add`、`Expression.Parameter`、`Expression.Call` 拼出一棵树。
`Expression.Lambda(...).Compile()` 把它变成委托。
树在编译之前可以看、可以改。
LINQ to Entities 把树翻译成 SQL，就是因为树还没有变成 IL。
你如果只要跑本地代码，普通的 lambda 更直接。
你要在运行时按类型拼出「复制所有可写属性」这种形状，树才合适。

## 加法

[`Trees.CompileAdd`](../../../exercises/ch06/Trees.cs) 造两个 `int` 参数，一个 `Add` 节点，再编译成 `Func<int, int, int>`。
`add(3, 4)` 是 7。
`add(1, -2)` 是 -1。
这和 C# 的 `+` 是同一个运算。
树没有引入自己的算术。
它只是把运算推迟到 `Compile` 之后。

示例把「调用 `Adder.Add`」也做成了树，和 `CreateDelegate`、`Invoke` 放在同一次十万次循环里：

```text
calls=100000 invoke-us=3616 delegate-us=219 expression-us=125
```

表达式编译的委托是 125 微秒。
`Invoke` 是 3616。
编译本身不在这个循环里。
`Compile` 在计时之前做完。
如果你把 `Compile` 放进循环，你量到的是编译，不是调用。
编译一次，缓存委托，这是 [`PropertyCopier`](../../../exercises/ch06/PropertyCopier.cs) 的做法。

## 复制属性

`Copy<T>` 为 `T` 编译一个 `Action<T, T>`。
它遍历公共实例属性。
可读、可写、setter 是 public、不是索引器、不是 init-only，才生成赋值。
init-only 的 setter 带有 `IsExternalInit` 修饰符。
在构造函数外面 `SetValue` 会失败，所以两种复制都跳过它。
测试里的 `Label` 因此保持 `"keep"`，而 `Title` 和 `Count` 被写上。
复制之后再改源对象，目标保持旧值。
树复制的是调用那一刻的属性值，不是活的绑定。

`CopyByReflection` 用 `GetValue` 和 `SetValue` 走同一份属性列表。
测试要求两种结果相同。
反射版本每次调用都走 `PropertyInfo`。
表达式版本第一次为这个 `T` 编译，之后打到静态字段上的委托。
静态字段的类型是 `Cache<T>`，每个 `T` 一份。
这比用字典加锁更简单，也避免了第一次并发编译出两份委托。
类型初始化会保证 `Cache<T>` 只跑一次。

空的可写属性列表编译成 `Expression.Empty()`。
复制一个没有可写属性的对象是空操作，不抛。
null 的源或目标在编译之前就被拒绝。

## 树和 lambda 的边界

`Expression<Func<int, int>>` 是树。
`Func<int, int>` 已经是委托。
方法如果接受 `Func`，你就看不见节点，也无法替换加法。
`ReplaceAdds` 因此接受表达式，返回仍是表达式。
调用方决定何时 `Compile`。
测试在断言之前编译，所以失败信息是数值，不是一棵树的 `ToString`。
树的 `ToString` 适合调试，不适合当合同。
它的格式没有稳定承诺。

复制器在库内部编译，因为调用方只想要「复制」这个动作，不想拿到树。
两种 API 的差别是：改写需要树，热路径的复制需要委托。
不要让 `Copy` 返回 `Expression`，否则每个调用方都会重复编译，缓存也无处安放。

`Expression.Property` 使用 `PropertyInfo`，所以属性改名会在下一次编译委托时失败，而不是在写出树的时候。
树在 `Compile` 之前不访问对象。
null 检查因此要写在 `Compile` 的调用之外，对每一次 `Copy` 都做。
缓存的委托假定调用方已经检查过 null。
如果把 null 检查放进树里，每次复制都多两个分支，而调用方已经抛过了。
本章把检查留在 `Copy` 的第一行。

委托缓存之后，属性增加不会自动出现在旧委托里。那是进程内的类型，属性集合在启动后不变。
测试在一个进程里只编译一次 `Note`，所以看不到「中途改类型」这种不可能的情况。

可写属性的顺序按 `GetProperties` 的返回顺序生成赋值。合同不要求顺序，因为赋值彼此独立。
两个属性互相引用时，顺序才会有意义。本章的 `Note` 没有这种依赖。

## 常见错误

- 在循环里 `Compile`。十万次调用的 125 微秒不包括编译。把编译放进去，比较就没有意义。
- 复制 init-only 属性。反射的 `SetValue` 在构造函数外会抛，树则会生成一段不能代表「普通赋值」的代码。两者都跳过。
- 把索引器当成普通属性。`GetIndexParameters().Length != 0` 的属性需要下标，不能从源对象无参读出。
- 用表达式树做一件 C# 方法就能写死的事。`CompileAdd` 是为了看见树，不是为了在产品里替换 `+`。
- 缓存委托时用未加锁的字典又在热路径上检查。`Cache<T>` 把并发交给类型初始化。

## 可运行的例子

示例打印 `expression-us=125`，和 `invoke-us`、`delegate-us` 在同一行。
[`ExpressionTests`](../tests/ExpressionTests.cs) 断言 `3 + 4 = 7`。
[`CopierTests`](../tests/CopierTests.cs) 断言表达式复制和反射复制一致，并且 init-only 的 `Label` 保持不变。

`Compile` 在这个运行时产生的委托，捕获的是树里的常量，不是后来你改过的 C# 局部变量。
树一旦建好，再改原来的 `int` 局部变量不会改变节点。
常量是 `Expression.Constant` 里的值。
复制器没有常量属性值，它读的是参数上的属性，所以每次调用都看到当前对象。

## 检查点

1. `Compile` 应该放在计时循环的里面还是外面？
2. 为什么 init-only 属性被跳过？
3. `Cache<T>` 解决了什么并发问题？
4. 表达式复制和反射复制的结果为什么必须相同？
5. 什么时候不该用表达式树？

<details>
<summary>答案</summary>

1. 外面。循环量的是调用。编译是另一笔一次性的费用。
2. 它只能在构造函数里写。外面赋值会失败，而且它不是普通的可写属性。
3. 每个 `T` 的静态初始化只发生一次，两件并发的第一次复制不会各编译一份。
4. 它们是同一份合同的两种实现。测试用这个相等来防止树漏掉或多写一个属性。
5. 运算在编译期就能写成普通方法的时候。树的价值是运行时才知道形状，或者要在编译前改写。

</details>
