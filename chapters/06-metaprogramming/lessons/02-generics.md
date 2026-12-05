# 开放泛型和 MakeGenericType

`List<int>` 和 `List<string>` 是两个构造后的类型。
`List<>` 是开放泛型定义，上面还没有类型实参。
反射代码如果把这两个弄混，`MakeGenericType` 会抛，或者你把已经封闭的类型又封闭一次。
这一节的判断是：手上这个 `Type` 到底是定义，还是已经构造好的类型。

## IsGenericTypeDefinition

[`Generics.IsDefinition`](../../../exercises/ch06/Generics.cs) 就是 `Type.IsGenericTypeDefinition`。
`typeof(List<>)` 为真。
`typeof(List<int>)` 为假。
`typeof(string)` 为假。它甚至不是泛型。
`IsGenericType` 对 `List<int>` 也是真，因为它是构造出来的泛型类型。
定义和构造类型都能让 `IsGenericType` 为真。
只有定义能让 `IsGenericTypeDefinition` 为真。
要 `MakeGenericType`，你必须先确认是定义。

示例打印：

```text
closed=List`1
is-definition=True
```

`List`1` 是运行时的名字。
反引号后面的数字是类型参数的个数。
`Dictionary`2` 是两个参数。
这个名字会出现在异常、日志和生成代码里。
不要把它和 C# 源码里的 `List<T>` 字符串比较。
比较类型用 `==` 对着 `typeof(List<int>)`。

## MakeGenericType

[`Generics.Close`](../../../exercises/ch06/Generics.cs) 要求定义是开放的，并且实参个数等于 `GetGenericArguments().Length`。
`Close(typeof(Dictionary<,>), typeof(string), typeof(int))` 等于 `typeof(Dictionary<string, int>)`。
实参个数不对，抛 `ArgumentException`，不会把错误留到第一次使用那个类型的时候。
传入 `typeof(List<int>)` 这种已经封闭的类型，也抛 `ArgumentException`。
`MakeGenericType` 自己对封闭类型抛的是 `InvalidOperationException`。
这一层先检查，错误信息说的是「必须是开放定义」，而不是 CLR 的内部句子。
`null` 定义抛 `ArgumentNullException`。
某个实参是 null，同样抛。

构造完成后，`GetGenericTypeDefinition()` 能走回去。
`typeof(List<int>).GetGenericTypeDefinition()` 的名字是 `List`1`。
对非泛型调用它会抛。
所以「先问是不是泛型，再取定义」是固定顺序。

开放定义上不能 `Activator.CreateInstance`，也不能调用实例方法。
必须先封闭。
依赖注入和序列化经常做这件事：配置里是 `List<>` 加一个元素类型，运行时造出 `List<那个类型>`。
元素类型如果来自字符串，你又回到了反射和裁剪的问题，见 [裁剪](05-trim.md)。
元素类型如果在编译期就知道，就不要反射，直接写 `new List<int>()`。

## 构造类型上的成员不属于定义

`MakeGenericType` 返回的 `Type` 有自己的构造函数和方法。
开放定义上的 `GetConstructors` 描述的是定义，不是 `List<int>` 的构造函数。
你要 `new List<int>()` 的那一个构造函数，必须在封闭之后的类型上找。
实参里的类型本身也可以是构造类型，例如 `Close(typeof(List<>), closedDictionary)`。
元数检查只数最外层的参数。
里面的 `Dictionary<string, int>` 已经是完整的实参。

泛型方法是另一条路。
`MethodInfo.MakeGenericMethod` 封闭的是方法的类型参数，不是类型的。
`List<>` 的定义上没有「再给方法一个类型参数」这回事。
把两者写成同一个帮助方法，调用方会把 `MakeGenericType` 用在方法上。
本章的 `Close` 只接受 `Type`。
方法的封闭留在调用点，并且同样要先确认 `IsGenericMethodDefinition`。

`MakeGenericType` 不检查约束。
`where T : struct` 的定义仍然可以在反射里接一个类，失败推迟到你真的使用那个类型。
本章的 `Close` 也不检查约束。
它只检查「是不是定义」和「个数是否一致」。
约束失败会是 `ArgumentException`，消息来自运行时。
测试不把约束失败写进合同，因为不同约束的消息不同。
个数和开放定义这两条已经足够把常见的调用错误挡在前面。

约束失败的消息不要写进测试。个数和是否为定义这两条已经稳定。
实参类型是开放定义时，`MakeGenericType` 同样会失败。先封闭内层，再封闭外层。

开放定义的 `FullName` 可能是 null。不要对定义调用 `FullName` 再拆字符串。用 `Name` 或 `ToString` 之前先判断。

## 常见错误

- 用 `IsGenericType` 代替 `IsGenericTypeDefinition`。`List<int>` 会通过前一个检查，然后 `MakeGenericType` 失败。
- 把 ``List`1`` 这个字符串写进断言，以为它等于 `"List<int>"`。源码名和运行时名不是同一套拼写。
- 实参个数靠人眼看。`Dictionary<,>` 是 2，写一个实参就会抛。用 `GetGenericArguments().Length`。
- 对已经封闭的类型再 `Close` 一次。测试明确拒绝 `typeof(List<int>)`。
- 在开放定义上 `GetConstructor` 然后 `Invoke`。先封闭，构造函数才属于那个构造类型。

## 可运行的例子

`MetaDemo` 打印 `closed=List`1` 和 `is-definition=True`。
它调用的是 [`Generics.Close`](../../../exercises/ch06/Generics.cs) 和 `IsDefinition`。
更多实参组合在 [`GenericTests`](../tests/GenericTests.cs) 和表驱动测试里：封闭 `List<string>` 必须等于 `typeof(List<string>)`。

构造类型的 `FullName` 很长，里面有程序集限定名。
示例只打印 `Name`，也就是 ``List`1``。
日志里如果需要给人看，不要直接拼 `FullName`。
它包含公钥标记和版本，读起来像运行时的内部身份，而不是 `List<int>`。
测试用 `typeof` 比较，避免把这个长字符串写进断言。

## 检查点

1. `List<int>` 的 `IsGenericTypeDefinition` 为什么是 false？
2. ``List`1`` 里的 1 表示什么？
3. 为什么 `Close` 不接受 `typeof(List<int>)`？
4. 实参个数和定义不一致时抛什么？
5. 什么时候根本不该用 `MakeGenericType`？

<details>
<summary>答案</summary>

1. 它已经有了类型实参 `int`。它是构造类型，不是开放定义。
2. 类型参数的个数。`Dictionary`2` 是两个。
3. 它不是开放定义。再封闭一次没有意义，而且 CLR 会拒绝。
4. `ArgumentException`。个数必须等于 `GetGenericArguments().Length`。
5. 类型实参在编译期已经写死的时候。直接写构造类型。反射封闭是给实参要到运行时才知道的情况。

</details>
