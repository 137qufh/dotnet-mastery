# 聚合和稳定排序

聚合把一条序列收成一个值。
排序把序列重排，但相等的键应当保持原来的先后。
LINQ to Objects 的 `OrderBy` 是稳定的。
这一 SDK 上测过：键都取 0 时，`[3, 1, 2, 1]` 的顺序不变。
按首字母排序 `b2, a1, b1, a2`，得到 `a1, a2, b2, b1`。
两个 `a` 保持出现的顺序，两个 `b` 也是。

## 求和与乘积

[`SumChecked`](../../../exercises/ch03/Aggregates.cs) 用 `checked` 加法。
`[1, 2, 3]` 是 6。
`[-1, -2]` 是 -3。
空数组是 0。
`int.MaxValue` 再加 1 抛 `OverflowException`。
不要用 `Sum()` 的默认行为来躲开这个合同。
未检查的加法会绕成负数，报表上的总分钟数就会变成负的。

[`Product`](../../../exercises/ch03/Aggregates.cs) 从 1 开始乘。
空数组的积是 1。
这是乘法的单位元，不是「没有元素所以是 0」。
`[1, -2, 3]` 是 -6。
中间出现 0，结果是 0。
`int.MaxValue` 乘 2 抛 `OverflowException`。
`1` 到 `7` 的积是 5040，还在 `int` 里。
再往后就会溢出。测试停在还能装下的前缀上。

[`MaxOrThrow`](../../../exercises/ch03/Aggregates.cs) 对空数组抛 `InvalidOperationException`。
这和 `Enumerable.Max` 一样。
单元素数组的最大值就是那个元素。
不要为了空数组返回 0。
0 可能是真实的最大值，例如 `[-2, 0]`。

## 稳定的 OrderBy

[`OrderStableByLength`](../../../exercises/ch03/Aggregates.cs) 只按长度排序。
`["bb", "a", "ccc", "b"]` 得到 `a, b, bb, ccc`。
长度 1 的 `a` 和 `b` 保持它们在源里的先后。
`["a2", "a1"]` 长度相同，结果仍是 `a2, a1`。
如果实现改成不稳定的排序，这两个字符串会换位，测试失败。

相等键要再比文本时，用 `ThenBy`。
`ThenBy` 只在前面的键相等时才看。
不要把两个键加成一个字符串再排。
`9` 和 `10` 按文本会变成 `10` 在 `9` 前面。

null 元素抛 `ArgumentException`。
null 数组抛 `ArgumentNullException`。
空数组得到空数组。
排序不修改源。
`OrderBy` 返回的是新的序列，`ToArray` 再复制一次。
源数组的下标保持原样。

## 稳定排序容易被测漏

只放一个长度不同的例子，不稳定的算法也可能碰巧保持顺序。
`["a2", "a1"]` 长度相同，稳定的结果必须是源的顺序。
很多「先放进字典再按键输出」的写法会把这两项换掉，或者丢掉原顺序。
`OrderBy(value => value.Length)` 在 LINQ to Objects 上保持这个顺序。
示例里键全是 0 的 `OrderBy` 也保持 `3,1,2,1`。

`Product([])` 必须是 1。
从 0 开始乘，空数组会得到 0，和非空但含 0 的数组分不开。
`[2, 0, 4]` 才是 0。
单项 `[4]` 是 4。
`1` 到 `7` 的积是 5040。
`int.MaxValue * 2` 必须抛，而不是绕成负数。

`MaxOrThrow([])` 的异常类型是 `InvalidOperationException`。
这和 `Enumerable.Max` 一致。
返回 `int.MinValue` 表示空，会和真实的最小整数最大值冲突。
`[-1, 3, 2]` 的最大值是 3，不是第一个元素。
单项 `[8]` 的最大值是 8。
空数组的 `OrderStableByLength` 得到空数组。
排序没有「空就是失败」这条合同。

`ThenBy` 不会重新洗牌已经分好的组。
它只在前一个键相等的那些元素里面再排。
长度已经不同的两个字符串，文本比较不会把它们换位。
先按文本排、再按长度排，是另一个 `OrderBy`。
这一课只锁长度这一把钥匙。

## 检查点

1. 空数组的和是多少，积是多少？
2. 为什么空数组的最大值不能返回 0？
3. `OrderBy` 稳定是什么意思？
4. 只按长度排序时，`a2` 为什么仍在 `a1` 前面？

<details>
<summary>答案</summary>

1. 和是 0。积是 1。
2. 0 可以是真实数据里的最大值。空和「最大值是 0」必须能分开。
3. 键相等的元素保持它们在源里的相对顺序。
4. 它们的长度相同，稳定排序不交换原来的先后。

</details>

练习：[Aggregates](../../../exercises/ch03/Aggregates.cs)。
