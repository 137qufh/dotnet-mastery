# 数组

数组是一块连续的元素。
下标是偏移，不是搜索。
`int[]` 的每个槽是 4 字节，挨在一起。
变量里放的是引用。
`int[] alias = source` 之后，两边改的是同一块内存。
这一课的练习因此总是返回新数组。

## 复制一块，而不是交出原数组

```csharp
var copy = new int[count];
Array.Copy(source, start, copy, 0, count);
```

[`Arrays.CopyRange`](../../../exercises/ch03/Arrays.cs) 用的就是这个。
`[1, 2, 3, 4]` 从下标 1 复制 2 个，得到 `[2, 3]`。
改复制品的第 0 个，源的下标 1 仍是 2。
起点或长度越界抛 `ArgumentOutOfRangeException`。
长度为 0 得到空数组，不是 null。
null 源抛 `ArgumentNullException`。

`Array.Resize` 不是把原来那块拉长。
示例把长度为 3 的数组扩到 5。
`ReferenceEquals` 为假。
旧数组长度仍是 3。
新数组前 3 个是原来的值，多出来的槽是 0。
如果你拿着旧引用，你看不见新长度。

## 反转、旋转、铺平

[`ReverseCopy`](../../../exercises/ch03/Arrays.cs) 写下标 `Length - 1 - i`。
源数组的顺序不动。
单元素数组的反转就是它自己。
空数组得到空数组。

[`RotateLeft`](../../../exercises/ch03/Arrays.cs) 把偏移对长度取余。
`[1, 2, 3, 4]` 左移 1 是 `[2, 3, 4, 1]`。
偏移 5 和偏移 1 相同。
偏移等于长度，结果与源的值相同，但是另一块数组。
负偏移先加回一个长度，所以 -1 变成右移 1：`[4, 1, 2, 3]`。
空数组没有余数可取，直接返回空复制。

[`Flatten`](../../../exercises/ch03/Arrays.cs) 先数总长度，再按行 `Array.Copy`。
`[[1, 2], [3], []]` 得到 `[1, 2, 3]`。
某一行是 null，抛 `ArgumentException`。
不要在循环里对结果数组反复 `Resize`。
那会按行数复制已经写过的前缀。

[`LastIndexOf`](../../../exercises/ch03/Arrays.cs) 从末尾往前扫。
`[1, 2, 1]` 里找 1，下标是 2。
找不到是 -1。
空数组也是 -1，不是抛异常。

## 越界和默认值

读 `source[source.Length]` 抛 `IndexOutOfRangeException`。
这和 `ArgumentOutOfRangeException` 不是同一种。
前者是下标运算符自己检查的。
后者是练习在调用 `Array.Copy` 之前拒绝非法窗口。
不要等 `Array.Copy` 抛一个更难读的异常。

`new int[5]` 的每个槽是 0。
引用类型数组的槽是 null。
`Array.Resize` 扩出来的 `int` 槽因此是 0。
示例断言了新数组下标 3 是 0。
这不是「未初始化的垃圾」。
运行时把新数组清零。

锯齿数组 `int[][]` 是数组的数组。
每一行的长度可以不同，行本身还可以是 null。
矩形数组 `int[,]` 是一块二维存储，每一行等长，也不能缺行。
锻坊的标签列表长短不一，用锯齿数组或 `List`。
这一课的 `Flatten` 接受锯齿数组，是因为报表里的分组本来就不等长。

第 1 章见过数组协变：`string[]` 可以当成 `object[]`，写入整数时抛 `ArrayTypeMismatchException`。
那是早期的漏洞。
新代码不要靠它。
泛型 `List<string>` 根本不会把这次写入留到运行时。

## 和 List 的差别先放在这里

数组的长度创建之后不变。
要更长的存储，就分配新数组。
`List<int>` 把这件事藏在容量里。
下一课测量那次增长。
数组适合长度已知、不再插入到中间的数据。
日志报表的一页结果就是这样一块。

## 检查点

1. `int[] alias = source` 之后改 `alias[0]`，`source[0]` 为什么会变？
2. `Array.Resize` 之后旧变量的 `Length` 是多少？
3. 左移偏移等于长度时，返回值和源是不是同一引用？
4. 为什么铺平之前要先算总长度？

<details>
<summary>答案</summary>

1. 赋值复制的是数组引用。两个变量指向同一块元素。
2. 仍是原来的长度。`Resize` 把新数组写回你传入的那个变量，旧引用不变。
3. 不是。练习返回新数组。值可以相同。
4. 一次分配刚好的结果。按行扩容会反复复制已经写下的前缀。

</details>

练习：[Arrays](../../../exercises/ch03/Arrays.cs)。
示例：[QueryDemo](../examples/QueryDemo/Program.cs) 断言了 `Resize` 的新数组。
