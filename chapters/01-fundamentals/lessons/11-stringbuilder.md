# StringBuilder

字符串不可变，所以循环里的 `+=` 每次都复制已经写过的前缀。
`StringBuilder` 持有一块可以追加的缓冲，结束时再 `ToString()` 拿出一个不可变字符串。
它不让字符串变成可变的。
它把「多次复制」换成「偶尔把缓冲搬到一块更大的地方」。

## 什么时候值得用

拼两三段，直接用 `+` 或插值。
编译器对少量 `+` 会生成一次拼接，你不会写出隐蔽的循环。
循环次数取决于输入时，用 `StringBuilder`。

[`Calls.Repeat`](../../../exercises/ch01/Calls.cs)：

```csharp
var builder = new StringBuilder(count);
for (int i = 0; i < count; i++)
{
    builder.Append(symbol);
}
return builder.ToString();
```

构造时传入 `count`，是在说「我知道最终大概要这么多字符」，减少缓冲增长的次数。
`count` 为 0 返回空字符串。
负数抛 `ArgumentOutOfRangeException`。
不要用 `Repeat` 去分配一个巨大的字符串来「预热」。
`count` 是调用者的责任，但你仍然要拒绝负数，否则循环的方向就错了。

[`JoinNonEmpty`](../../../exercises/ch01/TextMore.cs) 同样用缓冲。
每个部分先 `Trim`。
`null` 和空白跳过。
分隔符只出现在两个保留部分之间，不出现在开头或结尾。
全部跳过时返回空字符串，不是 `null`。
空字符串和 `null` 在调用者那边是两种状态。
这里的契约是「没有可见文本」，用空字符串表达。

## 它不是线程安全的容器

多个线程同时 `Append` 同一个 `StringBuilder`，缓冲会被写乱。
本章的日志也声明过自己不是线程安全的。
共享留到异步那一章。
现在不要加锁来假装已经解决。

## 和列表的关系

`StringBuilder` 内部就是一块会增长的存储，策略和以后要讲的 `List<T>` 同类：容量不够就分配更大的一块并复制。
日志内核故意用数组把复制摆在明处。
`StringBuilder` 把同样的策略藏进了类型，因为拼接文本时你关心的是结果，不是每一次翻倍。
知道里面有复制，才不会在已经是热点的地方再套一层循环 `+=`。

## 把 JoinNonEmpty 走完

输入是分隔符 `", "` 和数组 `{ " a ", null, "  ", "b" }`。

1. `" a "` Trim 之后是 `a`，保留。缓冲里现在只有 `a`。`any` 变成 true。
2. `null` 跳过。不追加分隔符。
3. `"  "` Trim 之后为空，跳过。
4. `"b"` 保留。因为前面已经有内容，先追加 `", "`，再追加 `b`。
5. 结果是 `a, b`。没有结尾逗号，也没有因为 null 留下双分隔符。

如果在第 2 步就把分隔符先写进缓冲，null 会变成 `a, , b`。
所以分隔符必须推迟到「下一次确实要写内容」的时候。
空结果不是 `null`。
调用者可以用 `Length == 0` 判断，不必再判空引用。

`Repeat('x', 3)` 更直：容量设成 3，追加三次，`ToString()`。
`Repeat('x', 0)` 循环不跑，`ToString()` 得到空字符串。
`Repeat('x', -1)` 在分配之前抛出。
如果先 `new StringBuilder(count)` 再检查负数，负数容量自己就会抛另一种异常，测试要的是 `ArgumentOutOfRangeException`，而且参数名是 `count`。
先检查。

## 检查点

1. 循环 `+=` 重复支付的是什么？
2. `new StringBuilder(count)` 的参数是在优化什么？
3. `JoinNonEmpty` 为什么不在末尾多一个分隔符？
4. `StringBuilder` 做成不可变字符串的那一步是哪一次调用？

<details>
<summary>答案</summary>

1. 已经写过的前缀被一次次复制到新字符串里。
2. 减少缓冲因为装不下而重新分配的次数。它不是上限，装超过仍会增长。
3. 分隔符的含义是「两项之间」。末尾没有下一项。
4. `ToString()`。在那之前缓冲仍可以被追加。

</details>

练习：[Calls.Repeat](../../../exercises/ch01/Calls.cs)、[TextMore.JoinNonEmpty](../../../exercises/ch01/TextMore.cs)。
## 容量不是上限

`new StringBuilder(3)` 然后追加 3 个字符，缓冲不必增长。
追加第 4 个字符时，实现会分配更大的缓冲并复制旧内容。
`Repeat` 把容量设成 `count`，是因为最终长度已知。
`JoinNonEmpty` 不知道最终长度，用默认构造即可。
两种都正确。
已知长度却从 0 开始，只是多几次复制，测试不检查分配次数。
测试检查的是文本和负数被拒绝。
