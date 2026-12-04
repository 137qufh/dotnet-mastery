# 安装、global.json 与命令

SDK 装上之后，真正决定「这次命令用哪一份编译器」的是从当前目录向上找到的第一份 `global.json`。
不理解这个查找，你会在错误的目录里编译，然后以为是代码坏了。

## 安装哪一个

安装 [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)，要 SDK，不是只含运行时的包。
新开一个终端，让 `PATH` 生效：

```bash
dotnet --version
dotnet --list-sdks
dotnet --info
```

`--version` 只打印 SDK。
`--list-sdks` 列出并排安装的 SDK。
`--info` 把 SDK、RID、宿主、已安装运行时放在一起。
星号题读的就是这份文本。
一份 2026-12-04 在 Linux 上捕获的输出在 [`dotnet-info.captured.txt`](../tests/fixtures/dotnet-info.captured.txt)。
测试还用一份不依赖操作系统的最小文本锁住规则，所以 Windows 上的 CI 解析的是同一份冻结文本，不是去问那台机器。

## global.json 选的是 SDK

仓库根的 [`global.json`](../../../global.json)：

```json
{
  "sdk": {
    "version": "11.0.100",
    "rollForward": "latestPatch",
    "allowPrerelease": false
  }
}
```

SDK 版本 `x.y.znn` 里，`z` 是功能带，`nn` 是补丁。
11.0.**1**00 的功能带是 1。
11.0.101 仍是这一带。
11.0.200 是下一带。

`latestPatch`（SDK 文档的定义，不是我们起的名字）：使用已安装的、主版本、次版本、功能带都相同，并且不低于所写版本的最高补丁。
11.0.104 可以。
11.0.200 不行。
10.0.404 不行。
安全补丁通常落在同一功能带，所以这个策略接得住补丁，又不会在下一次功能带带来新的编译器警告时，把「警告当错误」的仓库突然编不过。

`disable` 会在补丁发布的当天把仓库卡死。
`latestFeature` 会跨进 11.0.2xx。
练习 [`SatisfiesRollForward`](../../../exercises/ch00/SdkVersionGate.cs) 只实现 `disable` 和 `latestPatch`。
其余策略抛 `ArgumentOutOfRangeException`。
不要在练习里重新实现 SDK 的全部策略，那份复印件会漂移。

`allowPrerelease` 在命令行下的默认值是 `true`。
不写的话，解析器可以选中预览版。
这里显式写成 `false`。

找不到满足条件的 SDK 时，CLI 显示 `errorMessage` 里的中文。

两个查找起点都向上走，不向下：

- 你敲的 `dotnet` 从**当前工作目录**找 `global.json`。
- MSBuild 解析项目 SDK 时，从**解决方案所在目录**找；没有解决方案就从项目文件所在目录找。

在别的目录里对这个仓库执行命令，如果那个目录的祖先里还有另一份 `global.json`，选中的 SDK 会变。
本课所有命令都从仓库根目录执行。

[`GlobalJsonSdk.TryRead`](../../../exercises/ch00/GlobalJsonSdk.cs) 不是完整的 JSON 解析器。
它只找第一处 `"version"` 和第一处 `"rollForward"` 的字符串值，不接受转义，不理解注释。
真实的 SDK 接受 `global.json` 里的注释。
练习的子集故意更小，这样失败是可测试的，而不是「差不多能读」。

## 测试运行器也写在这里

```json
"test": { "runner": "Microsoft.Testing.Platform" }
```

