# 类、构造函数、属性

类把数据和操作收成一个名字。
构造函数负责「从这个时刻起，不变量成立」。
做不到就抛，不要返回一个结束位置在开始位置之前的区间，再让别人记得检查。

## Interval

```csharp
public Interval(int start, int end)
{
    if (end < start)
    {
        throw new ArgumentException("End is before start.", nameof(end));
    }

    Start = start;
    End = end;
    Count = (long)end - start + 1;
}
```

`Start` 和 `End` 是闭区间。
`Contains` 用 `>=` 和 `<=`。
`Count` 是包含两端的整数个数，类型是 `long`。
`int.MinValue` 到 `int.MaxValue` 一共 `4294967296` 个数，装不进 `int`，装得进 `long`。
用 `int` 做个数会在全范围内溢出。
这和平均值那一课是同一个教训：结果类型要装得下结果。

字段保持私有。
外面要读，就用属性。
自动属性 `{ get; }` 的值在构造函数里设定。
构造函数若总是抛，编译器不要求你给属性赋值，因为没有任何成功返回的路径。
练习里的桩就是这样。
解答里的构造函数必须在成功路径上写完三个属性。

`sealed` 表示没有把这个类设计成基类。
本章的类型都是 `sealed`。
继承要等有了真正的扩展故事。
不为每个名词配一个子类。

## 对象初始化器只是语法

```csharp
var box = new Box { Value = 1 };
```

这是先调用构造函数，再给属性赋值。
它不绕过构造函数。
如果构造函数已经拒绝了非法状态，初始化器不能把对象救回来。
`Box` 的 `Value` 有 setter，所以初始化器能写。
`Interval` 的属性只有 getter，初始化器不能在构造之后改 `Start`。
那是故意的。
区间的端点变了，`Count` 也必须变。
两个属性分开设，会有一个时刻对不上。
要改端点，就构造一个新的 `Interval`。

## 日志条目是同一条规则

`JournalEntry` 在构造时检查标题和标签，通过之后不再提供 setter。
`WorkJournal.Rename` 构造一个新条目放回原位置，而不是把 `Title` 设成可写。
位置是历史顺序。
改标题不应该把条目挪到末尾，也不应该让标签属性在半路变成另一个数组。

属性若每次返回内部数组，调用者转回 `string[]` 就能改掉对象里面的数据。
`Tags` 因此每次返回副本。
测试用两次取出的引用不相等来锁住这件事。

## 检查点

1. 为什么 `Count` 是 `long`？
2. 只有 getter 的属性，初始化器还能写吗？
3. 为什么 `Rename` 不把 `Title` 做成可写属性？
4. 桩的构造函数为什么可以不给属性赋值？

<details>
<summary>答案</summary>

1. 全 `int` 范围的闭区间个数是 `2^32`，超过 `int`。
2. 不能。初始化器是构造之后的赋值，没有 setter 就没有赋值。
3. 标题和标签必须一起满足不变量。单独设标题会留下一个没检查的中间状态。
4. 它总是抛。没有成功返回的路径，明确赋值和可空分析都不要求那些属性有值。

</details>

练习：[Interval](../../../exercises/ch01/Interval.cs)，然后是 [日志项目](18-project-journal.md)。
## 全范围的个数

`start = int.MinValue`，`end = int.MaxValue`。
`(long)end - start + 1` 先把 `end` 提升，减法在 `long` 里进行。
结果是 `4294967296`。
用 `int` 计算 `end - start` 会溢出。
`Contains(int.MinValue)` 和 `Contains(int.MaxValue)` 都应为真，因为区间是闭的。
`new Interval(2, 1)` 抛 `ArgumentException`，参数名是 `end`。
对象不会以 `Start > End` 的状态存在。
属性只有 getter 时，成功路径必须在构造函数里写完。
桩的构造函数总是抛，所以没有成功路径，自动属性可以不被赋值。
解答一旦改成真正的构造函数，漏写 `Count` 会在可空或明确赋值上失败，或者 `Count` 保持 0，全范围测试失败。
`sealed` 阻止别人在别的程序集里派生并破坏「端点不可变」。
本章没有需要扩展的类型，所以全部密封。
