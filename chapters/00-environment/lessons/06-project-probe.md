# 本章项目：锻坊探针

锻坊以后会是一个小服务。在那之前，先有一个回答「这台机器能不能编这门课」的函数。入口可以以后再接；这一章交付的是纯函数，测试不启动进程。

练习文件：

- [`SdkVersionGate.cs`](../../../exercises/ch00/SdkVersionGate.cs)
- [`Tfm.cs`](../../../exercises/ch00/Tfm.cs)
- [`ConfigurationName.cs`](../../../exercises/ch00/ConfigurationName.cs)
- [`DotnetInfo.cs`](../../../exercises/ch00/DotnetInfo.cs)（星号）
- [`ProbeReport.cs`](../../../exercises/ch00/ProbeReport.cs)（项目本体）

测试：[`SdkAndTfmTests.cs`](../tests/SdkAndTfmTests.cs)、[`DotnetInfoAndProbeTests.cs`](../tests/DotnetInfoAndProbeTests.cs)。冲突时以测试为准，课文和测试不一致就是课文的错。

## 广度

**功能带。** SDK `11.0.107` 的功能带是 `1`，带内补丁是 `7`。也就是构建号除以 100 的商和余数。`new Version(11, 0)` 没有构建号，抛 `ArgumentException`。`null` 抛 `ArgumentNullException`，`ParamName` 是参数名。

**最低版本。** 只比较 major.minor.build。`11.0.101` 满足 `11.0.100`；`11.0.99` 不满足；`11.1.0` 满足 `11.0.500`。

**rollForward。** 只实现 `"disable"` 和 `"latestPatch"`，大小写敏感。`policy` 为 `null` 时抛 `ArgumentNullException`。`disable` 要求 major、minor、build 全相等。`latestPatch` 要求主次版本相同、功能带相同，且安装版本不低于钉住的版本。所以钉 `11.0.100` 时，`11.0.199` 通过，`11.0.200` 不通过，`11.0.100` 相对钉 `11.0.101` 不通过。其他策略抛 `ArgumentOutOfRangeException`。本章不重新实现 SDK 的全部策略，避免一份会漂移的复印件。

**TFM。** `TryParseNetCoreApp` 只接受 `net` + 无前导零的主版本 + `.` + 无前导零的次版本。`net11.0`、`net0.0` 可以。`net11.0.0`、`net11`、`net01.0`、`NET11.0`、`netstandard2.1`、带空格的写法都不行。失败时两个 `out` 都是 0。`null` 抛 `ArgumentNullException`。这不是「认得出所有真的 TFM」，`net481` 这种 .NET Framework 记号故意拒绝。探针只关心 `netX.Y` 这一支。

**配置名。** 去掉两端空白后，按序数忽略大小写接受 `Debug` 和 `Release`，输出规范写法 `Debug` 或 `Release`。别的返回 `false` 且 `out` 为 `null`。用序数比较，避免土耳其语区域把 `i` 的大小写搞乱。这里的单词里没有那个坑，规则先立住。

## 星号：解析 `dotnet --info`

输入是完整文本，不是活的进程。规则：

- 去掉开头的 BOM。按 `\n` 分行，行尾的 `\r` 去掉。
- 行首不是空白，视为节标题。去掉首尾空白；若以 `:` 结尾，再去掉那个冒号。`.NET SDK:` 的节名是 `.NET SDK`。
- 行首是空白，属于当前节。空行不改变当前节。
- 在 `.NET SDKs installed` 里，缩进行的第一个空格前的记号若以数字开头且包含 `.`，按出现顺序收进已安装 SDK 列表。
- 其他节里，缩进行按第一个 `:` 分成键和值，两边再 Trim。空值忽略。
- `.NET SDK` 节的 `Version`、`Host` 节的 `Version`、`Runtime Environment` 节的 `RID`：第一个非空值有效，后面的同名键不能覆盖。
- 三者缺一则抛 `FormatException`，消息里分别包含 `SDK Version`、`Host Version`、`RID`。已安装 SDK 可以是空列表。
- `ParsedDotnetInfo` 把传入的数组复制一份。`InstalledSdks` 每次返回新的副本，调用者改副本不影响下一次读取。`null` 参数抛 `ArgumentNullException`，空的版本或 RID 抛 `ArgumentException`。

工作负载说明、环境变量、路径这些行会变成别的节或别的键。不要为它们写特殊分支，忽略即可。捕获文件里就有这些行，测试会解析那份真实输出。

## 项目：报告

`ProbeReport.Build` 返回以 `\n` 结尾的多行文本，在 Windows 上也不要换成 `\r\n`。测试比较的是字符，不是「当前操作系统的换行」。

行的顺序固定：

```text
sdk: 11.0.100
minimum: 11.0.100
tfm: net11.0
configuration: Debug
verdict: READY
```

- 任一参数为 `null`：`ArgumentNullException`。
- 配置名无法规范化：`ArgumentException`。
- SDK 文本必须能被 `Version` 解析，构建号不小于 0，且 `ToString(3)` 与原文一致。`11.0` 和 `11.0.100.0` 都拒绝。
- 判决只写第一条命中的原因，顺序是：TFM 解析失败 → SDK 低于最低版本 → TFM 不是 `net11.0` → `READY`。
- 文案就是测试里的那几句：`BLOCKED: unrecognized tfm 'net11'`、`BLOCKED: sdk 10.0.404 is older than minimum 11.0.100`、`BLOCKED: tfm net10.0 is not net11.0`。
- `configuration` 那一行写规范化之后的 `Debug` 或 `Release`。`tfm` 那一行写调用者传入的原文。

`net10.0` 配一个过旧的 SDK 时，原因是 SDK，不是 TFM。`net11` 配一个过旧的 SDK 时，原因是认不出的 TFM。这个顺序是探针的产品决定：先告诉人记号是否合法，再谈新旧。

做完之后，用练习模式跑 [`Ch00.Tests.csproj`](../tests/Ch00.Tests.csproj)。全部通过再看解答。解答里的注释解释的是为什么这样写，不是把测试翻译成中文。
