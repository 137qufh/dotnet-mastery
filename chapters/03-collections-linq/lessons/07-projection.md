# 投影和过滤

`Where` 决定留谁。
`Select` 决定每个元素变成什么。
`SelectMany` 把每个元素展开成一段，再接成一条。
这三个都是延迟的。
这一课的练习在最后 `ToArray`，所以测试看到的是算完的数组。

## Where

[`Projections.Evens`](../../../exercises/ch03/Projections.cs) 保留能被 2 整除的值。
`[-2, -1, 0, 1]` 得到 `-2` 和 `0`。
0 是偶数。
负数里，`-2` 也是。
全是奇数时得到空数组，不是 null。
null 源抛 `ArgumentNullException`。

谓词里不要改源。
`Where` 正在枚举那份列表时，`Add` 会在下一次 `MoveNext` 抛 `InvalidOperationException`。
过滤的结果写到新数组，是 `ToArray` 已经做的事。

## Select

[`Labels`](../../../exercises/ch03/Projections.cs) 把整数写成 `n:` 加不变文化的十进制。
`-1` 是 `n:-1`。
不要用默认的 `ToString()`。
当前文化会把负号或数字形状换成别的字符，测试仍要看到 ASCII 的 `-1`。

带下标的 `Select`：

```csharp
values.Select((value, index) => checked(value + index))
```

[`PlusIndex`](../../../exercises/ch03/Projections.cs) 用的是这个重载。
`[10, 20]` 得到 `[10, 21]`。
下标从 0 开始。
`int.MaxValue` 在下标 1 上相加，抛 `OverflowException`。
`checked` 包住的是加法，不是 `Select` 本身。
没有 `checked` 时，结果会绕成负数，调用者分不清这是下标还是溢出。

## SelectMany

[`Flatten`](../../../exercises/ch03/Projections.cs) 是 `rows.SelectMany(row => row)`。
`[[1], [2, 3]]` 得到 `[1, 2, 3]`。
某一行是 null，抛 `ArgumentException`。
`SelectMany` 自己不会把 null 行变成空行。
它会在枚举到那一行时抛 `NullReferenceException`。
练习在调用之前检查，是为了给出 `ArgumentException` 这个更明确的合同。

`Select` 再 `Select` 得到的是序列的序列。
`SelectMany` 把里面那层拆掉。
报表里「每个条目有多个标签，我要所有标签」用的是 `SelectMany`。
「每个条目变成一行文本」用的是 `Select`。

## 这些练习为什么以 ToArray 结束

`Where` 和 `Select` 本身不分配结果数组。
测试要看的是元素，所以练习在返回前 `ToArray`。
这意味着练习方法是立即的，尽管里面的运算符是延迟的。
空结果是长度为 0 的数组。
调用方不用再判断 null。

`Evens` 对 `[1, 3, 5]` 得到空数组。
若有人把「没有偶数」写成抛异常，测试失败。
`Labels` 对 `[-1, 2]` 得到 `n:-1` 和 `n:2`。
文化相关的负号会让第一个字符串对不上。

`PlusIndex` 的第二个元素是值加 1。
`[10, 20]` 得到 10 和 21。
下标不要从 1 开始。
那会得到 11 和 22，两个断言一起失败。

`Flatten` 对 `[[1], [2, 3]]` 得到三个整数。
`Select` 而不 `SelectMany` 的话，结果类型是 `int[][]`，根本对不上返回类型 `int[]`。
编译器会先拦住。
null 行要在展开之前拒绝，异常类型是 `ArgumentException`，不是 `NullReferenceException`。
null 数组本身是 `ArgumentNullException`。
两种 null 仍分开。
空的行数组得到空的 `int[]`。

带下标的 `Select` 只有在你写出 `(value, index)` 时才有下标。
只写 `value => value` 的重载没有位置。
`PlusIndex` 依赖的就是这个两参数重载。

## 检查点

1. 全奇数的 `Evens` 返回 null 还是空数组？
2. `n:-1` 为什么不能靠默认的 `ToString`？
3. `PlusIndex` 的溢出发生在什么运算上？
4. `Select` 和 `SelectMany` 对 `int[][]` 的结果形状有什么差别？

<details>
<summary>答案</summary>

1. 空数组。没有匹配不是错误。
2. 默认格式化走当前文化。这里要的是不变文化的十进制。
3. `value + index`。`checked` 让它抛 `OverflowException`，而不是绕成负数。
4. `Select` 仍是每个元素一条数组。`SelectMany` 把元素接成一条 `int` 序列。

</details>

练习：[Projections](../../../exercises/ch03/Projections.cs)。
