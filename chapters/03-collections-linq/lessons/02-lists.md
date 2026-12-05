# List&lt;T&gt;

`List<T>` 是带长度和容量的数组。
`Count` 是已经放入的元素个数。
`Capacity` 是底层数组的长度。
两者不必相等。
容量多出来的槽还不是列表的一部分，`foreach` 看不见它们。

## 这一 SDK 上的增长

空列表的容量是 0。
第一次 `Add` 把容量变成 4。
之后在放满时翻倍：4、8、16、32。
示例 [`QueryDemo`](../examples/QueryDemo/Program.cs) 断言了 0、第一次添加后的 4，以及 5 个元素时的 8。
[`Lists.CapacityAfterAdds`](../../../exercises/ch03/Lists.cs) 用测试锁住 0、1、4、5、8、9、17 这几档。
这是 SDK 11.0.100 上测到的策略。
不要在别的运行时上把 4 当成语言标准。
课程把这个 SDK 钉死，所以测试可以写这个数。

`new List<int>(10)` 的 `Count` 是 0，`Capacity` 是 10。
容量是预留，不是 10 个默认元素。
[`Lists.Create`](../../../exercises/ch03/Lists.cs) 就是这个构造函数。
负数容量抛 `ArgumentOutOfRangeException`。
你已经知道要放多少条日志时，用这个构造函数。
否则第一次批量导入会按 4、8、16 复制好几轮。

## 插入、删除、快照

[`InsertAt`](../../../exercises/ch03/Lists.cs) 调用 `List.Insert`，返回同一个列表。
`[1, 3]` 在下标 1 插入 2，变成 `[1, 2, 3]`。
插入点之后的元素都要往后挪。
下标等于 `Count` 是追加。
再大就抛 `ArgumentOutOfRangeException`。

[`RemoveFirst`](../../../exercises/ch03/Lists.cs) 只删第一次出现的值。
`[1, 2, 1]` 删 1，剩下 `[2, 1]`，返回 1。
找不到返回 0，列表不动。
它不是 `RemoveAll`。

[`Snapshot`](../../../exercises/ch03/Lists.cs) 用 `ToArray`。
快照之后 `Add`，数组长度仍是当时的 `Count`。
把列表变量交给别人，对方可以继续 `Add`。
把数组交出去，长度就固定了。

## 枚举时不能改

`List<T>` 的枚举器记住一个版本号。
`Add`、`Insert`、`RemoveAt` 都会把版本加一。
下一次 `MoveNext` 发现版本变了，抛 `InvalidOperationException`。
示例和测试都看到了这一点：循环体里第一次 `Add` 成功，下一轮才抛。
已经读到的那个元素是有效的。
异常发生在「再要下一个」的时候。

因此不要在 `foreach` 里删当前元素。
要过滤，把保留的元素写进新列表，或者先记下下标再倒着删。
倒着删不会把还没看的下标挤乱。

## 写错会怎样

从容量 0 开始连 `Add` 5 次，容量是 8，不是 5。
测试要的就是这个数。
如果你返回 `Count` 而不是 `Capacity`，1 次添加会得到 1，测试失败。
`Create(10)` 若改成 `Add` 十次，`Count` 变成 10，测试要的是空列表。

`InsertAt` 必须返回传入的那个实例。
新建一个列表再插入，内容也许对，`Assert.Same` 失败。
`RemoveFirst` 若调用 `RemoveAll`，`[1, 2, 1]` 会变成 `[2]`，测试要留下后一个 1。

`Snapshot` 若返回 `items` 的内部数组，之后的 `Add` 可能看见新元素，也可能在扩容时根本不是同一块。
合同是复制。
`ToArray` 满足它。

`EnsureCapacity` 只抬高容量，不增加 `Count`。
在容量 10 的空列表上 `EnsureCapacity(20)`，这一 SDK 上容量变成 20，个数仍是 0。
它和 `Add` 的差别是：没有新元素。
`EnsureCapacity` 要求的容量若已经够，容量可以保持不变。
不要用它来代替 `Add`。

`Insert` 要把插入点之后的元素都往后移，个数一多就是线性的。
追加到末尾在容量够的时候只写一个槽。
报表若不断往头部插，预留容量也省不下这次移动。
那种序列用别的结构，或者接受线性成本并写在调用点。

## 检查点

1. `Count` 和 `Capacity` 哪一个是元素个数？
2. 空列表第一次 `Add` 之后，这一 SDK 上的容量是多少？
3. `new List<int>(10)` 的 `Count` 为什么是 0？
4. 为什么 `foreach` 里的 `Add` 不是在 `Add` 那一行抛出？

<details>
<summary>答案</summary>

1. `Count`。`Capacity` 是底层数组还能放多少，含尚未使用的槽。
2. 4。之后放满再翻倍。
3. 10 是预留的容量。元素要等 `Add`。
4. 版本检查在下一次 `MoveNext`。当前这一步已经拿到了元素。

</details>

练习：[Lists](../../../exercises/ch03/Lists.cs)。
