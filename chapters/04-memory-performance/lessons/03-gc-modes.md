# 固定对象堆，以及两种 GC

从 .NET 5 起，被固定住的对象有自己的堆（POH）。
固定是为了把地址交给非托管代码，或交给 `fixed`。
如果这些对象混在第 0 代里，压缩时就不能搬走它们，碎片会留在经常回收的那一代。

## 测到的槽

`GC.GetGCMemoryInfo().GenerationInfo` 在 SDK 11.0.100 上有 5 个槽。
文档的顺序是第 0 代、第 1 代、第 2 代、大对象堆、固定对象堆。
在一个还没有大对象段的进程里，留住一个 200,000 字节的数组再强制回收，下标 3 的 `SizeAfterBytes` 会按这块数组增长。
再留住一个 `GC.AllocateArray<byte>(256, pinned: true)`，下标 4 也会变大。
`SizeAfterBytes` 是段在回收之后的大小，不是「这一次 new 了多少」。
进程里已经有一条够大的大对象段时，再放进 200,000 字节不一定让这个数字增加 200,000。
Windows 上的测试进程就是这样。
所以练习不把段的增长写成断言。
稳定的观察是 `GetGeneration`：分界以上的数组是 2，固定的小数组也是 2，普通小数组不是。

`new byte[64]` 的代是 0。
`GC.AllocateArray<byte>(64, pinned: true)` 的代是 2。
小，但是被固定，就不会进第 0 代。
`GetGeneration` 仍然返回 2，所以不能用这个数字区分大对象堆和固定对象堆。
要分，得看 `GenerationInfo` 的后两个槽，并且对象必须还活着。
回收之后再量，死对象的字节不会留在 `SizeAfterBytes` 里。

## Workstation 和 Server

`GCSettings.IsServerGC` 在写这些测量的进程里是 `false`。
`LatencyMode` 是 `Interactive`。
示例把这两个值打出来，但不把它们写进失败条件。
GitHub 的 Windows 运行器不保证用同一种 GC。
测试如果断言「必须是 Workstation」，会在另一种宿主上无故失败。

Server GC 为每个堆核准备独立的堆，吞吐更好，内存占用更高。
Workstation GC 是默认的工作站模式，更在意交互停顿。
切换要靠运行时配置或环境变量，不是靠一两个测试。
这一章不切换。
你要知道的是：代的编号和大对象的阈值不会因为换了模式就改掉，但停顿的分布会变。
读基准时先看进程是哪一种 GC，再比较两个算法。

[`GcModes.LatencyMode`](../../../exercises/ch04/GcModes.cs) 只要求名字非空。
[`GenerationSlotCount`](../../../exercises/ch04/GcModes.cs) 必须是 5。
这是这一 SDK 上稳定的结构，不是某一次回收的字节数。

## 检查点

1. 为什么一个 64 字节的固定数组不是第 0 代？
2. `GetGeneration` 能不能区分大对象堆和固定对象堆？
3. `GenerationInfo` 的下标 3 和 4 各是什么？
4. 为什么测试不锁定 `IsServerGC`？

<details>
<summary>答案</summary>

1. 固定对象在固定对象堆上。小对象堆的第 0 代不收它。
2. 不能。两种堆上的对象都报告为 2。
3. 下标 3 是大对象堆，下标 4 是固定对象堆。长度一共是 5。
4. 宿主可以是 Workstation 或 Server。代的规则不依赖这个开关，测试也不该依赖某台机器的默认值。

</details>

练习：[GcModes](../../../exercises/ch04/GcModes.cs)。
