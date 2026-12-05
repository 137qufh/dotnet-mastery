# 不可变集合和冻结集合

可变字典适合边建边改。
建完之后还要改，调用者就都能改。
报表的查找表一旦交给查询，就不该再被某次请求写坏。
这一课用两种只读结构：`ImmutableList<T>` 和冻结集合。

## Add 返回新的一份

```csharp
ImmutableList<int> source = ImmutableList.Create(1, 2);
ImmutableList<int> next = source.Add(3);
```

在 SDK 11.0.100 上，`source.Count` 仍是 2，`next` 是 `1, 2, 3`。
`ReferenceEquals` 为假。
示例断言了这两个计数。
[`Freezes.AddImmutable`](../../../exercises/ch03/Freezes.cs) 就是 `Add`。
null 源抛 `ArgumentNullException`。
空的 `ImmutableList<int>.Empty` 加上 1，得到只有一个元素的新列表。

不可变列表不是「把 `List<T>` 的 setter 藏起来」。
每次 `Add` 都可能共享未改动的内部节点，但你观察到的是：旧变量的内容不变。
不要把返回值丢掉。
`source.Add(3)` 不赋值，`source` 还是原来的两个元素。

## 冻结

[`FreezeOrdinal`](../../../exercises/ch03/Freezes.cs) 用 `ToFrozenDictionary` 和 `StringComparer.Ordinal`。
键 `"a"` 能取到值。
`"A"` 取不到。
重复的键抛 `ArgumentException`。
空序列得到空字典。
冻结字典没有 `Add`。
它的类型是为查找生成的，示例里看到的运行时类型名会带 `FrozenDictionary`。
具体的桶实现可以随键的形状变化。
不要把那个内部类型名写进你的代码。

[`FreezeTags`](../../../exercises/ch03/Freezes.cs) 用 `ToFrozenSet`，同样是序数比较。
`"A"`、`"a"`、`"A"` 得到两个元素。
`" A "` 不在里面，因为冻结不会替你 Trim。
Trim 是 `Tag` 构造函数的事。
到了冻结这一步，字符串应当已经是最终的键。

## 什么时候用哪一种

还要追加元素，用 `ImmutableList<T>` 或干脆用 `List<T>`，最后再冻结。
只做查找、不再写入，用 `FrozenDictionary` 或 `FrozenSet`。
冻结的代价在构建时付出。
构建之后的查找不再为「别人会不会 Add」留版本号。
第 4 章才去量这个差别。
这一课先把「旧的那份没有被改掉」写进测试。

可变集合交给多个查询共享时，一个查询的 `Add` 会改变另一个查询的结果。
下一课的延迟执行会把这个问题放大。
冻结或先 `ToArray`，是把「现在的数据」固定下来。

## 和可变列表对照

`List<int>` 的 `Add` 返回 void，改的是这一份。
`ImmutableList<int>` 的 `Add` 返回新的一份。
把可变列表的习惯带到不可变列表上，调用会编译，数据却不动。
测试同时看旧的 `Count` 和新列表的内容，就是在抓这个习惯。

冻结之前可以先放进普通字典。
`ToFrozenDictionary` 在枚举这对序列时建查找结构。
序列是延迟的话，冻结会把查询跑完。
这是一次立即执行。
建完之后再改原来的字典，冻结字典不变，因为它已经复制了键和值。
重复键没有「后写覆盖」的默认。
它抛 `ArgumentException`。
要后写覆盖，就先在可变字典里赋值，再冻结那本字典。

`FrozenSet` 的 `Contains` 用构造时的比较器。
序数比较下 `"A"` 在、`"a"` 在、`" A "` 不在。
测试把这三句都锁住。
比较器若换成忽略大小写，`"A"` 和 `"a"` 会合成一个，`Count` 变成 1。
空序列冻结得到空集合，不是 null。
调用方可以 `foreach`，只是一次都不进入循环体。

冻结字典对没有的键，`TryGetValue` 返回 false。
不要用索引器去探听「有没有」。
索引器在没有键时抛 `KeyNotFoundException`。
查找表的正常未命中不是异常。

## 检查点

1. `source.Add(3)` 不接返回值，`source.Count` 会变吗？
2. 冻结字典为什么没有 `Add`？
3. `FreezeTags` 会不会把 `" A "` 收成 `"A"`？
4. 重复键交给 `ToFrozenDictionary` 会怎样？

<details>
<summary>答案</summary>

1. 不会。`Add` 返回新列表。旧列表保持原样。
2. 它在构建之后只提供查找。写入发生在冻结之前。
3. 不会。它按序数比较已经给出的字符串，不 Trim。
4. 抛 `ArgumentException`。键必须唯一。

</details>

练习：[Freezes](../../../exercises/ch03/Freezes.cs)。
