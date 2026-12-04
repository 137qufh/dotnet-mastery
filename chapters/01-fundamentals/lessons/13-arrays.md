# 数组、多维、交错

数组是固定长度的一块同类型元素。
`new int[3]` 的三个槽位是 0。
长度在创建时确定。
变量里存的是引用：`int[] a = b` 之后，两边看同一块元素。
要把内容留下一份，就分配新数组并逐个复制。

## 一维

[`RotateLeft`](../../../exercises/ch01/Sequences.cs) 返回新数组，不改输入。
偏移按长度取模。
`%` 向零截断，负偏移的余数是负的，要加回长度才得到「向左多少格」。

```text
[1,2,3] 向左 1  => [2,3,1]
[1,2,3] 向左 -1 => [3,1,2]
```

偏移 0 也返回副本，而不是原引用。
调用者随后修改返回值时，不能改到输入。
空数组返回空数组。

## 矩形和交错不是一种形状

```csharp
int[,] rect = new int[2, 3];
int[][] jagged = new int[2][];
jagged[0] = new int[1];
jagged[1] = new int[4];
```

`rect.Length` 是 6，`Rank` 是 2。
每一行的列数相同。
`jagged[0].Length` 是 1，`jagged[1].Length` 是 4。
交错数组是「数组的数组」，行可以缺席，也可以长短不同。
矩形数组是一块连续的表格。

[`Grids.Sum`](../../../exercises/ch01/Grids.cs) 和 `FlattenRowMajor` 针对矩形。
行优先意味着：

```text
1 2 3
4 5 6
```

拉平后是 `1, 2, 3, 4, 5, 6`。
下标是 `row * 列数 + column`。
0 行的网格和是 0，拉平是空数组，不是 `null`。
`null` 网格抛 `ArgumentNullException`。

不要用交错数组去假装矩形。
调用者若只分配了第一行，第二行是 `null`，你的双重循环会在解引用时失败。
矩形数组没有「某一行是 null」这回事。

## 协方差是个洞

```csharp
string[] one = new string[1];
object[] asObjects = one;
asObjects[0] = 1; // ArrayTypeMismatchException
```

`string[]` 可以赋给 `object[]`。
这是数组从早期就有的协变。
写入时运行时发现槽位其实是 `string`。
编译器允许赋值，因为类型系统当年放行了。
示例断言会抛 `ArrayTypeMismatchException`。
泛型在下一章可以把这个洞收窄。
数组收不了。
能赋给 `object[]` 不表示可以装任意对象。

## 日志为什么还用数组

`WorkJournal` 每次 `Add` 都分配 `Length + 1` 的新数组并复制。
这很笨。
`List<T>` 按容量成倍增长，把复制摊薄。
先看见每次复制，第 3 章的 `List<T>` 才是在解决你遇到过的问题。
解答里写了这句话。
自检不允许在第 0、1 章的解答里用 LINQ 躲开这个循环。

## 检查点

1. 负偏移为什么不能直接 `%` 之后就用？
2. 矩形数组和交错数组在「某一行不存在」这件事上差在哪？
3. 行优先拉平时，下标公式是什么？
4. 数组协变在什么时候才失败？

<details>
<summary>答案</summary>

1. C# 的 `%` 向零截断，负余数仍是负的。要加回长度才落在 `0..Length-1`。
2. 交错数组的某一行可以是 `null` 或另一种长度。矩形数组的每一行都在，列数相同。
3. `row * 列数 + column`。
4. 写入一个不兼容的元素时，运行时抛 `ArrayTypeMismatchException`。赋值本身可以编译。

</details>

练习：[Sequences.RotateLeft](../../../exercises/ch01/Sequences.cs)、[Grids](../../../exercises/ch01/Grids.cs)。
## 0 行也是一张表

`new int[0, 3]` 的行数是 0，列数是 3。
`Length` 是 0。
`Sum` 的双重循环不进入，结果 0。
`FlattenRowMajor` 分配长度为 0 的数组。
它不是 null。
调用者可以安全地读 `Length`。
若实现在 0 行时返回 null，测试失败。
矩形数组没有「行是 null」的状态，空表仍然是表。
