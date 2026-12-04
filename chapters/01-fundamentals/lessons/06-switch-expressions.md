# switch 表达式和基本模式

`switch` 语句是一串命令：匹配到一个 case，执行，再 `break`。
`switch` 表达式是一个值：每个臂产生结果，整个表达式就是那个结果。
编译器还要求臂把你列出的情况盖住。
盖不住，它会警告。
在这个仓库里警告是错误，所以盖不住就编不过。

## 三个区域

[`Patterns.Sign`](../../../exercises/ch01/Patterns.cs)：

```csharp
return value switch
{
    0 => "zero",
    > 0 => "positive",
    _ => "negative",
};
```

臂按书写顺序尝试。
`0` 比 `> 0` 更具体，写在前面。
丢弃臂 `_` 接住剩下的负数。
没有丢弃臂时，编译器会认为负数没有被处理。
这就是表达式比语句多出来的那一点：它推动你把「剩下的情况」写成可见的臂，而不是掉进一个空的 `default` 却忘了返回。

`int.MinValue` 走 `_`，结果是 `"negative"`。
不要为它单写一臂，除非它的业务含义不同。

## 区间用关系模式

HTTP 状态码的分类是区间，不是五个常量：

```csharp
return code switch
{
    >= 100 and <= 199 => "informational",
    >= 200 and <= 299 => "success",
    >= 300 and <= 399 => "redirect",
    >= 400 and <= 499 => "client",
    >= 500 and <= 599 => "server",
    _ => throw new ArgumentOutOfRangeException(nameof(code)),
};
```

`and` 把两个关系收成一个臂。
100 和 199 是 informational，200 是 success，404 是 client，599 是 server。
99 和 600 落到 `_`，抛 `ArgumentOutOfRangeException`。
抛在丢弃臂里是故意的：这些整数存在，但它们不是这个函数接受的状态码。
编译器只能知道「所有 int 都被某条臂接住」。
它不知道 99 在业务上无意义。
那一部分要你写。

如果你把 `_` 写成 `"unknown"`，函数就不再拒绝坏输入。
测试要的是异常。
返回一个魔法字符串会把错误推迟到调用者忘了检查的那一天。

## 类型模式只看一眼

```csharp
static string Classify(object? value) => value switch
{
    null => "null",
    int => "int",
    string => "string",
    _ => "other",
};
```

这是类型模式的最小形式。
`int` 臂匹配装箱之后的整数。
更细的属性模式、位置模式、联合类型的穷尽，留到类型系统。
现在要会的是：臂的顺序就是尝试顺序，丢弃臂是你承认的其余情况。

## 和 if 的关系

`Sign` 用 `if` 也能写对。
表达式的好处是每个臂都是一个值，漏掉 `return` 的那种语句结构不会出现。
坏处是臂一多就难读。
超过一屏时，回到语句，或者拆函数。
不要为了「新语法」把十个副作用塞进臂里。
臂上适合表达式。
循环和赋值仍用语句。

## 检查点

1. 为什么 `0` 要写在 `> 0` 前面？
2. `_` 接住的是什么？
3. 99 为什么不能返回 `"unknown"` 来凑合？
4. `switch` 表达式保证了什么，没有保证什么？

<details>
<summary>答案</summary>

1. 臂按顺序尝试。0 同时不满足「大于 0」。写反不会错，但更具体的常量放前面，读的人先看见例外。
2. 前面的臂没有接住的值。在 `Sign` 里就是负数。
3. 契约是拒绝。魔法字符串让调用者必须再做一次判断，而且容易忘。
4. 它保证每个臂都产生值，并且在你列出的模式之外有一个可见的去处。它不保证这个去处在业务上是合法输入。

</details>

练习：[Patterns](../../../exercises/ch01/Patterns.cs)。
