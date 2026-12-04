# 项目、解决方案，以及这个仓库

## SDK 风格的项目文件

[`ProbeDemo.csproj`](../examples/ProbeDemo/ProbeDemo.csproj) 只有一个属性组。`Microsoft.NET.Sdk` 把「编译所有 `.cs`、引用基础类库、找 NuGet」这些旧项目文件里的几十行 XML 收进了 SDK。你要写的是这个项目与别的项目的差别：

- `OutputType` 为 `Exe` 才会有入口点。类库不写它。
- `TargetFramework` 为 `net11.0`。[`Directory.Build.props`](../../../Directory.Build.props) 里也写了一遍。项目文件自己看得懂；仓库级文件保证新项目不会悄悄漏掉。
- `RootNamespace` 和 `AssemblyName` 是身份。练习项目和解答项目必须使用同一个程序集名，测试才能对任意一边编译。

仓库级底线不放在每个 csproj 里复制：可空引用类型打开、警告当作错误、分析器级别 `latest`、模式 `Recommended`。这是 [`Directory.Build.props`](../../../Directory.Build.props)。有人新建项目时如果只记得写业务代码，这些仍然生效。

`Recommended` 里有一组规则（CA1510–CA1513）要求把 `throw new ArgumentNullException` 改成 `ArgumentNullException.ThrowIfNull`。那种写法是真的，也更短。本章和第 1 章要看的是分支本身，所以 [`.editorconfig`](../../../.editorconfig) 把这四条关掉了。两种写法都能编译。参考解答用的是显式 `throw`，因为课文讲的就是它。

包版本集中在 [`Directory.Packages.props`](../../../Directory.Packages.props)。项目里的 `PackageReference` 不写版本号。现在只有两样：测试用的 `xunit.v3.mtp-v2` 4.0.3，自检解析语法树用的 `Microsoft.CodeAnalysis.CSharp` 5.12.0。版本是 2026-12-04 在 nuget.org 上看到的稳定版。SDK 11.0.100 的 `dotnet new xunit --xunit-version v3` 仍会写 3.2.2，那是模板落后于源，不是「3.2.2 才是正确版本」。`dotnet new xunit` 不带参数时仍默认 v2，模板自己把 v2 标成已弃用。

## 解决方案是项目的名单

[`DotNetMastery.slnx`](../../../DotNetMastery.slnx) 把示例、练习、解答、章节测试和自检列在一起。`dotnet build` 解决方案会把它们都编译，包括你还没做的练习桩。桩能编译，是因为 `throw new NotImplementedException()` 是合法的方法体。

## 同一套测试，两个被测项目

章节测试项目里的条件引用就是这门课的练习开关。以 [`Ch00.Tests.csproj`](../tests/Ch00.Tests.csproj) 为例：

- 不传属性时 `CourseMode` 是 `Exercise`，引用 `exercises/ch00`。
- `-p:CourseMode=Solution` 改为引用 `solutions/ch00`。
- 别的取值会在构建时失败。空字符串只对非测试项目合法，那些项目不看这个开关。

两边的公开签名必须一致。`tests/self-check` 用 Roslyn 比对语法树：方法、构造函数和属性的公开形状要相同；练习里的方法体必须是且仅是 `throw new NotImplementedException();`；解答里不能留下这个桩。自检还检查每个练习文件都有同路径的解答、Markdown 相对链接指向仓库内真实路径、`chapters/**/examples` 下的项目能 `dotnet run` 并以退出码 0 结束。

因此：

| 你在做什么 | 命令 |
| --- | --- |
| 做练习 | `dotnet test --project chapters/00-environment/tests/Ch00.Tests.csproj` |
| 核对整仓解答（CI 也是这条） | `./scripts/test-solutions.sh` |
| 确认提交上来的桩仍然失败 | `./scripts/expect-exercise-failure.sh` |

最后一条是给维护者的。它先构建练习模式，再要求测试退出码非 0。桩被换成能通过的实现时，这条会失败，避免答案进了 `exercises/` 还没人发现。

CI（[`.github/workflows/ci.yml`](../../../.github/workflows/ci.yml)）在 Linux 和 Windows 上先跑解答模式，再跑「桩必须失败」。`main` 保持绿色，同时练习的起点保持红色。

## 顶层语句只有一个文件能写

`dotnet new console` 的 `Program.cs` 没有 `Main`。编译器把那些语句包进一个生成的入口。一个项目里只能有一个编译单元包含顶层语句，第二个文件再写语句会得到 **CS8802**。这是在 SDK 11.0.100 上编译两份顶层语句得到的错误号。类型声明可以放在别的文件里，示例 [`Box.cs`](../../01-fundamentals/examples/FundamentalsDemo/Box.cs) 就是这样。需要自己控制入口签名时再写显式 `Main`，测试项目不用你写，xUnit 会生成入口。

## 目录

```text
chapters/     课文、示例、测试、项目说明
exercises/    你要改的桩
solutions/    参考解答
tests/self-check
capstone/     锻坊的终点说明，还没有实现
```

第 2 章往后的目录只有目标，没有练习。进度以根目录 README 的表为准。
