# Stryker 突变

突变测试改产品代码的一个运算符或一个常数，再跑测试。
测试失败，这个突变被杀死。
测试仍通过，突变活了下来，说明没有任何测试在乎这个改动。
覆盖率只看行有没有执行。
突变看改了之后测试会不会红。

## 这次的工具限制

Stryker.NET 5.2.0 用 VSTest 发现测试。
本章的测试项目走 Microsoft.Testing.Platform。
对着那个项目，Stryker 报找不到 testhost，或者发现 0 个测试。
SDK 11 也不允许在已经使用 MTP 的项目上再走 VSTest 目标。

测量因此放到仓库外面的一个 xUnit 2 项目里，引用同一份 `Grade.cs`，用 `Microsoft.NET.Test.Sdk` 17.14.1 和 xUnit 2.9.3。
`dotnet test` 对那个项目的总结是 VSTest 的 `Passed!`。
Stryker 的命令是：

```bash
dotnet-stryker --solution lab.slnx --project Grade.csproj --reporter cleartext --configuration Release
```

`Grade.cs` 里有 `Band`、`Clamp` 和 `NonEmpty`。
Stryker 创建 43 个突变。
7 个因为「块已经被覆盖过滤器」忽略，不计入分数。
剩下 36 个会跑。

## 只测 Band(95) 时

一个测试：`Grade.Band(95)` 等于 `A`。
Stryker 5.2.0 的表：

```text
Grade.cs    16.67    killed 6    survived 37
The final mutation score is 16.67 %
```

95 落在 A 的中间。
把 `>= 90` 改成 `> 90`，95 仍然是 A，这个突变活着。
把返回值从 `A` 改成别的，测试会红，所以有 6 个被杀死。
边界和 `Clamp`、`NonEmpty` 上的突变都还活着。

## 补上边界之后

测试只增加，产品代码不动。
加上 100、90、89、80、79、70、69、60、59、0，以及 `-1` 和 `101` 必须抛异常。
`Clamp` 覆盖 -1、0、5、10、11。
`NonEmpty` 覆盖 null、空字符串和 `"a"`。
同一份 Stryker 运行：

```text
Grade.cs    94.44    killed 34    survived 9
The final mutation score is 94.44 %
```

JSON 报告按状态数是 Killed 34、Ignored 7、Survived 2。
36 个被测试的突变里杀死 34，分数是 `34 / 36 = 94.44%`。
清文本的 survived 列写着 9，把那 7 个忽略的也算了进去。
实际跑完还活着的是 2 个。
`34 + 2 = 36`，和分母一致。
基线那一列的 37 也是同一套计数：37 减去忽略的 7，得到跑完仍活着的 30，加上杀死的 6，等于 36。
`6 / 36 = 16.67%`。
基线活着、补上边界后被杀死的，包括这些替换（行号是 `solutions/ch08/Grade.cs`）：

- 第 12 行 `score >= 90` 改成 `score > 90`。`Band(95)` 仍是 A。`Band(90)` 变成 B，边界测试把它杀死。
- 第 19、24、29、32 行把 `"B"`、`"C"`、`"D"`、`"F"` 改成 `""`。只有 A 的中间点时它们活着。
- 第 38 行 `text.Length >= 0` 改成 `text.Length > 0`。`NonEmpty("")` 从 true 变成 false，空字符串那条把它杀死。
- 第 9 行删掉 `throw`。`-1` 和 `101` 不再抛，越界测试把它杀死。

跑完仍活着的是两个，都在 `Clamp`：

- 第 42 行 `value < 0` 改成 `value <= 0`。
- 第 47 行 `value > 10` 改成 `value >= 10`。

`Clamp(0)` 本来就返回 0，`Clamp(10)` 本来就返回 10。
边界上的相等改写不改变这些断言的结果。
它们是等价突变，不是漏掉的输入。

分数是这一次、这 43 个突变、这个 xUnit 2 宿主上的数。
不写进每次 CI。
CI 跑的是 MTP 套件里的同一批断言。
Stryker 仍要在 VSTest 项目上重跑，才能再得到这张表。

## 常见错误

- 对着 MTP 项目跑 Stryker 5.2，把「0 个测试」读成产品没有测试。
- 只留 `Band(95)` 就说等级函数测完了。分数是 16.67%。
- 为了提高分数去改产品代码，而不是补测试。这一次产品没动。
- 把被忽略的 7 个突变算进「没测到」。表上的分数只用会跑的那 36 个。
- 把 94.44% 当成以后每次提交的门禁。工具和宿主一换，分母会变。

## 可运行的例子

等级边界在本章的 `TableTests` 和 `DataTests` 里，MTP 套件会跑它们。
Stryker 的表来自上面的仓库外项目，源文件是同一份 `Grade.cs`。

## 检查点

1. 突变「活着」是什么意思？
2. 为什么测量不用本章的 MTP 测试项目？
3. 只有 `Band(95)` 时分数是多少？
4. 补上边界之后分数是多少？
5. 被忽略的 7 个突变进不进分母？

<details>
<summary>答案</summary>

1. 改了一个运算符或常数之后，测试仍然通过。
2. Stryker 5.2 用 VSTest 发现测试。MTP 项目没有那套宿主。
3. 16.67%，6 个被杀死，37 个活着。
4. 94.44%，36 个里杀死 34。
5. 不进。分数是杀死数除以实际测试的突变数。

</details>
