# 控制流

`if` 的条件是 `bool`。C# 不会把 `0` 当成假。这让一类 C 语言里的笔误直接变成编译错误。

## 循环和标签

`for`、`while`、`foreach` 里，不带标签的 `break` 和 `continue` 只作用于最内层循环。C# 15 允许写成 `continue outer`、`break outer`，标签写在那一层 `for` / `while` / `foreach` 或 `switch` 语句前面：

```csharp
outer: for (int row = 0; row < 3; row++)
{
    for (int column = 0; column < 3; column++)
    {
        if (row == 1 && column == 0)
        {
            continue outer;
        }

        if (row == 2 && column == 1)
        {
            break outer;
        }
    }
}
```

示例里这个循环的计数是 4：第 0 行三格都算，第 1 行在第一格就跳到下一行，第 2 行算一格然后离开整个外层。以前的写法是布尔旗标或者 `goto`。旗标能用，但每一层都要记得检查。标签把目标写在跳转上。没有标签时，行为和过去一样，仍然只作用于最内层。

`foreach` 在数组上按索引从 0 走到 `Length - 1`。它给你的是元素的副本（值类型）或引用的副本（引用类型）。循环变量本身不能赋值去改数组槽位。要改槽位，用 `for` 和下标。

## switch 语句

本章的 `switch` 是语句：按常量分支，`break` 阻止跌落。模式匹配的 `switch` 表达式、属性模式、关系模式放在类型系统那一章。现在能读懂 `switch (n) { case 1: ... break; default: ... break; }` 就够。表达式形式能编译，不是秘密，只是还没到解释穷尽性的时候。

## 成绩和 FizzBuzz

[`Decisions`](../../../exercises/ch01/Decisions.cs) 是这种分支的练习，不是面试题收藏。

`Grade`：100 和 90 是 A，89 是 B，60 是 D，59 是 F，0 是 F。小于 0 或大于 100 抛 `ArgumentOutOfRangeException`。边界要测，因为差一格就是另一档。

`FizzBuzz` 只接受 1 到 100。15 的倍数是 `FizzBuzz`，先判断它，否则 15 会先被 3 吃掉。其余数字用不变文化的十进制，不要依赖当前文化的 `ToString()`。
