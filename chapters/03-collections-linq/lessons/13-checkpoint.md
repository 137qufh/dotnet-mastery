# 检查点

这一章的题目是：数据有几份、查询什么时候跑、第二次枚举看见的是不是同一份结果。
下面每题只写结论。
对不上时回到对应的课。

## 存储

1. 数组变量之间赋值共享一块元素。
   要独立的一段，用 `Array.Copy` 或 `ToArray`。
   `Array.Resize` 分配新数组，旧引用的长度不变。
2. `List<T>` 的 `Count` 是元素个数，`Capacity` 是底层数组长度。
   在 SDK 11.0.100 上，空列表第一次 `Add` 容量变成 4，之后翻倍。
   `foreach` 途中 `Add`，下一次 `MoveNext` 抛 `InvalidOperationException`。
3. 字典先用哈希找格子，再用相等确认键。
   相等则哈希必须相同。
   哈希相同但不相等的键都要留下。
   标签用序数比较。`bug` 和 `Bug` 是两个键。
4. `ImmutableList.Add` 返回新列表，旧列表不变。
   冻结字典没有 `Add`。
   重复键在冻结时抛 `ArgumentException`。
   冻结不 Trim。

## 执行

5. `yield` 方法在第一次 `MoveNext` 之前不执行方法体。
   `finally` 在 `Dispose` 时跑。
   `foreach` 会 `Dispose`，包括循环体抛异常的时候。
6. `Where` 和 `Select` 在枚举时才跑。
   第二次枚举会把源再走一遍。
   查询捕获的列表若在枚举前被 `Add`，新元素进结果。
   `ToArray` 把当时的元素复制走。
7. `GroupBy` 的键按第一次出现的顺序。
   内连接是所有匹配对，不是去重。
   `Zip` 在短的那边结束。
   `Except` 是集合差，左边的重复也不会全部留下。
8. 空序列的和是 0，积是 1。
   空序列没有最大值。
   `OrderBy` 在 LINQ to Objects 上是稳定的。
   长度相同的元素保持源里的先后。

## 边界

9. `AsQueryable().Where` 在这一 SDK 上仍在进程内执行。
   表达式节点是 `Call`。
   它会看见之后对数组的写入。
   这不是 SQL。
10. 已知长度时预留 `List` 容量。
    只求和不要先 `ToArray`。
    `TopLargest` 的堆长度是 k。
    分页返回数组。按标签过滤返回尚未枚举的查询。
11. 结构体枚举器让直接 `foreach` 可以不装箱。
    转成 `IEnumerable<T>` 之后会装箱。
    `TryGet` 更新 LRU。`Contains` 不更新。
12. `Batch` 的最后一组可以更短。
    `Window` 凑不满就不产出。
    `Scan` 不产出种子。
    参数错误立即抛。源的异常等到枚举。

## 还要能指出来的失败

13. `Insert` 会挪动后面的元素。
    `RemoveFirst` 只删第一次出现。
    快照之后的 `Add` 不进数组。
14. `Tag` 会 Trim。
    冻结集合不会。
    查询标签也不会。
    `" bug "` 在计数里等于 `bug`，在 `WithTag` 里不等于 `bug`。
15. 内连接 `["a", "a"]` 对 `["a", "a"]` 得到四个 `a`。
    `Zip` 不等长时丢掉长的尾巴。
    `int.MaxValue + 1` 在带 `checked` 的练习里抛 `OverflowException`。
16. `FailAfter(0)` 第一次 `MoveNext` 就失败。
    `Range(start, 0)` 是空序列。
    空和失败不是同一种结果。
17. `Page` 的页码从 0 开始。
    `page * size` 溢出 `int` 时抛 `OverflowException`。
    超出末尾是空数组，不是异常。
18. 预热之前的分配测量会把一次性的枚举器算进去。
    比较两条路时，先各跑一遍再测。

练习从 [Arrays](../../../exercises/ch03/Arrays.cs) 到 [JournalReports](../../../exercises/ch03/JournalReports.cs)。
示例是 [`QueryDemo`](../examples/QueryDemo/Program.cs)。
它以 `QueryDemo: ok` 结束。失败时退出码是 1。

容量、`Where` 的计数器、`yield` 的第二次 `MoveNext`、稳定排序、不可变 `Add`、冻结查找、`IQueryable` 的 `Call` 节点、枚举途中的 `Add`、`Array.Resize` 的新数组，都在这一次运行里。
课文里的数字和它打印之前的断言是同一批。
`Resize` 之后旧数组长度仍是 3，新槽是 0。
`Where` 在第二次 `Count` 时把四个元素又看一遍。
测试再把这些合同写到练习的返回值上。
星号三题分别卡批的缓冲、LRU 的刷新，以及前 k 名的分配。
项目把延迟的 `WithTag` 和立即的 `Page` 接在同一条日志上。
空页不是异常。负分钟是。
null 源在查询入口抛 `ArgumentNullException`。
重复键不能冻结。
哈希相同的两个 `BucketKey` 必须同时留在字典里。
`OrderBy` 只按长度时，`a2` 仍在 `a1` 前面。
`Window` 凑不满就没有输出。
`Batch` 的最后一组可以短一截。
`Page` 从 0 起算。
示例失败时看标准错误里的名字，不要先改练习。
