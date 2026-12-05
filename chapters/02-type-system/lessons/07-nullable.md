# 可空引用类型

可空引用类型是编译器的一套流分析，不是运行时的新种类。
`string?` 和 `string` 在 IL 里都是 `System.String`。
差别在于编译器是否允许你在没有检查的情况下调用成员。
本仓库把警告当错误，所以「可能是 null」必须被写进代码，不能靠注释。

## 流分析跟着分支走

```csharp
string? name = Read();
if (name is not null)
{
    int length = name.Length;
}
```

进入 `if` 之后，编译器把 `name` 的状态改成非空。
出了分支，状态回到可能为空。
`??`、`?.`、`is null`、提前 `return` 都会更新这份状态。
赋值也会。
`name = name.Trim()` 只有在 `name` 已经被证明非空时才合法。

## NotNullWhen

有些方法用 `bool` 告诉你输出是否有效。
编译器看不见方法内部，除非你用属性把约定写在签名上。

```csharp
public static bool TryPick(
    [NotNullWhen(true)] string? text,
    [NotNullWhen(true)] out string? picked)
```

返回 `true` 时，编译器把 `text` 和 `picked` 都当成非空。
调用者可以写 `picked.Length` 而不再警告。
返回 `false` 时，`picked` 必须是 null。
[`NullFlow.TryPick`](../../../exercises/ch02/NullFlow.cs) 对 null 和空白返回 false，否则返回 Trim 后的文本。

`MemberNotNull` 用在实例方法上：方法返回之后，某些字段或属性已经被赋值。
它解决的是构造函数之外的初始化，例如 `EnsureLoaded()` 之后 `Cache` 不再是 null。
本章的练习用 `NotNullWhen`。
两个属性解决的是同一种问题：把「这个分支里它不是 null」从方法内部带到调用者。

## 分析有缝

流分析不是证明。
下面这些情况编译器会放行，运行时仍可能是 null：

- 字段在构造之后被别的方法设成 null，而分析只看当前方法。
- `!` 空宽容运算符直接关掉警告。
- 数组或集合的元素。`string[]` 的元素在读取时仍可能是 null，除非元素类型是 `string` 且你没有把 null 放进去。本章的标签数组是 `string?[]`，因为调用者可以传入含 null 的数组。
- 通过反射、序列化或未注解的外部程序集得到的值。

`!` 是你在对编译器说「我比你清楚」。
用错了，警告消失，`NullReferenceException` 还在。
练习里不要用 `!` 来通过测试。
测试不会检查警告，仓库的编译会。

## 和 null 异常的分工

第 1 章的标题规则：null 是程序员错误，抛 `ArgumentNullException`。
空白是输入错误。
本章的 [`EntryRules.Decide`](../../../exercises/ch02/EntryRules.cs) 对 null 标题或 null 标签数组仍然抛 `ArgumentNullException`。
空白标题、非法标签、重复标签返回拒绝结果，不抛。
可空分析负责编译期。
异常和拒绝结果负责运行时。
两者不要混成「所有坏输入都返回 null」。

## TryPick 的四个状态

| 输入 | 返回值 | `picked` |
| --- | --- | --- |
| `null` | false | null |
| `"   "` | false | null |
| `"  ok  "` | true | `"ok"` |

空白不是 null。
Trim 之后长度为 0，和传入 null 走不同的分支，结果相同：失败，输出 null。
成功时输出是 Trim 后的新字符串。
调用者在 `if (TryPick(...))` 里可以读 `picked.Length`。
属性 `[NotNullWhen(true)]` 同时标在输入和 `out` 上。
返回 true 之后，调用者可以把 `picked` 当非空字符串用。
在没有这个属性的签名上，同样的 `if` 之后读取 `picked.Length` 会被可空分析拒绝。
本仓库把那个警告当错误。

`MemberNotNull` 用在实例方法上：方法正常返回后，某些字段已经被赋值。
它解决构造函数之外的初始化，例如 `EnsureLoaded()` 之后缓存属性不再是 null。
本章练习只用 `NotNullWhen`。
两个属性解决的是同一件事：把方法内部已经知道的非空，告诉调用者的流分析。

## 检查点

1. `string?` 和 `string` 在运行时是两种类型吗？
2. `NotNullWhen(true)` 改变了什么？
3. 为什么 `!` 不能当默认修法？
4. 为什么 `Decide` 对 null 仍抛异常，对空白标题却返回拒绝？

<details>
<summary>答案</summary>

1. 不是。都是 `string`。可空注解只给编译器看。
2. 它告诉调用者：返回 true 时，被标注的参数或输出不是 null。流分析可以据此放行 `.Length`。
3. 它只是关掉警告。值如果真是 null，运行时照样抛。
4. null 表示调用者违反了合同。空白是用户输入，应该变成可以展示的拒绝结果。

</details>

练习：[NullFlow](../../../exercises/ch02/NullFlow.cs)、[EntryRules](../../../exercises/ch02/EntryRules.cs)。
