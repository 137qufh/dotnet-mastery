# xUnit v3 的模型

这一章的测试已经在用 xUnit v3。
`[Fact]` 是一条没有参数的测试。
`[Theory]` 是同一条测试配多组输入。
输入从哪来，决定了失败时你能不能看出是哪一组坏了。
这一节把三种来源和两种夹具分开。

## 三种数据

`[InlineData]` 把参数写在特性里。
`Grade.Band` 的边界是 0、59、60、69、70、79、80、89、90、100。
表驱动测试用十行 `InlineData` 锁住这些点。
失败时运行器只标出那一行，例如 `score: 89, expected: B`。

`[MemberData]` 把数据留在方法里。
`ClampCases` 返回 `(-3, 0)`、`(0, 0)`、`(4, 4)`、`(10, 10)`、`(11, 10)`。
方法可以算、可以过滤，特性里写不下的对象也能放。
返回类型是 `IEnumerable<object[]>`，每一行的长度必须等于参数个数。

`[ClassData]` 把行挪到一个类。
`BandCases` 实现 `IEnumerable<object[]>`，十行覆盖五个等级。
类可以在几个测试之间共用。
它没有魔法：测试开始时 `new` 这个类，再枚举。

第 1 章已经遇到过一个限制：落单的 UTF-16 代理项放进 `[InlineData]` 时，主机会重新编码，断言看到的不是源码里的那个字符串。
理论参数不是透明的字面量通道。
需要保留原始字节时，用 `MemberData` 在方法里构造，或者不要把那种字符串放进特性。

## 夹具

`IClassFixture<OriginFixture>` 让这个测试类的所有 `[Fact]` 共用一个实例。
构造函数收到它。
`OriginFixture.Start` 固定在 `2026-12-05T00:00:00Z`。
类里的测试只读这个值。
它们不往夹具里写，所以谁先跑不影响结果。

`[CollectionDefinition]` 加上 `ICollectionFixture<T>` 把同一个夹具交给多个测试类。
标了同一个 `[Collection]` 的类不会并行。
`CollectionOriginTests` 和 `SecondCollectionOriginTests` 都读到零偏移的那个起点。
夹具的构造发生一次。
这是为了共享贵的、只读的东西，例如一个固定时钟或一份只读配置。
共享一块会变的字典，测试就又有了顺序。

xUnit v3 默认让不同的测试类并行。
同一类里的测试、以及同一个集合里的类，默认不并行。
集合的代价是慢，换来的是它们不会同时碰一份状态。

## 一行失败时长什么样

把 `>= 90` 改成 `> 90` 之后，`Band_boundaries` 只有 `score: 90` 那一行红：

```text
Assert.Equal() Failure: Strings differ
Expected: "A"
Actual:   "B"
at TableTests.Band_boundaries(Int32 score, String expected)
```

同一理论里的 100、89、80 仍然通过。
坏的是边界 90。
`ClassData` 的十行也按行报告。
`BandCases` 在枚举时 `yield return`。
测试方法本身没有循环。

夹具类型必须是 `public`。
测试类是公开的，构造函数参数如果是 `internal` 的 `OriginFixture`，编译器报 CS0051。
集合定义同样公开：`OriginCollection` 实现 `ICollectionFixture<OriginFixture>`，并标 `[CollectionDefinition(nameof(OriginCollection))]`。
名字以 `Collection` 结尾会触发 CA1711。
测试项目把 CA1711 放进 `NoWarn`，类型名仍是 `OriginCollection`，因为 `[Collection(nameof(...))]` 要和定义对上。

## 常见错误

- 在集合夹具里累加计数，再断言精确次数。类的执行顺序不是合同。
- 用 `[InlineData]` 传递会在宿主里被重新编码的字符串。
- `MemberData` 的某一行参数个数和测试方法不一致。运行期才失败，而且信息在枚举那一行。
- 把夹具当成事务。一个测试改了它，下一个测试看见的是改过的值。
- 以为 `[Collection]` 会让整个程序集串行。它只约束标了这个名字的类。

## 可运行的例子

```bash
dotnet test --project chapters/08-testing/tests/Ch08.Tests.csproj -c Release -p:CourseMode=Solution --filter FullyQualifiedName~DataTests
```

这次运行里 `DataTests` 通过。
`ClassData` 的十行和 `MemberData` 的五行都算进总用例数。
夹具测试在 `FixtureTests`。

## 检查点

1. `[Fact]` 和 `[Theory]` 差在哪？
2. 什么时候用 `MemberData` 而不是 `InlineData`？
3. 集合夹具保证了什么？
4. 为什么夹具里不要放会变的计数器？
5. 代理项字符串为什么不适合 `[InlineData]`？

<details>
<summary>答案</summary>

1. `Fact` 没有参数。`Theory` 对每一组数据跑一次同一条测试。
2. 数据要计算、要复用，或者不能安全地放进特性参数时。
3. 标了同一集合的测试类共用一个夹具实例，并且这些类不并行。
4. 测试顺序不固定。计数器会让断言取决于谁先跑。
5. 主机会重新编码参数，断言看到的字符串可能已经不是源码里的那个。

</details>
