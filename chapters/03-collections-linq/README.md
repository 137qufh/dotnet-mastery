# 03 集合、LINQ 与执行模型

状态：**已完成**。

这一章把数组、`List<T>`、字典和冻结集合的复制说清楚，再把 `yield`、延迟执行和 LINQ 运算符放到同一次枚举上。
`IQueryable<T>` 在这里仍由进程内的 `EnumerableQuery<T>` 执行。
数据库提供程序留到数据那一章。

示例 [`QueryDemo`](examples/QueryDemo/Program.cs) 断言列表容量、`Where` 的推迟、迭代器抛出的时机、稳定排序、不可变 `Add`、冻结查找、`IQueryable` 的 `Call` 节点，以及枚举途中修改列表。
它以 `QueryDemo: ok` 结束。
失败时退出码是 1。

## 阅读顺序

1. [数组](lessons/01-arrays.md)
2. [List&lt;T&gt;](lessons/02-lists.md)
3. [Dictionary 和 HashSet](lessons/03-hashing.md)
4. [不可变集合和冻结集合](lessons/04-immutable-frozen.md)
5. [迭代器](lessons/05-iterators.md)
6. [延迟执行](lessons/06-deferred.md)
7. [投影和过滤](lessons/07-projection.md)
8. [分组、连接、集合运算](lessons/08-grouping.md)
9. [聚合和稳定排序](lessons/09-ordering.md)
10. [IQueryable 和 IEnumerable](lessons/10-iqueryable.md)
11. [容量和分配](lessons/11-allocations.md)
12. [自己的集合](lessons/12-custom.md)
13. [检查点](lessons/13-checkpoint.md)
14. [项目：锻坊报表](lessons/14-project-reports.md)

## 动手

```bash
dotnet run --project chapters/03-collections-linq/examples/QueryDemo
dotnet test --project chapters/03-collections-linq/tests/Ch03.Tests.csproj
```

练习在 [`exercises/ch03`](../../exercises/ch03)，解答在 [`solutions/ch03`](../../solutions/ch03)。
不传 `CourseMode` 时测试打在练习上，桩抛 `NotImplementedException`。

## 交给锻坊的一层

`WithTag` 在枚举时才过滤。
`Page` 和 `MinutesByTag` 在返回前做完。
同一条日志上，这两段时机不能看错。
