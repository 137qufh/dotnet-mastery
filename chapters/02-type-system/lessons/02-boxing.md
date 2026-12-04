# 装箱

装箱是把一个值类型复制进堆上的对象，好让它满足「这是一个引用」的位置。
拆箱是把那个对象里的值再复制出来，并且检查类型。
它不是强制转换的语法糖那么无害。
它分配，它复制，它还能在类型不对时抛异常。

## IL 里的 box

示例里的方法：

```csharp
public static object Box(int value) => value;
```

在 SDK 11.0.100 上，方法体含有操作码 `0x8C`，也就是 `box`。
拆箱使用 `unbox.any`。
示例在每次运行时检查 `box` 还在。
`object boxed = 42` 之后，`boxed.GetType()` 是 `Int32`，再转回 `int` 得到 42。
运行时类型仍是整数，但存储已经是一个对象。

把结构体赋给它实现的接口，同样装箱。

```csharp
Mutable value = new() { Value = 7 };
IShow show = value;
```

`show` 指向的是副本做出来的对象。
之后改 `value.Value`，接口那边的副本不变。
反过来，如果接口方法能改状态，改的也是盒子里的那份，不是栈上的原值。

## 泛型如何避开装箱

对接口的调用如果写成泛型约束，编译器可以发出 `constrained` 前缀再 `callvirt`。
`constrained` 告诉运行时：目标地址上的值如果是结构体，就不要先装箱。
`EqualityComparer<T>.Default.Equals` 对实现了 `IEquatable<T>` 的结构体走这条路。

在 SDK 11.0.100 的 Release 构建上，对一个实现了 `IEquatable<T>` 的只读结构体，先各调用一次作为预热，然后测量 1000 次：`EqualityComparer<T>.Default.Equals` 分配 0 字节，`((object)value).Equals(...)` 分配 48000 字节，大约每次 48 字节。
第一次调用本身会分配，所以必须先预热。
章节测试对 `Quantity` 做同样的比较，但只断言装箱路径比比较器路径分配更多，不把 48 写进断言。
运行时换一种分配器时，字节数可以变，两条路的差别不该变。

因此值对象要实现 `IEquatable<T>`，并且 `Equals(object)` 只作为装箱之后的后备。
字典和 `HashSet<T>` 使用比较器，不会为了每次比较都装箱。
只重写 `Equals(object)` 而不实现 `IEquatable<T>`，比较器可能会退回装箱路径。

## 什么时候装箱是对的

把值放进 `object` 参数的旧 API，装箱是那份 API 的代价。
不要为了消灭每一次装箱去把所有东西改成 `ref struct`。
`ref struct` 有自己的牢笼。
要消灭的是热点里无意的装箱：接口转换、`params object[]` 的格式化、`Enum.HasFlag`。
`HasFlag` 的签名接受 `Enum`，调用它会装箱。
[`AccessRights.Has`](../../../exercises/ch02/Permissions.cs) 用按位与，不调用 `HasFlag`。

示例 [`TypeSystemDemo`](../examples/TypeSystemDemo/Program.cs) 检查 `Box` 含有 `0x8C`，拆箱含有 `unbox.any`（`0xA5`）。
同一示例里，约束为 `IEquatable<T>` 的 `Same` 含有相邻的 `FE 16`，也就是 `constrained.`，后面才是 `callvirt`。
这是「泛型调用可以不装箱」在 IL 里的位置。
JIT 仍可能再改写。
IL 里已经出现 `box`，才说明这次编译没有避开装箱。

## 接口上的副本

```csharp
var value = new MutableCounter { Value = 7 };
object boxed = value;
value.Value = 8;
```

`boxed` 里的 `Value` 仍是 7。
赋给 `object` 时复制了字段。
之后改栈上的原值，盒子不动。
如果接口方法把字段改成 9，栈上的原值也不动。
两边从转换的那一刻起就不是同一块存储。
这和类正好相反。
把类赋给接口不复制对象，只复制引用，之后改字段两边都看得见。

`params object[]` 和 `string.Format` 的旧重载会把值类型实参装箱。
日志热点里如果每个整数都走这条路，分配会跟着调用次数长。
强类型的泛型方法，或者插值处理程序，才是避开它的地方。
本章不改日志的格式化。
先认出「这个参数的类型是 `object`」就够了。

## 检查点

1. `object x = 42` 之后，`x` 的运行时类型是什么？
2. 为什么改原结构体不会影响已经赋给接口的那一份？
3. `constrained` 前缀在避免什么？
4. 为什么标志检查不用 `HasFlag`？

<details>
<summary>答案</summary>

1. `System.Int32`，但是它被装进了对象。IL 里有 `box`。
2. 赋给接口时复制进了盒子。两边不再是同一块存储。
3. 避免在调用结构体的接口方法前先装箱。
4. `HasFlag` 的参数类型是 `Enum`，实参会被装箱。按位与不需要。

</details>

练习：[AccessRights](../../../exercises/ch02/Permissions.cs)、[Quantity](../../../exercises/ch02/Quantity.cs)。
