# 覆盖率，以及它为什么会说谎

覆盖率记录哪一行、哪条分支在测试里执行过。
它不记录这一行如果改一个符号，测试会不会失败。
上一节的突变分数说的是后者。
这一节的数字来自 MTP 的覆盖率包。

## 这次的数字

命令：

```bash
dotnet test --project chapters/08-testing/tests/Ch08.Tests.csproj -c Release -p:CourseMode=Solution \
  --coverage --coverage-output-format cobertura --coverage-output /tmp/ch08.cobertura.xml
```

包是 `Microsoft.Testing.Extensions.CodeCoverage` 18.12.0。
第一次完整套件（还没有「平局之后较晚的一天又出现」那条测试）的根比率是：

```text
line-rate 0.990909090909091
branch-rate 0.9848484848484849
lines-covered 109 / lines-valid 110
branches-covered 65 / branches-valid 66
```

缺的那一行是 `BusyDay.Seen` 的 `return true`，源文件第 40 行，`hits="0"`。
相等比较的分支覆盖是 `50% (1/2)`。
`Earliest` 本身当时已经是行和分支 1.000。
类的比率被拉到 0.9545454545454546。
这一行不是编译器生成的。
当前领先的日子如果就是重复项，`day == best` 会先跳过，`Seen` 根本不会被调用。
`return true` 只在「这个日子不是当前领先、但前面已经出现过」时走到。
`[2026-12-06, 2026-12-05, 2026-12-05, 2026-12-06]` 就是这个形状：两边各两次，较早的一天在中途领先，较晚的一天最后又出现一次。
结果仍是 `2026-12-05`。
加上这条测试后再跑同一条覆盖率命令，根比率变成 `line-rate 1`、`branch-rate 1`，110/110 行，66/66 分支。
`BusyDay`、`Grade`、`IntervalMerge`、`Publisher`、`Dice`、`DueGate` 都是 1.000。

## 100% 仍然可以没有意义

`CoverageSample.NonEmpty` 是：

```csharp
text is not null && text.Length >= 0
```

任何非 null 的字符串，`Length` 都大于等于 0。
测试覆盖了 null、`""` 和 `"a"`，类的分支覆盖率是 1.000。
负长度那条分支在真实的 `string` 上到不了。
覆盖率把它记成已覆盖，是因为条件表达式被执行了，不是因为存在一个长度为负的字符串。

## 行和分支不是同一个数

cobertura 把两者分开。
`Seen` 缺的那一行旁边，第一次报告里是：

```xml
<line number="38" hits="1" branch="True" condition-coverage="50% (1/2)" />
<line number="40" hits="0" branch="False" />
```

第 38 行的相等比较只覆盖了一边。
循环走进去了，但「前面已经出现过」那条跳转没有。
行覆盖仍可以很高。
分支覆盖指出比较只走了一边。
补上那条平局之后，这一支才变成 100%，根上才是 66/66。

`NonEmpty` 在那份全绿的报告里只有一个插桩条件，`condition-coverage="100% (2/2)"`，就在 `text is not null && text.Length >= 0` 那一行。
报告里没有单独的「长度为负」分支。
`Clamp` 的行和分支也是 1.000。
Stryker 仍有两个突变活着：`value < 0` 改成 `value <= 0`，以及 `value > 10` 改成 `value >= 10`。
`0` 和 `10` 在两种写法下都返回原来的数。
覆盖率记的是这些行执行过。
它看不出改成 `<=` 之后测试会不会红。
那两个活突变记在 [突变](09-mutation.md) 的 94.44% 里。

## 常见错误

- 把 100% 设成 CI 门禁。补上那一行之后比率是 1，`Length >= 0` 仍在。
- 看到 `CoverageSample` 是 1.000 就认为 `>= 0` 是有意义的条件。
- 用覆盖率代替突变。前者问有没有执行，后者问改了会不会红。
- 不打开 XML 就猜缺的是哪一行。第一次缺的是 `Seen` 的 `return true`，不是 `Earliest` 的公开路径。
- 在 Debug 和 Release 之间比较覆盖率的小数。插桩和内联会动分支表。这次是 Release。

## 可运行的例子

上面的 `dotnet test --coverage` 会在通过套件之后写出 cobertura。
打开 XML 的 `line-rate` 和每个 `class` 的 `branch-rate`。
`NonEmpty` 的测试在 `DataTests` 和 `CaseTests`。

## 检查点

1. 补上那条平局测试之后，行覆盖和分支覆盖是多少？
2. 补之前缺的是哪一行？
3. `Length >= 0` 为什么在 100% 覆盖下仍然可疑？
4. 覆盖率和突变分数各回答什么？
5. 为什么不用覆盖率的最后 1% 当唯一门禁？

<details>
<summary>答案</summary>

1. 都是 1。110 行、66 个分支都走到了。Release，补上平局重复之后的那一次套件。
2. `Journal.cs` 第 40 行，`Seen` 的 `return true`。`hits` 当时是 0。
3. 非 null 字符串的长度不会是负数。条件被执行过，不代表那个比较有区分度。
4. 覆盖率问代码有没有跑到。突变问改一个符号后测试会不会失败。
5. 剩下的行可能是编译器生成的，或者是像 `>= 0` 这样跑到了也说明不了合同。

</details>
