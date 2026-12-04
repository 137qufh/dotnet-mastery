# 安装、global.json 与命令

## 安装哪一个

安装 [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)。要的是 SDK，不是只含运行时的安装包。装完之后新开一个终端，让 `PATH` 更新生效，然后：

```bash
dotnet --version
dotnet --list-sdks
dotnet --info
```

`--version` 只打印 SDK 版本。`--list-sdks` 告诉你这台机器上并排装着哪些 SDK。`--info` 把 SDK、RID、宿主和已安装的运行时放在一起。本章的星号题就是读这份文本，契约写在 [项目说明](06-project-probe.md) 里。一份 2026-12-04 在 Linux 上捕获的输出放在 [`dotnet-info.captured.txt`](../tests/fixtures/dotnet-info.captured.txt)，测试用它锁住「今天的 CLI 长什么样」，另外还有一份不依赖操作系统的最小文本锁住规则。

## global.json 选择的是 SDK，不是 TFM

仓库根目录的 [`global.json`](../../../global.json) 要求 SDK **11.0.100**，`rollForward` 为 `latestPatch`，`allowPrerelease` 为 `false`。

SDK 版本 `x.y.znn` 里，`z` 是功能带，`nn` 是补丁。11.0.**1**00 的功能带是 1，补丁是 00。11.0.101 仍是这一带里的补丁；11.0.200 是下一带。

`latestPatch` 的含义（来自 SDK 文档，不是我们起的名字）：使用已安装的、主版本和次版本以及功能带都相同、并且不低于所写版本的最高补丁。11.0.104 可以，11.0.200 不行，10.0.404 不行。安全补丁通常落在同一功能带里，所以这个策略接得住补丁，又不会在下一次功能带（常常连着新的编译器警告）发布时把「警告当错误」的仓库突然编不过。

`allowPrerelease` 在命令行下的默认值是 `true`。不写的话，解析器可以选中预览版 SDK。本仓库显式写成 `false`。

找不到满足条件的 SDK 时，CLI 会显示 `errorMessage` 里那句中文，并指向下载页。

有两个查找起点，都是向上走父目录，不会向下：

- 你敲的 `dotnet` 命令从**当前工作目录**开始找 `global.json`。
- MSBuild 解析项目 SDK 时，从**解决方案所在目录**开始；没有解决方案就从项目文件所在目录开始。

所以在别的目录里对这个仓库的项目执行命令，只要那个目录的祖先里有另一份 `global.json`，选中的 SDK 就可能变掉。在仓库根目录执行，是这门课所有命令的前提。

`global.json` 里还有：

```json
"test": { "runner": "Microsoft.Testing.Platform" }
```

从 .NET 10 SDK 起，`dotnet test` 默认仍是旧的 VSTest 模式。xUnit v3 配 Microsoft.Testing.Platform 2 时，VSTest 模式会直接失败（错误信息指向 [aka.ms/dotnet-test-mtp-error](https://aka.ms/dotnet-test-mtp-error)）。上面这一节把 CLI 切到 MTP 模式。因此测试命令要写成 `dotnet test --project 某.csproj` 或 `dotnet test --solution DotNetMastery.slnx`，并且当前目录要能向上找到这份 `global.json`。

## 命令就这几条

在仓库根目录：

```bash
dotnet build DotNetMastery.slnx
dotnet run --project chapters/00-environment/examples/ProbeDemo
dotnet test --solution DotNetMastery.slnx -p:CourseMode=Solution
```

`build` 编译。`run` 编译并执行一个 `OutputType` 为 `Exe` 的项目。`test` 编译并运行测试。`-p:CourseMode=Solution` 是 MSBuild 属性，下一课解释它为什么存在。

新增项目用 `dotnet new`，不要手写一套从旧模板抄来的、带 `packages.config` 的工程。SDK 11.0.100 上 `dotnet new console` 生成的是顶层语句加一个几行的 `csproj`。`dotnet new sln` 生成的是 `.slnx`，不是老的 `.sln`。本仓库的 [`DotNetMastery.slnx`](../../../DotNetMastery.slnx) 就是这样来的。

单文件脚本可以用：

```bash
dotnet run --file app.cs
```

这在 SDK 11.0.100 上核对过。它适合试一个 20 行的问题。这门课仍用项目：调试器、测试、多个文件和以后要发布的程序，都是项目。文件式应用是 REPL 的邻居，不是项目的替代品。

## 你已经会用到的一点语法

本章练习是 C# 方法。系统的语法在第 1 章。做练习之前只需要这些：

- 文件开头的 `namespace DotNetMastery.Chapter00;` 表示这个文件里的类型都属于该命名空间。
- `public static` 方法不需要先 `new` 一个对象。
- `out` 参数是方法写给调用者的结果。返回 `false` 时，本章约定把 `out` 写成 0 或 `null`。
- `string?` 表示这个字符串可以是 `null`。仓库打开了可空引用类型，忘了处理 `null` 会变成编译错误（`CS8600` 是其中一条，第 1 章会再遇到）。
- 做不到就保持 `throw new NotImplementedException();`。测试期待的就是这个，直到你写完。

隐式全局 using 会让 `Console`、`List<>` 不必手写 `using`。一个 `net11.0` 控制台项目在 SDK 11.0.100 下生成的列表是：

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

它在 `obj` 目录的 `*.GlobalUsings.g.cs` 里。列表里有 `System.Net.Http`，不代表你已经学了网络，只代表类型名找得到。换一个关掉 `ImplicitUsings` 的项目，同样的代码会因为缺少 `using` 而失败。
