# Dictionary 和 HashSet

字典用键的哈希决定去哪一格，再用相等判断是不是同一个键。
两份合同必须一致：相等的键哈希必须相同。
哈希相同的键可以不相等。
那叫冲突。
字典必须把冲突的两个键都留下。

## 标签

[`Tag`](../../../exercises/ch03/HashTables.cs) 在构造时 Trim。
相等和哈希都用 `StringComparison.Ordinal`。
`" bug "` 和 `"bug"` 是同一个键。
`"Bug"` 不是。
[`CountTags`](../../../exercises/ch03/HashTables.cs) 对 `[" bug ", "bug", "Bug"]` 得到 bug 两次、Bug 一次。
空白标签在构造时抛 `ArgumentException`。
数组里的 null 元素也抛。
null 数组抛 `ArgumentNullException`。

[`Distinct`](../../../exercises/ch03/HashTables.cs) 把同样的规则放进 `HashSet<Tag>`。
集合只回答「有没有」，不保留次数。
`" A "`、`"a"`、`"A"` 得到两个元素。

`Dictionary<string, int>` 的键不能是 null。
`Add(null, 1)` 抛 `ArgumentNullException`。
这和值可以是 null 不是一回事。
已有的键再次赋值是覆盖。
`map["a"] = 1` 再 `map["a"] = 2`，个数仍是 1，值是 2。
找不到的键用索引器读，抛 `KeyNotFoundException`。
`TryGetValue` 不抛。

## 冲突

[`BucketKey`](../../../exercises/ch03/HashTables.cs) 故意只用 `Bucket` 做哈希。
`Id` 参加相等，不参加哈希。
`(7, 1)` 和 `(7, 2)` 的哈希相同，但不相等。
[`StoreCollision`](../../../exercises/ch03/HashTables.cs) 把它们都放进字典，返回 2。
再按完整的键去取，各自还是原来的值。
如果有人把 `Equals` 写成只比 `Bucket`，这两个键会变成一个，测试失败。
如果 `GetHashCode` 把 `Id` 也混进去，它们就不再是冲突。
冲突测试的意义是：哈希一样时，相等仍然要把它们分开。

`HashSet<T>.Except` 返回一个新的序列，不修改原来的集合。
这一 SDK 上，`{1, 2, 3}` 对 `{2, 3, 4}` 做 `Except`，结果是 `1`，原集合仍是 `1, 2, 3`。
需要改自己时用 `ExceptWith`。
名字差一个词，副作用完全不同。

## 比较器要贯穿

`StringComparer.Ordinal` 和默认的字符串相等不是同一张表。
默认比较随文化变。
标签是标识。
字典、集合、`Distinct`、`Except` 都要显式传入同一个比较器。
只在构造字典时传入、后面又用 `==` 比字符串，两边会给出不同答案。

## 走一遍 CountTags

输入 `[" bug ", "bug", "Bug"]`。
第一个字符串 Trim 成 `bug`，字典里没有，计数变成 1。
第二个 Trim 之后仍是 `bug`，`TryGetValue` 得到 1，写回 2。
第三个是 `Bug`。
序数比较不相等，所以新开一项，计数 1。
字典的 `Count` 是 2。
用 `"bug"` 去取得到 2，用 `"Bug"` 去取得到 1。

如果比较改成忽略大小写，`Bug` 会并进 `bug`，第二项消失，测试失败。
如果忘记 Trim，`" bug "` 会单独成键，`new Tag("bug")` 取不到 2。

`StoreCollision(7)` 放两个键。
哈希都是 7。
`Equals` 还要看 `Id`。
返回值是 `map.Count`，必须是 2。
再取 `(7, 1)` 仍是 `"a"`。
只把哈希当相等的实现会在第二次赋值时覆盖 `"a"`。

null 键的测试不经过 `Tag`。
`Dictionary<string, int>` 直接 `Add(null, 1)`，异常类型是 `ArgumentNullException`。
这是框架的合同，练习不必再包一层。
`TryGetValue` 对没有的键返回 false，并且不抛。
索引器读没有的键才抛 `KeyNotFoundException`。
写入用索引器则是覆盖或新增。
读和写不要混成同一个符号的两种运气。

## 检查点

1. 相等的键，哈希必须怎样？
2. 哈希相同的两个键，字典里可以有几份？
3. `" bug "` 和 `"Bug"` 在 `CountTags` 里为什么不是同一个计数？
4. `Except` 和 `ExceptWith` 哪一个会改原来的集合？

<details>
<summary>答案</summary>

1. 必须相同。否则字典会到错误的格子里找，找不到一个明明相等的键。
2. 可以有两份。相等为假时，冲突的键都要保留。
3. Trim 只去掉空白。序数比较区分大小写，`bug` 和 `Bug` 不同。
4. `ExceptWith` 会改。`Except` 返回新序列。

</details>

练习：[HashTables](../../../exercises/ch03/HashTables.cs)。
