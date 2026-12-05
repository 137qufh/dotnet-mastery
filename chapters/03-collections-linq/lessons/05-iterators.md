# 迭代器

带 `yield return` 的方法返回的是枚举器，不是已经算完的数组。
方法被调用时，方法体还没有开始跑。
第一次 `MoveNext` 才从开头执行到第一个 `yield return`。
下一次 `MoveNext` 从那个 `yield` 的下一行继续。

## 从哪一行开始

示例里的 `Boom`：

```csharp
yield return 1;
throw new InvalidOperationException("later");
```

拿到枚举器不会抛。
第一次 `MoveNext` 得到 1。
第二次抛 `InvalidOperationException`。
[`Iterators.FailAfter`](../../../exercises/ch03/Iterators.cs) 把这件事写成练习。
`FailAfter(2)` 先产出 0 和 1，再抛。
`FailAfter(0)` 第一次 `MoveNext` 就抛。
负数在调用 [`FailAfter`](../../../exercises/ch03/Iterators.cs) 时就抛 `ArgumentOutOfRangeException`，因为那个检查写在 `yield` 之前的外层方法里。

[`Range`](../../../exercises/ch03/Iterators.cs) 同样把 `count < 0` 放在外层。
合法的范围才进入带 `yield` 的私有方法。
`Range(3, 3)` 是 3、4、5。
`Range(-1, 2)` 是 -1、0。
`Range(int.MaxValue, 2)` 第一次得到 `int.MaxValue`，下一次 `checked` 加法抛 `OverflowException`。
溢出发生在枚举时，不是在构造序列时。
如果有人先 `new int[count]` 再填，`count` 很大时会立刻分配。
迭代器只记住起点和剩余次数。

## finally 在 Dispose 时跑

```csharp
try
{
    log.Add("start");
    yield return 1;
}
finally
{
    log.Add("finally");
}
```

调用这个方法，日志还是空的。
第一次 `MoveNext` 之后，日志里只有 `start`。
`Dispose` 之后才出现 `finally`。
`foreach` 在结束时会 `Dispose`，循环体里抛异常也会。
测试断言了 `start` 然后 `finally`。
不 `Dispose` 就丢掉枚举器，`finally` 可以一直不跑。
文件、锁、计数器因此要放在 `foreach` 里，不要只 `GetEnumerator` 然后忘记释放。

## 不要把 yield 写成已完成的列表

`yield return` 看起来像 `Add`。
它不是。
调用方如果只保存 `IEnumerable<int>` 而不枚举，循环体一次都不执行。
调用方枚举两次，循环体就执行两次。
下一课专门看第二次枚举看见什么。

迭代器也有版本问题。
你在 `yield` 的循环里修改正在 `foreach` 的 `List<T>`，下一次 `MoveNext` 抛 `InvalidOperationException`。
那是列表的枚举器，不是你自己的 `yield`。
两层叠在一起时，先看里面那层为什么停。

## 参数检查放在哪一层

`Range` 和 `FailAfter` 都是两层。
外层检查参数，返回内层的迭代器。
内层才 `yield`。
如果把 `if (count < 0) throw` 写进内层，调用 `Range(0, -1)` 不会抛。
要等第一次 `MoveNext` 才抛。
测试调用的是外层，并且不枚举，就要求立刻抛 `ArgumentOutOfRangeException`。

`Range(int.MaxValue, 2)` 必须能把枚举器拿回来。
第一次 `MoveNext` 的当前值是 `int.MaxValue`。
第二次才溢出。
若有人写成 `new int[count]`，这里不会溢出，但会按 `count` 分配。
这个重载的 `count` 只有 2，分配测不出来。
合同仍是：不要为了产出两个整数先分配数组。

`FailAfter(0)` 没有成功的 `yield`。
`First()` 会看见 `InvalidOperationException`，不是「序列为空」的另一种异常。
空和失败仍要分开。
`Range(5, 0)` 才是空，`ToArray` 得到长度 0。

## 检查点

1. `yield` 方法返回之后，方法体执行了没有？
2. `FailAfter(2)` 的异常发生在第几次 `MoveNext`？
3. `finally` 在什么时候跑？
4. 为什么 `count < 0` 要写在带 `yield` 的方法外面？

<details>
<summary>答案</summary>

1. 没有。第一次 `MoveNext` 才开始。
2. 第三次。前两次分别得到 0 和 1。
3. 枚举器被 `Dispose` 的时候。`foreach` 会做这件事，包括循环体抛异常的时候。
4. 写在里面会变成枚举时才抛。参数错误应该在调用那一行就拒绝。

</details>

练习：[Iterators](../../../exercises/ch03/Iterators.cs)。