从 .NET 10 SDK 起，`dotnet test` 默认仍是 VSTest 模式。
xUnit v3 配 Microsoft.Testing.Platform 2 时，VSTest 模式会直接失败，错误指向 [aka.ms/dotnet-test-mtp-error](https://aka.ms/dotnet-test-mtp-error)。
上面这一节把 CLI 切到 MTP。
因此要写成 `dotnet test --project 某.csproj` 或 `dotnet test --solution DotNetMastery.slnx`，并且当前目录要能向上找到这份文件。

SDK 11.0.100 的 `dotnet new xunit` 默认仍是 v2，帮助文本把 v2 标成已弃用。
`--xunit-version v3` 生成的项目文件还写着包 3.2.2。
nuget.org 上 2026-12-04 的稳定版是 `xunit.v3.mtp-v2` **4.0.3**。
课程跟源，不跟过期的模板数字。

## 你会反复用的命令

```bash
dotnet build DotNetMastery.slnx
dotnet run --project chapters/00-environment/examples/ProbeDemo
dotnet test --solution DotNetMastery.slnx -p:CourseMode=Solution
```

`build` 编译。
`run` 编译并执行 `OutputType` 为 `Exe` 的项目。
`-p:CourseMode=Solution` 是 MSBuild 属性，下一课解释它。

单文件可以用 `dotnet run --file app.cs`。
这在 SDK 11.0.100 上核对过。
它适合试二十行。
调试器、测试、多个文件和要发布的程序仍然是项目。
把文件式应用当成项目的替代品，后面会缺测试入口。

## 隐式 using 不是你写的

一个 `net11.0` 控制台项目在这份 SDK 下生成：

```csharp
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Net.Http.Json;
global using System.Threading;
global using System.Threading.Tasks;
```

文件在 `obj` 的 `*.GlobalUsings.g.cs`。
列表里有 `System.Net.Http`，不代表你已经学了网络，只代表类型名找得到。
关掉 `ImplicitUsings` 之后，同样的代码会因为缺少 `using` 而失败。

## 把一条命令的查找走完

假设仓库在 `/src/dotnet-mastery`，你的 shell 当前目录是 `/src/dotnet-mastery/chapters/00-environment`。
你执行：

```bash
dotnet test --project tests/Ch00.Tests.csproj
```

查找从 `/src/dotnet-mastery/chapters/00-environment` 开始，向上看到仓库根的 `global.json`，于是用 11.0.1xx，并且 `test.runner` 是 Microsoft.Testing.Platform。
相对路径 `tests/Ch00.Tests.csproj` 相对的是当前目录，能找到测试项目。

如果你的当前目录是家里的 `~`，同一条命令的相对路径首先就错了。
就算你写成绝对路径，`dotnet` 这个进程仍然从 `~` 向上找 `global.json`。
家里如果有一份要求 .NET 8 的文件，编译器就不是这门课的编译器。
MSBuild 解析项目 SDK 时还会从解决方案或项目目录再找一次。
两套规则同时存在，所以「我把路径写对了」不够。

`TryRead` 对下面这份文本的结果是 version `11.0.100`、rollForward `latestPatch`：

```json
{
  "sdk": {
    "version": "11.0.100",
    "rollForward": "latestPatch"
  }
}
```

同一份里如果后面又出现 `"version": "9.0.100"`，仍然是 `11.0.100`。
先出现的赢。
带反斜杠的值直接失败，因为这个练习不实现 JSON 转义。
真实 SDK 能读带注释的 `global.json`。
练习不能。
课文把这个边界写出来，就是为了不让你用练习的通过去证明「我会解析 JSON」。

## 检查点

1. 为什么钉 `latestPatch` 而不是 `disable`？
2. 在子目录里执行 `dotnet build`，可能选中哪一份 SDK？
3. `TryRead` 为什么拒绝带反斜杠的版本字符串？
4. 模板写 3.2.2、仓库写 4.0.3，以谁为准？

<details>
<summary>答案</summary>

1. `disable` 拒绝安全补丁。`latestPatch` 留在 11.0.1xx，又不到 11.0.2xx。
2. 从那个工作目录向上找到的第一份 `global.json`。不一定是仓库这份。
3. 这个练习不是 JSON 解析器。转义超出子集，拒绝比猜一个值安全。
4. 以 nuget.org 上核对过的稳定版为准。模板会落后。

</details>

练习：[SdkVersionGate](../../../exercises/ch00/SdkVersionGate.cs)、[GlobalJsonSdk](../../../exercises/ch00/GlobalJsonSdk.cs)。
