# 赋值和参数上的值与引用

前面分开看过 `int` 的赋值、`Box` 的赋值、`ref` 的地址。
这一课把它们放在同一张表上。
类型系统那一章会解释这些东西住在哪里。
现在先把「谁被复制了」说准。

## 四行实验

示例里有这四行的结果：

```csharp
int copied = 1;
int other = copied;
other = 2;          // copied 仍是 1

var box = new Box { Value = 1 };
Box same = box;
same.Value = 2;     // box.Value 是 2
```

`int` 复制的是 32 位。
`Box` 复制的是引用。
`same.Value = 2` 没有给 `same` 赋一个新对象，它修改了两边共同指向的那个对象。

参数重复这件事：

```csharp
void ByValue(int n) { n = 2; }          // 调用者的变量不变
void ByRef(ref int n) { n = 2; }        // 调用者的变量变成 2
void ByValueBox(Box b) { b.Value = 2; } // 调用者看见 Value 变成 2
void Replace(Box b) { b = new Box(); }  // 调用者的变量仍指向原来的对象
```

第三行最容易和第四行搞混。
按值传递 `Box` 时，复制的是引用。
通过这个引用改字段，调用者看得见，因为对象没换。
给参数变量赋一个新对象，只改了方法里的那份引用副本。
调用者的变量不动。
要让调用者的变量指向新对象，参数必须是 `ref Box`。

`Swap` 用 `ref int`，因为要改的是调用者的变量本身，不是变量指向的东西。
`int` 没有「指向的东西」。

## 数组是引用

`int[] a = b` 之后，`a[0] = 1` 也会改到 `b[0]`。
`RotateLeft` 因此分配新数组。
偏移为 0 也要复制。
否则「旋转 0 格」会把内部存储交出去。

矩形数组变量同样是引用。
`FlattenRowMajor` 返回新的一维数组，不把内部表格交出去。
日志的 `Entries` 和 `Tags` 是同一条纪律。

## 字符串是引用，但是不可变

`string` 是引用类型。
`string alias = original` 复制引用。
因为没有方法能改那个对象的内容，所以这份共享观察不到「通过别名修改」。
`+=` 是换了一个新对象。
人们因此觉得字符串像值。
它不是值类型。
`ReferenceEquals` 能把共享证明出来，驻留那一课已经做了。

## 不要用可变结构体来躲开这些规则

可变 `struct` 在复制时有时像 `int`，在通过属性返回时又会复制出一份你改不到的东西。
本章不使用它。
需要共享和身份，用 `class`。
需要一份小的独立数据，等类型系统那一章再谈只读结构体。

## 检查点

1. `ByValueBox` 改 `Value`，调用者为什么看得见？
2. `Replace` 为什么看不见？
3. `RotateLeft(..., 0)` 为什么仍要新数组？
4. 字符串不可变，为什么它仍然是引用类型？

<details>
<summary>答案</summary>

1. 复制的是引用，两边指向同一个对象。改字段就是改那个对象。
2. 赋值只替换了方法里的引用副本。调用者的变量没被替换。
3. 否则返回的是内部存储，调用者可以改到它。
4. 变量里放的是引用。不可变只是没有修改内容的操作，不是「按值复制全部字符」。

</details>

练习：[Calls.Swap](../../../exercises/ch01/Calls.cs)、[Sequences.RotateLeft](../../../exercises/ch01/Sequences.cs)、[JournalEntry](../../../exercises/ch01/JournalEntry.cs)。
## 旋转 0 格仍要复制

`RotateLeft(new[] { 1, 2, 3 }, 0)` 的内容仍是 `{ 1, 2, 3 }`。
返回值的引用必须不同于输入。
测试用 `Assert.NotSame` 锁住。
若实现在偏移为 0 时 `return values`，内容测试仍通过，引用测试失败。
这就是副本纪律和「结果看起来一样」的差别。
`Entries` 和 `Tags` 用的是同一条测试。
`string` 的 `+=` 看起来像改内容。
它是给变量换了一个新引用。
旧字符串如果还有别名，别名不变。
这和 `Box` 的字段赋值相反：字段赋值不换引用，所以别名看得见。
两种「变了」不要用同一个词。
