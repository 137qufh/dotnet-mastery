# 延迟执行

LINQ to Objects 的多数运算符返回一个新的枚举器。
`Where` 的谓词在你调用 `Where` 时不跑。
它在之后每一次枚举时，对当时的源再跑一遍。

## 计数器

示例对 `[3, 1, 2, 1]` 做 `Where`，谓词里把计数加一。
调用 `Where` 之后计数仍是 0。
运行时类型名里带 `WhereIterator`。
`Count()` 之后计数是 4，四个元素各看了一次。
再 `Count()` 一次，计数变成 8。
查询没有把结果存下来。
每次枚举都重新走源。

[`Deferred.CountTwice`](../../../exercises/ch03/Deferred.cs) 把源 `foreach` 两遍，返回两次的元素个数之和。
三个元素的序列得到 6。
空序列得到 0。
如果源的枚举有副作用，副作用发生两次。
如果源是迭代器里会抛的那种，第二次也会再抛。

## 捕获的是列表，不是当时的元素

```csharp
var source = new List<int> { 1, 2 };
IEnumerable<int> query = Deferred.TimesTen(source);
source.Add(3);
```

枚举得到 10、20、30。
`Select` 抓住了列表这个对象。
`Add` 改的是那个对象。
查询还没跑，所以看得见新元素。
把 `source[0]` 改成 4 再枚举一次，得到 40。
[`TimesTen`](../../../exercises/ch03/Deferred.cs) 的测试锁住这两次。

这和上一课的快照相反。
`ToArray` 把「现在」复制走。
`Select` 把「以后枚举时的列表」留着。
报表如果先建查询、再往列表里追加今天的条目，追加会进结果。
这有时是你要的，有时是漏网。
要固定，就在建查询之前或返回之前 `ToArray`。

## 什么是立即的

`Count()`、`ToArray()`、`ToList()`、`Sum()` 会立刻枚举。
`foreach` 也会。
`Where`、`Select`、`OrderBy` 本身不会。
看一个方法的返回类型不够。
`IEnumerable<T>` 可能是已经 materialize 的数组，也可能是还没跑的迭代器。
数组的 `Where` 仍然是延迟的。
数组本身的 `foreach` 才是在读已经存在的元素。

空列表上的 `TimesTen` 得到空序列。
延迟不等于「里面一定有元素」。
它只表示计算被推迟到枚举。

## 两次枚举的计数

`CountTwice` 对源做两个 `foreach`。
源若是三个 `yield`，每个 `yield` 在每次枚举时各跑一次，一共 6。
测试用一个本地迭代器数自己跑了多少次，期望也是 6。
如果你在方法里先 `ToArray` 再数两次数组，元素个数仍是 6，但源只被枚举一次，那个计数器停在 3，测试失败。
元素个数对，不等于执行次数对。

`TimesTen` 对空列表枚举，得到空序列。
对 `{1}` 枚举得到 `{10}`。
把 `source[0]` 改成 4 再枚举，得到 `{40}`。
查询对象还是同一个。
变的是列表里的值。

谓词或投影里抛的异常，发生在枚举到那个元素的时候。
调用 `TimesTen` 本身不抛。
这和上一课把参数检查放在 `yield` 外面是同一条界线：调用方的错误立刻拒绝，源的数据等到真的去读。
null 源在 `TimesTen` 和 `CountTwice` 的第一行就抛 `ArgumentNullException`。
不要等到 `foreach` 里才发现调用方没传列表。

源如果已经是数组，第二次枚举不会重新计算元素，但谓词仍会再跑。
示例里四元素的 `Where` 数了 4 次，再 `Count` 又数了 4 次。
数组省下的是「元素从哪来」，没有省下「谓词执行几次」。

## 检查点

1. 为什么 `Where` 之后计数器还是 0？
2. 为什么第二次 `Count()` 会再把源走一遍？
3. `TimesTen` 之后 `Add`，新元素为什么进得了结果？
4. `ToArray` 和 `Select` 在「以后还会不会变」上有什么差别？

<details>
<summary>答案</summary>

1. 谓词在枚举时才执行。构造查询不执行它。
2. 查询没有缓存结果。每次枚举都重新读源。
3. 查询捕获的是列表对象。枚举时读的是当时的内容。
4. `ToArray` 复制当前元素。`Select` 把读取推迟，源再改，结果就跟着改。

</details>

练习：[Deferred](../../../exercises/ch03/Deferred.cs)。
