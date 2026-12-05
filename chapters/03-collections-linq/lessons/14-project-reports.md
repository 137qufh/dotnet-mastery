# 本章项目：锻坊报表

第 1 章把条目放进内存。
第 2 章把非法输入收成封闭决定。
这一章对已经接受的行做查询：按标签过滤、按标签汇总分钟、分页。
没有数据库。
差别在于哪一段在返回前已经跑完，哪一段要等调用方枚举。

## 行

```csharp
public readonly record struct LogLine(string Title, string Tag, int Minutes);
```

标签已经是最终文本。
查询不再 Trim。
`"bug"` 和 `"Bug"` 是两个标签。
`" bug "` 也不等于 `"bug"`。
分钟数小于 0 是坏数据，汇总时抛 `ArgumentOutOfRangeException`。

## 热身，按课

| 课 | 练习 |
| --- | --- |
| 数组 | [Arrays](../../../exercises/ch03/Arrays.cs) |
| 列表 | [Lists](../../../exercises/ch03/Lists.cs) |
| 哈希 | [HashTables](../../../exercises/ch03/HashTables.cs) |
| 冻结 | [Freezes](../../../exercises/ch03/Freezes.cs) |
| 迭代器 | [Iterators](../../../exercises/ch03/Iterators.cs) |
| 延迟 | [Deferred](../../../exercises/ch03/Deferred.cs) |
| 投影 | [Projections](../../../exercises/ch03/Projections.cs) |
| 分组和连接 | [Grouping](../../../exercises/ch03/Grouping.cs) |
| 聚合和排序 | [Aggregates](../../../exercises/ch03/Aggregates.cs) |
| IQueryable | [Queryables](../../../exercises/ch03/Queryables.cs) |
| 分配 | [Budgets](../../../exercises/ch03/Budgets.cs) |
| 自己的集合 | [IntBag](../../../exercises/ch03/IntBag.cs) |

## 星号

**自己的运算符。
** [`LazyOps`](../../../exercises/ch03/LazyOps.cs) 实现 `Batch`、`Window`、`Scan`。
`Batch(size)` 按组产出新数组，最后一组可以短。
`Window(size)` 每次滑动一格，源比窗口短时结果为空。
`Scan` 从种子开始，每吃进一个元素就产出新的累加值，不产出种子本身。
`size < 1`、null 源、null 函数在调用时抛。
源要到枚举才被拉取。
函数在第二个元素上抛时，第一个累加值已经返回。
不要复用同一个数组缓冲区。

**O(1) 的 LRU。
** [`LruCache<TKey, TValue>`](../../../exercises/ch03/LruCache.cs) 容量至少为 1。
`Set` 新键时若已满，丢掉最久未使用的键。
`Set` 旧键时改值并把该键变成最近使用的，个数不变。
`TryGet` 命中也更新顺序。
`Contains` 不更新顺序。
未命中的 `TryGet` 不改变顺序。
容量 2 时，`a`、`b`、读 `a`、写入 `c`，离开的是 `b`。
只 `Contains(a)` 再写入 `c`，离开的是 `a`。

**流式的前 k 名。
** [`StreamStats`](../../../exercises/ch03/StreamStats.cs) 的 `TopLargest` 用大小为 k 的最小堆，结果按降序。
相等的后来者不替换已经在堆里的值。
`k` 大于源的长度时返回全部，降序。
空源得到空数组。
`k < 1` 抛 `ArgumentOutOfRangeException`。
`Sum` 和 `Summarize` 一次枚举，不先 `ToArray`。
空源的和是 0。
空源没有最小和最大，`Summarize` 抛 `ArgumentException`。
对两万个整数取前 10，分配必须少于把这两万个整数复制成数组。

## 报表

[`JournalReports.WithTag`](../../../exercises/ch03/JournalReports.cs) 返回 `Where`。
调用它不会枚举。
返回之后再往列表里 `Add` 同一标签的行，枚举时能看见新行。
[`Page`](../../../exercises/ch03/JournalReports.cs) 用 `Skip` 和 `Take`，然后 `ToArray`。
页码从 0 开始。
页大小小于 1 或页码小于 0，抛 `ArgumentOutOfRangeException`。
`page * size` 超出 `int` 时抛 `OverflowException`。
超出末尾的页是空数组。
分页之后再 `Add`，已经返回的数组不变。

[`TotalMinutes`](../../../exercises/ch03/JournalReports.cs) 立刻求和，结果是 `long`。
[`MinutesByTag`](../../../exercises/ch03/JournalReports.cs) 按标签分组，组的顺序是标签第一次出现的顺序，分钟数相加。
`bug` 10 分钟、`task` 4 分钟、再一个 `bug` 6 分钟，得到 `bug` 16、`task` 4。

过滤再分页是两段不同的时机。
`WithTag` 仍连着源。
`Page` 把当前这一页复制出来。
后面的章会把同一份查询放到会分配的热路径上，再去量它。
现在先让「什么时候跑」不能看错。

## 不要混在这一层的事

不要在 `WithTag` 里 `ToArray`。
那会让追加的行看不见，延迟测试失败。
不要在 `Page` 里返回 `IEnumerable` 而不复制。
那会让返回之后的 `Add` 进入已经「取走」的页。
不要用当前文化比较标签。
不要把分钟加成 `int` 再指望很多行仍不溢出。
返回类型是 `long`。
负分钟不是 0。
它是坏数据。

`WithTag` 再 `Page` 再 `TotalMinutes` 是一条三步的查询。
过滤仍连着列表。
分页把那一页复制出来。
求和只看这一页，不再回到源。
测试用 `bug` 三行和夹在中间的 `task`：第二页、页大小 2，只剩最后一条 `bug`，分钟数是 5。

示例 [`QueryDemo`](../examples/QueryDemo/Program.cs) 不读日志。
它锁容量、延迟、`yield` 的抛出时机、稳定排序、不可变 `Add`、冻结查找、进程内的 `IQueryable`，以及枚举途中修改列表。
报表练习锁的是同一套时机用在 `LogLine` 上。
