# 项目、解决方案，以及这个仓库

SDK 风格的项目文件很短，短到容易以为「没有配置」。
配置在两处：这个文件里写这个项目与别的项目的差别，[`Directory.Build.props`](../../../Directory.Build.props) 里写全仓库的底线。
漏看第二处，就会以为可空和警告是某个项目自己打开的。

## 把一个 csproj 走完

[`ProbeDemo.csproj`](../examples/ProbeDemo/ProbeDemo.csproj) 只有一个属性组。
`Microsoft.NET.Sdk` 把「编译所有 `.cs`、引用基础类库、找 NuGet」收进了 SDK。
你要读的是差别：

- `OutputType` 为 `Exe` 才有入口。类库不写它。测试项目也写成 `Exe`，因为 Microsoft.Testing.Platform 把测试当成一个可执行文件启动，不再经过旧的 VSTest 宿主。
- `TargetFramework` 为 `net11.0`。仓库级文件里也写了一遍。项目文件自己看得懂；仓库级文件保证新项目不会漏。
- `RootNamespace` 和 `AssemblyName` 是身份。练习项目和解答项目必须是同一个程序集名，测试才能对任意一边编译。自检会读这两个 XML 元素并要求它们相等。

仓库级底线：可空引用类型打开、警告当作错误、分析器 `latest` / `Recommended`。
`Recommended` 里 CA1510–CA1513 要求把 `throw new ArgumentNullException` 写成 `ArgumentNullException.ThrowIfNull`。
那种写法是真的，也更短。
前两章要看的是分支本身，所以 [`.editorconfig`](../../../.editorconfig) 把这四条关掉了。
两种写法都能编译。
解答用显式 `throw`，因为课文讲的就是它。

包版本在 [`Directory.Packages.props`](../../../Directory.Packages.props)。
项目里的 `PackageReference` 不写版本号。
现在只有测试包和自检用的 Roslyn。
中央管理的意义是：不会出现两个测试项目各写一个版本，然后还原时才发现冲突。

## 解决方案是名单，不是编译器

[`DotNetMastery.slnx`](../../../DotNetMastery.slnx) 是 `dotnet new sln` 在这份 SDK 上生成的格式，不是老的 `.sln`。
它列出示例、练习、解答、章节测试和自检。
`dotnet build` 解决方案会把它们都编译，包括你还没做的桩。
桩能编译，是因为 `throw new NotImplementedException()` 是合法方法体。

添加测试项目时要加 `--include-references false`。
否则 CLI 会把测试项目引用的练习再塞进解决方案文件夹，而那个练习已经在 `exercises/` 下，文件名冲突，添加失败。
这是用这份 CLI 实际加项目时看到的行为。

## 同一套测试，两个被测程序集

[`Ch00.Tests.csproj`](../tests/Ch00.Tests.csproj) 里的条件引用就是练习开关：

- 不传属性时 `CourseMode` 是 `Exercise`，引用 `exercises/ch00`。
- `-p:CourseMode=Solution` 改为引用 `solutions/ch00`。
- 其他取值在构建时失败。空字符串只对非测试项目合法。

两边的公开签名必须一致。
`tests/self-check` 用 Roslyn 比对语法树：方法、构造函数、属性的公开形状相同；练习的方法体必须是且仅是 `throw new NotImplementedException();`；解答里不能留下这个桩。
自检还检查同路径文件配对、Markdown 相对链接、示例能 `dotnet run` 并以退出码 0 结束。

| 你在做什么 | 命令 |
| --- | --- |
| 做练习 | `dotnet test --project chapters/00-environment/tests/Ch00.Tests.csproj` |
| 核对解答 | `./scripts/test-solutions.sh` |
| 确认桩仍然失败 | `./scripts/expect-exercise-failure.sh` |

第三条给维护者。
它先构建练习模式，再要求测试退出码非 0。
桩被换成能通过的实现时，这条失败。
CI 在 Linux 和 Windows 上先跑解答，再跑这条。
`main` 可以是绿的，同时练习的起点是红的。
这不是矛盾。
绿的是解答和自检。

## 顶层语句只有一个文件

`dotnet new console` 的 `Program.cs` 没有 `Main`。
编译器把那些语句包进生成的入口。
第二个文件再写顶层语句会得到 **CS8802**。
这是在 SDK 11.0.100 上放两份顶层语句得到的错误号。
类型放在别的文件，例如第 1 章示例的 [`Box.cs`](../../01-fundamentals/examples/FundamentalsDemo/Box.cs)。
需要自己控制入口签名时再写显式 `Main`。
测试入口由 xUnit 生成，不要再写一个。

可空打开之后，把 `string?` 赋给 `string` 会得到 **CS8600**，并且因为警告当错误，构建失败。
这不是运行时的 `NullReferenceException`。
它发生在编译期。
第 1 章会再遇到它。
类型系统那一章才把可空引用类型讲完。
本章只要求你不要用 `!` 把警告按掉来让练习「通过」。

## 一次测试构建实际引用了谁

以第 0 章测试项目为例，MSBuild 求值顺序是：

1. 读到 `CourseMode`。命令行没传时，项目文件把它设成 `Exercise`。
2. `Exercise` 条件成立，`ProjectReference` 指向 `exercises/ch00/Ch00.Exercises.csproj`。
3. `Solution` 条件不成立，解答项目不被这个测试引用。
4. 解答项目如果在解决方案里，仍会被 `dotnet build` 解决方案编译，只是测试不调用它。

所以「解决方案能编译」只证明桩和解答各自能编译。
它不证明解答满足测试。
那要 `CourseMode=Solution`。
它也不证明桩仍然是桩。
那要自检去看方法体是不是 `throw new NotImplementedException()`。

三个检查回答三个问题，不要合成一个 `dotnet test`。

| 命令 | 回答的问题 |
| --- | --- |
| `dotnet build DotNetMastery.slnx` | 桩、解答、示例、测试能不能编译 |
| `dotnet test ... -p:CourseMode=Solution` | 解答的行为是否符合契约 |
| `./scripts/expect-exercise-failure.sh` | 提交上来的练习是否仍会失败 |
| `dotnet test tests/self-check` | 签名、链接、示例、桩的形状 |

学习者日常只跑第一列里的章节测试，而且不传 `CourseMode`。
红是起点。

## 检查点

1. 为什么练习和解答必须同名程序集？
2. 默认 `dotnet test` 是红的，CI 为什么可以是绿的？
3. CS8802 和 CS8600 分别在什么时候出现？
4. 仓库级属性放在 Directory.Build.props 而不是每个 csproj，防的是什么？

<details>
<summary>答案</summary>

1. 测试项目一次只引用其中一个。签名相同、程序集名相同，测试代码不用改。
2. CI 传 `CourseMode=Solution`。学习者不传，打在桩上。
3. CS8802：两个文件都有顶层语句。CS8600：可空分析认为你把可能为 null 的值交给了非空变量。
4. 防新项目悄悄关掉可空或警告。底线不靠每个人记得复制。

</details>

下一课看编译器实际发出的 IL。
项目文件只是把你送到编译器门口。
