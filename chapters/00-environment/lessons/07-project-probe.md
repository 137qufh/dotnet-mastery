# 本章项目：锻坊探针

锻坊以后是一个小服务。
在那之前，先有一组纯函数回答「这台机器能不能编这门课」。
测试不启动 `dotnet` 进程。
它们喂文本、喂版本号，检查返回值。
这样 CI 不必真的安装两套 SDK 才能证明分支是对的。

## 你要交的类型

- [`SdkVersionGate`](../../../exercises/ch00/SdkVersionGate.cs)：功能带、补丁、最低版本、两种 roll-forward。
- [`Tfm`](../../../exercises/ch00/Tfm.cs)：只接受 `net{major}.{minor}`。
- [`ConfigurationName`](../../../exercises/ch00/ConfigurationName.cs)：Debug / Release。
- [`BuildDefaults`](../../../exercises/ch00/BuildDefaults.cs)：优化和条件编译符号，对应实测的两列。
- [`FrameworkName`](../../../exercises/ch00/FrameworkName.cs)：运行时显示的目标框架名字。
- [`GlobalJsonSdk`](../../../exercises/ch00/GlobalJsonSdk.cs)：子集读取，多步，但不是星号。
- [`DotnetInfoParser`](../../../exercises/ch00/DotnetInfo.cs)：星号。读 `dotnet --info`。
- [`ProbeReport`](../../../exercises/ch00/ProbeReport.cs)：把前面的判断收成一份报告。

测试在 [`SdkAndTfmTests.cs`](../tests/SdkAndTfmTests.cs)、[`DotnetInfoAndProbeTests.cs`](../tests/DotnetInfoAndProbeTests.cs)、[`BuildAndJsonTests.cs`](../tests/BuildAndJsonTests.cs)。

## 把报告的判决走一遍

`ProbeReport.Build` 的行用 `\n`，并且以 `\n` 结尾。
Windows 上也不要换成 `\r\n`。
测试比较的是字符。

```text
sdk: 11.0.100
minimum: 11.0.100
tfm: net11.0
configuration: Debug
verdict: READY
```

判决只写第一条命中的原因，顺序是：

1. TFM 解析失败 → `BLOCKED: unrecognized tfm '...'`
2. SDK 低于最低版本 → `BLOCKED: sdk A is older than minimum B`
3. TFM 不是 `net11.0` → `BLOCKED: tfm netX.Y is not net11.0`
4. 否则 `READY`

`net10.0` 配一个过旧的 SDK，原因是 SDK，不是 TFM。
`net11` 配一个过旧的 SDK，原因是认不出的 TFM。
先告诉人记号是否合法，再谈新旧。
`configuration` 那一行写规范化之后的 `Debug` 或 `Release`。
`tfm` 那一行写调用者传入的原文，所以一个带空格的坏记号会原样出现在报告里。

SDK 文本必须能被 `Version` 解析，构建号不小于 0，且 `ToString(3)` 与原文一致。
`11.0` 没有构建号。
`11.0.100.0` 的三部分字符串不是原文。
两者都拒绝。

## 星号：info 文本

节标题是行首没有空白、以 `:` 结尾的行，冒号去掉之后是节名。
缩进行属于当前节。
空行不改变当前节。

- `.NET SDK` 的 `Version`、`Host` 的 `Version`、`Runtime Environment` 的 `RID`：第一个非空值有效。后面的同名键不能覆盖。捕获文件里工作负载说明会变成新的节，不要为它们写特殊分支。
- `.NET SDKs installed` 的缩进行，第一个空格前的记号若以数字开头且包含 `.`，按出现顺序收集。
- 缺三项之一抛 `FormatException`，消息里分别含 `SDK Version`、`Host Version`、`RID`。
- 去掉开头的 BOM。行尾的 `\r` 去掉。
- `InstalledSdks` 每次返回新数组。调用者改副本，下一次读取不变。

这个解析器会在 CLI 改版时失败。
那是特性：冻结的捕获文件把「今天的格式」钉住。
规则变化时，先改测试和课文，再改解析器。
不要让解析器悄悄接受一种没写过的形状。

## 功能带不要用字符串比

`"11.0.99"` 和 `"11.0.100"` 如果按字典序比较，`'9'` 大于 `'1'`，99 会被当成更新。
`Version` 按整数段比较，99 小于 100。
`MeetsMinimum` 必须走整数。
测试里有这一对，就是为了抓住字符串比较。

`FeatureBand(11.0.199)` 是 1，`FeatureBand(11.0.200)` 是 2。
`latestPatch` 在这两点上分叉。
实现如果只写 `installed >= pinned` 而忘记功能带，11.0.200 会错误地通过。
那条测试是星号之前最容易漏的一题。

## 做完

```bash
dotnet test --project chapters/00-environment/tests/Ch00.Tests.csproj
```

全部通过再看 [`solutions/ch00`](../../../solutions/ch00)。
解答里的注释解释为什么，不把断言翻译成中文。

## 检查点

1. 为什么报告在 Windows 上仍用 `\n`？
2. 两个错误同时成立时，为什么只写一条原因？
3. info 解析器为什么规定第一个 `Version` 有效，而不是最后一个？
4. 捕获文件进了仓库，CI 却不去跑 `dotnet --info`。少了什么，多了什么？

<details>
<summary>答案</summary>

1. 测试比较的是字符序列。用 `Environment.NewLine` 会让同一份逻辑在两个操作系统上得到不同字符串。
2. 探针是给人读的。第一条原因是「先确认记号合法」。把三条堆在一起，读者不知道先修哪个。
3. 重复键如果后写的赢，一份被追加污染的文本会悄悄改掉 SDK 版本。先写的赢，行为稳定，测试也能构造一个反例。
4. 少了「这台 CI 机器此刻的安装」。多了「格式变化会被发现」，并且 Windows 作业不必装出和 Linux 捕获完全相同的文本。

</details>
