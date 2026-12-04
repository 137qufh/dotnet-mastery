# 控制流

`if` 的条件必须是 `bool`。
C# 不会把 `0` 当成假。
这让一类从 C 带来的笔误直接变成编译错误，而不是在运行时走错分支。
循环和 `break` 则决定你在嵌套里能跳多远。
不带标签时，只能跳最内层。
C# 15 允许你点名外层。

## 分支是在排除状态

[`Decisions.Grade`](../../../exercises/ch01/Decisions.cs) 看起来像一张表，实际是一串互斥的区间：

```csharp
if (score < 0 || score > 100) throw new ArgumentOutOfRangeException(nameof(score));
if (score >= 90) return "A";
if (score >= 80) return "B";
```

90 和 100 是 A，89 是 B，60 是 D，59 和 0 是 F。小于 0 或大于 100 不是「F」，而是调用者破坏了契约。边界要各测一格。差一格就是另一档。只测 95 和 50 的实现，会在 90 和 89 上写反。

`FizzBuzz` 只接受 1 到 100。
15 的倍数必须先判断。
先判断 3，15 会变成 `Fizz`。
其余数字用不变文化的十进制，不要依赖 `ToString()` 的当前文化。
整数通常不加千分位，这个要求仍然要写上，因为下一课的格式化会说明为什么「通常」不够。

## 标签指向哪一层

不带标签的 `break` 和 `continue` 只作用于最内层循环。
C# 15 允许 `continue outer` 和 `break outer`。
标签写在那一层 `for`、`while`、`foreach` 或 `switch` **语句**前面：

```csharp
outer: for (int row = 0; row < 3; row++)
{
    for (int column = 0; column < 3; column++)
    {
        if (row == 1 && column == 0) continue outer;
        if (row == 2 && column == 1) break outer;
        hits++;
    }
}
```

把这个循环数完：

1. 第 0 行三格都加，`hits` 变成 3。
2. 第 1 行第一格就 `continue outer`，这一行其余格子不做。
3. 第 2 行第一格加到 4，第二格 `break outer`，外层结束。

示例断言结果是 4。
以前的写法是布尔旗标，每一层都要记得检查。
标签把目标写在跳转上。
没有标签时，行为仍只作用于最内层。
不要用标签跳进另一层循环的中间。
标签只命名已经包围你的那一层。

## foreach 给你的是元素，不是槽位

`foreach` 在数组上从下标 0 走到 `Length - 1`。
循环变量是元素的副本（值类型）或引用的副本（引用类型）。
给循环变量赋值，不会写回数组槽位。
要改槽位，用 `for` 和下标。

```csharp
int[] values = { 1, 2, 3 };
foreach (int value in values)
{
    // value = 0; 改的是副本，即使能编译，数组也不变
}
```

对 `int` 来说赋值给循环变量甚至可能是非法的，取决于它是不是迭代变量。
不要靠这个来更新数组。

## switch 语句先停在这里

本章先用 `if`。
`switch` 语句按常量分支，每个分支以 `break` 结束，不允许像 C 那样跌落。
模式匹配的 `switch` 表达式在下一课。
现在能读懂下面这段就够：

```csharp
switch (n)
{
    case 1:
        return "one";
    default:
        return "other";
}
```

表达式形式能编译，不是秘密。
下一课才解释臂的顺序和穷尽。

## 检查点

1. 为什么 15 必须在 3 之前判断？
2. 上面那个双重循环的 `hits` 为什么是 4 不是 9？
3. `foreach` 为什么不适合用来把数组每个元素改成 0？
4. 标签能不能跳进另一层循环的中部？

<details>
<summary>答案</summary>

1. 15 同时是 3 和 5 的倍数。先判断 3 会得到 `Fizz`。
2. 第 1 行被 `continue outer` 整行跳过，第 2 行在第二格离开。只加了 4 次。
3. 循环变量不是槽位。改它不写回数组。
4. 不能。它只命名包围当前语句的那一层。

</details>

练习：[Decisions](../../../exercises/ch01/Decisions.cs)。
