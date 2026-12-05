# 裁剪、AOT 和 DynamicallyAccessedMembers

发布成裁剪或 Native AOT 时，链接器只保留可达的代码。
`Type.GetMethod(string)` 的名字要到运行时才知道。
链接器无法证明哪个方法必须留下，于是可能把目标方法裁掉，运行时再查找就得到 null，或者直接在分析阶段给你一条警告。
`DynamicallyAccessedMembers` 是你对链接器的声明：这个 `Type` 值至少带着这些成员。

## IL2070

一个以 `IsAotCompatible` 编译的类库里，未标注的参数传给 `GetMethod`：

```text
warning IL2070: 'this' argument does not satisfy
'DynamicallyAccessedMemberTypes.PublicMethods' in call to
'System.Type.GetMethod(String)'. The parameter 'type' of method
'Lookup.Unsafe(Type, String)' does not have matching annotations.
```

同一文件里，参数带上

```csharp
[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)]
```

再调用 `GetMethod`，这条警告消失。
标注的是参数，不是 `GetMethod` 本身。
它说：调用者传进来的 `Type` 必须已经保证公共方法还在。
[`TrimSafe.PublicMethod`](../../../exercises/ch06/TrimSafe.cs) 就是这个签名。
测试用 `typeof(string)` 查找 `ToUpperInvariant`，因为 `Substring` 有多个重载，`GetMethod(string)` 会抛 `AmbiguousMatchException`。
找不到的名字返回 null，不抛。
null 类型和空名字在进入反射之前被拒绝。

`typeof(string)` 这种编译期可见的类型，链接器知道全部公共方法。
警告出现在 `Type` 来自参数、字段或返回值，而那个来源没有同样标注的时候。
你不能在一个未标注的 `Type` 上调用 `GetMethod`，然后假装标注了局部变量。
标注必须从入口传到使用点，分析器沿赋值跟踪。
这就是警告里 “source value must declare at least the same requirements” 的意思。

## 标注不是万能的

`PublicMethods` 会让链接器保留该类型的全部公共方法。
类型很大时，这比你真正调用的那一个方法多留很多。
能写死的调用就不要反射。
`UnsafeAccessor` 和源生成器都比「保留所有公共方法」精确。
`All` 这个成员种类几乎等于不裁这个类型。
只在你确实要按任意名字查找时才用这么宽的标注。

分析器在类库标了 `IsAotCompatible` 时运行。
普通的可执行文件这一次构建没有报 IL2070，因为应用的裁剪分析和库不一样。
不要用「我的 exe 没警告」证明反射是安全的。
库会被别人以裁剪方式引用。
警告要在库项目里看。

字符串名字仍然可以写错。
标注保证方法还在程序集里，不保证字符串和某个方法匹配。
`NotARealMethod` 在测试里返回 null。
AOT 没有把这个 null 变成编译错误。
生成器能在编译期就失败，反射不能。

## 要求会沿着调用传播

标注了 `PublicMethods` 的参数，只能传给同样要求或更弱要求的 API。
你不能把这个 `Type` 再传给一个要求 `PublicFields` 或 `All` 的方法，除非调用点也有那些成员。
分析器比较的是要求的集合，不是「你已经标过一次就够了」。
`TrimSafe.PublicMethod` 只调用 `GetMethod`，所以 `PublicMethods` 正好对齐。
如果它还要读一个字段，警告会要求把 `PublicFields` 也加到参数上。
需要几种就标几种，用按位或组合。
不要为了省事标 `All`，除非这个方法真的按任意成员种类反射。

字符串参数 `name` 没有标注。
链接器不会因为名字是常量就只保留那一个方法，当 `Type` 不是编译期常量的时候。
调用方如果总是写 `PublicMethod(typeof(string), "ToUpperInvariant")`，两个参数都是常量，分析器往往能看穿。
一旦 `Type` 来自变量，常量名字也救不了未标注的类型。
这就是库方法必须把要求写在签名上的原因。

`UnconditionalSuppressMessage` 可以压掉 IL2070，但要写理由。
没有理由的抑制和 pragma 一样，会在裁剪后变成 null。
本章不抑制。
能标注的调用就标注，不能标注的调用改成生成器或 `UnsafeAccessor`。
警告文本里的方法名 `Lookup.Unsafe` 来自那次探测的类库，不是本章的 `TrimSafe`。
`TrimSafe` 是标注之后的形状，所以它的构建不应该再出现同一条警告。

## 常见错误

- 去掉警告而不是加标注。`#pragma` 让裁剪后的程序在客户机器上才失败。
- 给每个参数都标 `All`。你等于关闭了裁剪。标你真正需要的那一种成员。
- 在未标注的 `Type` 上调用 `GetMethod`，再把结果传给已标注的帮助方法。分析器看的是调用点的来源。
- 用 `Substring` 这种重载名做 `GetMethod(string)` 的例子。它抛的是二义性，不是裁剪。
- 认为 `typeof(已知类型)` 的警告规则和「从配置字符串加载的 Type」相同。前者链接器能看见，后者必须标注或改成生成代码。

## 可运行的例子

库的构建命令是对一个 `IsAotCompatible` 的类库执行 `dotnet build -c Release`。
未标注的方法得到上面的 IL2070，标注后的方法没有这条警告。
[`TrimSafe`](../../../exercises/ch06/TrimSafe.cs) 是标注过的那一个。
测试断言 `ToUpperInvariant` 能找到，错误的名字是 null。
示例不重复这条警告，因为警告属于库的构建，不属于一个必须退出码为 0 的程序。

`RequiresUnreferencedCode` 是另一条路：方法承认自己反射，调用者必须处理警告。
`DynamicallyAccessedMembers` 是更窄的声明，告诉链接器可以保留哪些成员从而不警告。
能用窄声明就不要用 `RequiresUnreferencedCode` 把警告推给每一个调用者。
`TrimSafe` 选择窄声明，因为它只做 `GetMethod`。

## 检查点

1. IL2070 在抱怨参数缺了什么？
2. 为什么标注加在参数上，而不是加在 `GetMethod` 上？
3. `PublicMethods` 会让链接器多留什么？
4. 为什么 `Substring` 不适合作为这个测试的方法名？
5. 可执行文件没有警告时，库就可以随便反射吗？

<details>
<summary>答案</summary>

1. 传入的 `Type` 没有 `DynamicallyAccessedMemberTypes.PublicMethods`，而 `GetMethod` 需要它。
2. `GetMethod` 已经要求公共方法必须保留。缺的是调用者那边的 `Type` 值没有做出同样的保证。
3. 那个类型上的全部公共方法，而不只是你用字符串点名的一个。
4. 它有多个重载。`GetMethod(string)` 抛 `AmbiguousMatchException`。
5. 不可以。库在被裁剪引用时才会跑这套分析。exe 安静不代表库安全。

</details>
