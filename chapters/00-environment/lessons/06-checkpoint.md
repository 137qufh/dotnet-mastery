# 第 0 章检查点

每课末尾的问题只覆盖那一课。
这里把一次真实的混乱拆开。
每一问都对应仓库里已经能跑的某条命令或某个测试，不是观点题。

## 场景

你把仓库拉到一台已经装了 SDK 11.0.104 和 SDK 8.0.x 的机器上。
项目 TFM 是 `net11.0`。
`global.json` 要求 11.0.100、`rollForward` 为 `latestPatch`、`allowPrerelease` 为 false。
你在仓库根目录执行：

```bash
dotnet test --project chapters/00-environment/tests/Ch00.Tests.csproj
```

测试全红，异常是 `NotImplementedException`。
同事说仓库是坏的，因为 CI 是绿的。

## 问题

1. 11.0.104 能不能用来编译？运行时必须是 11.0.104 吗？
2. 如果同事是在自己的主目录里执行，并且主目录的父级有一份要求 8.0 的 `global.json`，选中的编译器由谁决定？
3. 全红和 CI 全绿怎样同时成立？哪条命令证明桩还是桩，哪条命令证明解答是对的？
4. 你改用 Release 调试示例，一个局部变量不见了，同时 `throw ex` 的栈里没有 `Inner`。哪一件来自 IL，哪一件来自优化？
5. 把 `string?` 赋给 `string`，构建失败。这是 `NullReferenceException` 吗？它什么时候才会变成那个异常？
6. `ProbeReport` 在 `net10.0` 且 SDK 也过旧时，为什么只报告 SDK，不报告 TFM？

<details>
<summary>答案</summary>

1. 能。11.0.104 与 11.0.100 同一功能带，并且不低于钉住的版本。`latestPatch` 接受它。运行时补丁不必等于 SDK 构建号。SDK 的 `100` 是功能带加补丁，运行时的 `0` 是运行时自己的补丁。
2. 命令行上的 `dotnet` 从当前工作目录向上找。主目录那份会先被看见。把项目路径写成绝对路径并不能改变查找起点。MSBuild 解析项目 SDK 时还会从项目或解决方案目录再找一次。两套规则不要并成「总是看项目旁边」。
3. 你没传 `CourseMode`，测试引用 `exercises/`，桩抛 `NotImplementedException`。CI 传 `CourseMode=Solution`，同一套测试打在解答上。`expect-exercise-failure.sh` 要求练习模式非 0 退出。自检再要求方法体仍然只有那个 `throw`。三件事回答三个问题。
4. `throw ex` 发出 `throw` 而不是 `rethrow`，Debug 里也如此，这是 IL。局部变量消失是 `Optimize=true` 之后编译器可以做的事。两件都会让调试看起来不对，修法不同：一个改源码，一个换配置。
5. 不是。这是编译诊断 CS8600，而且警告被当成错误，所以构建停止。`NullReferenceException` 要等运行时真的对 null 解引用。可空分析想在那之前拦住你。用 `!` 压掉诊断，等于拆掉这道栏。
6. 判决按固定顺序只写第一条。`net10.0` 能被解析，所以第一条「认不出的 TFM」不命中。下一条才是 SDK 过旧。`net11` 这种解析失败的记号才会先报告 TFM，即使 SDK 也过旧。顺序是产品决定，测试把它钉死了。

</details>

下一份是项目契约。
做的时候以测试为准。
课文和测试冲突，改课文。
## 再核对一次报告

输入 SDK `10.0.404`、最低 `11.0.100`、TFM `net10.0`、配置 `Release`。

1. `net10.0` 能被 `Tfm` 解析，所以不是「认不出」。
2. `10.0.404` 低于 `11.0.100`，判决停在 SDK。
3. 配置规范化成 `Release`，写在 `configuration` 那一行。
4. `tfm` 那一行仍是调用者传入的 `net10.0`。

换 TFM 为 `net11`。解析失败，第一条判决就是认不出的 TFM，即使 SDK 也旧。
两条输入只差一个 `.0`，原因不同。
这就是顺序测试存在的理由。
## 符号和优化是两列

`BuildDefaults.IsOptimized(" debug ")` 为 false。
`DefineConstants` 返回 `TRACE;DEBUG`。
`RELEASE` 返回优化为 true，符号是 `TRACE;RELEASE`。
两端空白和大小写先交给 `ConfigurationName`。
`Fast` 抛 `ArgumentException`，不要返回 false 假装它是 Debug。
未知配置没有实测过的符号列。

## 命令对照

在仓库根目录，下面四条各自回答一个问题。

1. `dotnet --version` 应落在 11.0.1xx。
2. `dotnet run --project chapters/00-environment/examples/ProbeDemo` 打印 `ProbeDemo: ok`。
3. `dotnet test --project chapters/00-environment/tests/Ch00.Tests.csproj -p:CourseMode=Solution` 应为绿。
4. `./scripts/expect-exercise-failure.sh` 以 0 退出，因为它确认练习模式非 0。

第 4 条的输出里会有大量失败的测试名。
那是桩。
若第 4 条本身失败并打印 “Expected ... to fail ... but it passed”，说明有人把解答写进了 `exercises/`。
## 桩和解答同时存在

解决方案里两边都会被编译。
测试一次只引用一边。
因此 `dotnet build` 成功不能代替 `CourseMode=Solution` 的测试。
自检再读源码，确认练习方法体仍只有 `throw new NotImplementedException()`。
三层分别是：能编译、行为对、还没把答案交出去。
