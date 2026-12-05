# 自己的集合

实现 `IEnumerable<T>` 只说明「可以 `foreach`」。
它不说明枚举会不会分配，也不说明中途 `Add` 会不会被发现。
`List<T>` 用版本号发现修改。
自己的集合要同样的合同，就得自己记版本。

## IntBag

[`IntBag`](../../../exercises/ch03/IntBag.cs) 是只装 `int` 的小列表。
容量 0 时底层数组是空的。
第一次 `Add` 把容量变成 4，和 `List<int>` 在这一 SDK 上的第一步一样。
构造时传入 8，第一次 `Add` 之后容量仍是 8。
预留已经够，就不该再分配。

`At` 读已经放入的元素。
下标小于 0 或大于等于 `Count`，抛 `ArgumentOutOfRangeException`。
它不是索引器。
练习桩不能带有方法体的访问器，所以读取写成方法。
用法和索引器一样：先检查范围，再返回槽里的值。

`GetEnumerator` 返回结构体。
`foreach` 会调用这个公开方法，而不会先把枚举器装进 `IEnumerator<int>`。
把袋子转换成 `IEnumerable<int>` 再 `foreach`，走的是接口方法，结构体被装箱。
测试在预热之后比较这两条路的分配。
接口那条必须更多。
这不是「结构体永远更快」的证明。
它只说明：公开的 `GetEnumerator` 返回结构体时，直接 `foreach` 可以不分配枚举器对象。

枚举器记住构造时的版本。
`Add` 增加版本。
下一次 `MoveNext` 抛 `InvalidOperationException`，消息是集合已被修改。
这和 `List<T>` 的时机相同：不是 `Add` 那一行抛，是再要下一个元素时抛。

## LRU

[`LruCache<TKey, TValue>`](../../../exercises/ch03/LruCache.cs) 用字典加双向链表。
字典负责 O(1) 查找。
链表负责谁最久没被用到。
容量小于 1 抛 `ArgumentOutOfRangeException`。
容量为 1 时，第二次 `Set` 把前一个键赶出去。

`TryGet` 命中会把节点移到最近使用的一端。
容量 2，放入 `a`、`b`，再 `TryGet(a)`，然后放入 `c`，被赶走的是 `b`。
`Contains` 不更新这个顺序。
同样的序列里如果只 `Contains(a)`，被赶走的是 `a`。
`Set` 已有的键只改值，个数不变，并把这个键变成最近使用的。
引用类型的 null 键抛 `ArgumentNullException`。
找不到时 `TryGet` 返回 false，不改变现有顺序。

## 延迟的批和窗

[`LazyOps`](../../../exercises/ch03/LazyOps.cs) 是三个自己写的运算符。
`Batch` 按大小切开，最后一组可以更短。
`Window` 是滑动窗口，源比窗口短时一个窗口都不产出。
`Scan` 产出每个元素之后的累加值，不产出初始种子。
空源的 `Scan` 是空序列。
参数错误在调用时抛。
源在 `GetEnumerator` 里抛，要等真正枚举才发生。
`Scan` 的函数在第二次元素上抛时，第一个累加值已经拿到了。

返回的数组是新的。
改掉上一组的第 0 个元素，不会影响下一次枚举重新算出来的那一组。
复用同一个缓冲区再 `yield`，调用方会看见所有组都变成最后一组的内容。

## 三条星号各自卡什么

`IntBag` 卡版本和枚举器的形状。
直接 `foreach` 的分配少于先转成 `IEnumerable<int>` 再 `foreach`。
在循环里 `Add`，下一次迭代抛 `InvalidOperationException`。
`At(2)` 在只有两个元素时抛 `ArgumentOutOfRangeException`。
负数下标同样抛。

`LruCache` 卡「谁被看成最近使用」。
容量 2，`Set a`、`Set b`、`TryGet a`、`Set c`，`b` 不在，`a` 和 `c` 在。
把 `TryGet` 换成 `Contains`，离开的变成 `a`。
`Set a` 两次只改变值，`Count` 仍是 1，随后挤掉的是另一个键。
未命中的 `TryGet` 之后，挤掉的仍是最早的那个。
容量 0 在构造时抛。

`Batch([1, 2, 3], 2)` 得到 `[1, 2]` 和 `[3]`。
`[1, 2, 3, 4]` 则是两组满的，没有短尾巴。
`Window([1], 2)` 是空。
`Window([1, 2, 3], 3)` 只有一帧。
`Scan([1, 2, 3], 0, +)` 是 1、3、6。
改掉已返回数组的元素，下一次重新枚举仍得到原来的第一组。
源的 `GetEnumerator` 若抛，调用 `Batch` 时还没抛，枚举第一组时才抛。

## 检查点

1. 为什么 `foreach (IntBag)` 可以不分配枚举器？
2. `Contains` 和 `TryGet` 对 LRU 顺序的差别是什么？
3. `Window` 在源更短时为什么是空的？
4. `Scan` 为什么不把种子当作第一个元素？

<details>
<summary>答案</summary>

1. 公开的 `GetEnumerator` 返回结构体。`foreach` 直接用它，不经过接口装箱。
2. `TryGet` 命中会把键变成最近使用的。`Contains` 只查找，不移动节点。
3. 滑动窗口只有凑满 `size` 个才产出。凑不满就结束。
4. 合同是「每个元素处理之后的累加值」。空源没有元素，所以没有输出。种子只是起点。

</details>

练习：[IntBag](../../../exercises/ch03/IntBag.cs)、[LruCache](../../../exercises/ch03/LruCache.cs)、[LazyOps](../../../exercises/ch03/LazyOps.cs)。
