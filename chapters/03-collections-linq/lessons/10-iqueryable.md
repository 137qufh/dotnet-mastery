# IQueryable 和 IEnumerable

`IEnumerable<T>` 的下一步是 `MoveNext`。
`IQueryable<T>` 的下一步是一棵表达式树。
看起来相同的 `Where`，一个是委托，一个是表达式。
谁来执行那棵树，取决于提供程序。

## 数组上的 AsQueryable

```csharp
IQueryable<int> query = values.AsQueryable().Where(value => value > 1);
```

在 SDK 11.0.100 上，这个对象的类型是 `EnumerableQuery<int>`。
它实现 `IQueryable<int>`。
`Expression.NodeType` 是 `Call`。
`Count()` 能算出结果。
示例断言了这三件事。
[`Queryables.GreaterThan`](../../../exercises/ch03/Queryables.cs) 就是这条路径。
[`NodeKind`](../../../exercises/ch03/Queryables.cs) 返回 `"Call"`。
[`ExecutesLocally`](../../../exercises/ch03/Queryables.cs) 把同一条件的 `IQueryable` 计数和数组上的 `Count` 比较，两者相等。

这里没有数据库。
`AsQueryable` 把 LINQ to Objects 包进表达式，执行仍在这个进程里。
它会读数组的当前内容。
建好查询之后把 `values[1]` 改成 0，`Where(v => v > 1)` 就不再产出原来的 2。
测试从 `[1, 2, 3]` 出发，改完之后只剩下 3。
延迟执行对 `IQueryable` 的这个实现同样成立。

## 提供程序才是差别

真正的数据库提供程序不会在 `Count()` 里跑 C# 谓词。
它把表达式翻译成 SQL，在服务器上执行。
翻译不了的调用会在运行时失败，或者被拉回内存。
这一章没有那个提供程序。
锻坊的报表现在还在内存里。
第 10 章才把同一套形状交给 EF Core。

因此不要在这一章写「`IQueryable` 就是 SQL」。
你能观察到的是：`AsQueryable().Where` 的表达式节点是一次方法调用，执行结果和 LINQ to Objects 一致，而且仍然看见之后对数组的写入。

空匹配得到空序列。
`[1, 2]` 里找大于 5 的，一个都没有。
null 数组抛 `ArgumentNullException`。

## 委托和表达式不能互换

`IEnumerable` 的 `Where` 接受 `Func<T, bool>`。
`IQueryable` 的 `Where` 接受 `Expression<Func<T, bool>>`。
lambda 写出来一样。
编译器按接收者的编译时类型选择重载。
变量声明成 `IEnumerable<int>` 时，就算运行时对象也实现了 `IQueryable<int>`，绑定到的仍是委托版。
要走表达式，变量的编译时类型就得是 `IQueryable<int>`。

## 这一章不要假装有服务器

`ExecutesLocally` 用同一条件比较 `IQueryable.Count()` 和数组上的 `Count`。
`[1, 2, 3, 4]` 里大于 2 的有两个。
两边都得是 2。
如果 `AsQueryable` 的路径没执行，计数会是 0，比较失败。

`GreaterThan` 返回查询而不是数组。
测试把 `values[1]` 从 2 改成 0 再枚举，只剩下 3。
若实现在返回前 `ToArray`，改写就看不见，结果仍含 2。
延迟是这个练习的合同，不只是 `IQueryable` 这个接口名。

`NodeKind` 对 `[1, 2, 3]` 返回 `Call`。
不要返回查询的类型名。
类型名里有 `EnumerableQuery`，那是实现细节。
表达式节点类型才是课文要认的那一个。
没有元素大于 5 时，`GreaterThan([1, 2], 5)` 是空序列，不是异常。

编译时类型决定重载。
把 `GreaterThan` 的返回值存进 `IEnumerable<int>` 再调用 `Where`，第二个 `Where` 是委托，不是表达式。
第一个 `Where` 已经在 `AsQueryable` 上绑成了表达式。
调试时先看变量声明，再看调用。
`[1, 2]` 里大于 5 的查询是空的。
空结果仍是一次成功的执行，不是提供程序失败。

表达式树可以再被访问，这一章不写访问器。
你要认的是节点种类和执行地点。
翻译成 SQL 是数据那一章的事。

## 检查点

1. `AsQueryable().Where` 在这一 SDK 上的表达式节点类型是什么？
2. 它有没有离开这个进程？
3. 为什么改数组之后查询结果会变？
4. 为什么变量声明成 `IEnumerable<T>` 时走不成表达式重载？

<details>
<summary>答案</summary>

1. `Call`。
2. 没有。`EnumerableQuery<T>` 仍在进程内执行。
3. 这个实现是延迟的，枚举时读数组的当前元素。
4. 重载按编译时类型选择。`IEnumerable` 的 `Where` 要的是委托。

</details>

练习：[Queryables](../../../exercises/ch03/Queryables.cs)。
