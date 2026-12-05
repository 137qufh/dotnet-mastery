# Invoke 和编译后的委托

`MethodInfo.Invoke` 能调用任何你拿得到的方法。
每次调用都把参数收成 `object[]`，按元数据做转换，再把返回值装成 `object`。
值类型的参数和返回值因此被装箱。
如果你要调用十万次，这笔费用比方法本身还贵。
绑定一次、调用很多次的做法是委托，或者表达式树编译出来的委托。

## 一次 Release 运行

[`MetaDemo`](../examples/MetaDemo/Program.cs) 对同一个实例方法做十万次调用。
参数数组在循环外建好，所以计时里没有「每次 new 一个数组」。
一次输出是：

```text
calls=100000 invoke-us=3616 delegate-us=219 expression-us=125
invoke-1000-bytes=24000 delegate-1000-bytes=0
```

`Invoke` 用了 3616 微秒。
`CreateDelegate` 得到的开放委托用了 219 微秒。
把同一调用写成表达式树再 `Compile`，用了 125 微秒。
这是这一次进程的数字，不是可以写进测试的纳秒合同。
稳定的是方向：`Invoke` 比委托慢一个数量级，并且会分配。
一千次 `Invoke` 分配 24000 字节，一次 24 字节。
那是返回值 `int` 被装成 `object`。
委托直接返回 `int`，这一千次的分配差是 0。
方法如果返回引用类型，装箱会消失，但 `Invoke` 的检查和间接调用还在。
值类型返回值是最容易被忽略的那 24 字节。

委托的形状是 `Func<Adder, int, int, int>`。
第一个类型参数是实例。
`CreateDelegate` 在绑定的时候检查一次签名。
之后的调用不再经过 `MethodInfo`。
表达式树做的是同一件事，只是调用点由 `Expression.Call` 描述，再交给编译器生成委托。
两种都比 `Invoke` 适合热路径。
表达式树的额外好处是你可以在编译前改树，见 [访问器](08-visitor.md)。
只是要调用一个已知方法时，`CreateDelegate` 更短。

## 什么时候 Invoke 仍然合理

启动时调用一次插件方法，`Invoke` 的 24 字节和几微秒都不重要。
配置加载、测试里的一次断言、诊断命令，都可以用它。
循环里按用户输入的名字调用，先 `GetMethod` 再 `CreateDelegate`，把委托放进字典。
下一次同一个名字直接走委托。
[`PropertyCopier`](../../../exercises/ch06/PropertyCopier.cs) 就是这个形状：反射版本每次 `GetValue`/`SetValue`，表达式版本按类型编译一次 `Action<T, T>` 并放进静态缓存。
两者复制的属性集合相同，测试要求结果一致。
缓存的键是 `T`。
第一次 `Copy<Note>` 会编译，之后的 `Copy<Note>` 不再建树。

`Invoke` 的参数数组里，值类型必须已经是装箱后的对象，或者由运行时在调用时装箱。
我们把 `object[] { 1, 2 }` 放在循环外，所以参数装箱不在那一千次的 24000 字节里。
返回值的装箱在。
如果你在循环里写 `new object[] { i, 1 }`，还要再加上数组本身。
测量时把数组提出去，否则你量到的是数组分配，不是 `Invoke`。

## 开放委托和封闭委托

`CreateDelegate` 可以绑死一个实例，得到 `Func<int, int, int>`。
也可以不绑实例，得到 `Func<Adder, int, int, int>`。
示例用的是第二种。
同一个委托能作用在任何 `Adder` 上，缓存键是方法，不是对象。
绑死实例的委托不能换对象。
复制器要换源和目标，所以表达式的参数是两个 `T`，而不是把某一个 `Note` 关进委托。

`Invoke` 的第一个参数始终是实例，除非方法是静态的。
静态方法传 null 实例。
本章的 `Invoke` 只查找实例方法，所以目标不能是 null。
静态入口应该单独写，避免把「忘记传实例」和「静态方法」混成同一种 null。

`MethodBase.Invoke` 在参数不兼容时抛 `TargetParameterCountException` 或 `ArgumentException`。
本章按参数个数先筛选，个数对了但类型不对，仍由 `Invoke` 抛出。
测试用的 `int` 参数和 `int` 形参一致，所以不会走到那条路径。
返回值是值类型时，看到的静态类型是 `object`，要拆箱。
拆箱成错误的类型抛 `InvalidCastException`。
委托在编译期就固定了返回类型，不存在这一步。

## 常见错误

- 在每条请求的循环里 `Invoke`。十万次已经是 3616 微秒对 219 微秒。请求路径上这是纯开销。
- 用一次计时断言 `invoke-us` 必须小于某个常数。它随机器变。测试锁的是结果相等，示例打印时间。
- 忘记返回值装箱。方法「没有分配」，`Invoke` 却为每个 `int` 分配 24 字节。
- 每次调用都 `new object[]`。那笔分配会盖过你想比较的东西。
- 为了省事把 `CreateDelegate` 的目标类型写成 `Func<object, object>`，调用时再拆箱。你把装箱又请了回来。

## 可运行的例子

```bash
dotnet run --project chapters/06-metaprogramming/examples/MetaDemo
```

上面三行时间就是这个命令的一次输出。
再跑一次，微秒会变，`invoke-1000-bytes=24000` 和 `delegate-1000-bytes=0` 应该还在。
[`CopierTests`](../tests/CopierTests.cs) 锁的是两种复制方式写出相同的 `Title` 和 `Count`，不锁微秒。

示例断言 `invoke-us` 大于 `delegate-us`，不断言具体微秒。
它也断言一千次 `Invoke` 的分配大于 0，委托路径的差是 0。
这两条在 CI 上仍然成立，因为它们不依赖某一台机器有多快。
微秒数写在课文里，是为了让你看见这一次的比例，大约十几倍。
下次运行 3616 可能变成 4000 或 3000。
0 和大于 0 的分配差不该变，除非返回值不再是值类型。

## 检查点

1. 24000 字节从哪来？
2. 为什么参数数组要放在计时循环外面？
3. `CreateDelegate` 比 `Invoke` 少做了什么？
4. 表达式编译的委托和 `CreateDelegate` 在这一次运行里谁更快？
5. 什么场景下 `Invoke` 仍然是对的工具？

<details>
<summary>答案</summary>

1. 一千次把 `int` 返回值装成 `object`。一次 24 字节。
2. 否则每次迭代都分配一个新数组，计时里混进了数组，而不只是调用本身。
3. 签名检查和参数、返回值的装箱转换。绑定一次之后，调用就是普通委托。
4. 表达式编译的那一个，125 微秒对 219 微秒。两者都远快于 3616 微秒的 `Invoke`。换一次运行，这两个小数会动，顺序不一定永远如此。`Invoke` 更慢这一点是这一次的结论。
5. 一次或很少几次的调用，例如启动时的插件入口。热路径应缓存委托。

</details>
