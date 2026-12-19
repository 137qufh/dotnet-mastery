# .NET 宝典

从零写到能把运行时、框架和诊断放在同一个设计里的中文课程。练习要有数量，也要有做完之后仍然记得的难题。代码标识符用英文，课文用中文。

第 0 到第 12 章和毕业设计都已经写完。每一章有课文、可运行示例、练习、参考解答和本章项目。终点是能启动的锻坊服务，行为和评分在 [capstone/README.md](capstone/README.md)。

## 版本

核对日期：**2026-12-19**。

| 事实 | 值 | 怎么核对的 |
| --- | --- | --- |
| 当前 STS | .NET 11，2026-11-10 发布，最新补丁 11.0.1（2026-12-08），支持到 2028-11-14 | [.NET 支持政策](https://dotnet.microsoft.com/platform/support/policy/dotnet-core) |
| 当前 LTS | .NET 10，补丁 10.0.16（2026-12-08），支持到 2028-11-14 | 同一页 |
| 本仓库 SDK | 11.0.100，`rollForward` 为 `latestPatch`，不要预览版 | [`global.json`](global.json)，`dotnet --version` |
| 语言 | C# 15.0 | `net11.0` 的默认值；`dotnet build -getProperty:LangVersion` 得到 `15.0` |
| 测试 | xUnit v3，包 `xunit.v3.mtp-v2` 4.0.4，运行器 Microsoft.Testing.Platform | nuget.org；SDK 模板仍默认 v2，v3 模板还写着 3.2.2 |

两条支持线的结束日现在落在同一天。选 LTS 不会比选当前 STS 多得到几年补丁。下载页把 .NET 11 标成推荐安装，默认语言是 C# 15（联合类型、`closed` 层次、带标签的 `break` / `continue`）。课程跟这一条，不维护第二套 `net10.0` 代码。企业留在 .NET 10 通常是依赖和变更窗口，不是日历。

`latestPatch` 接受 11.0.1xx 的安全补丁，拒绝 11.0.2xx 功能带。功能带经常连着新的编译器警告，而本仓库把警告当成错误。

## 为什么是这个顺序

反馈回路先于语言。第 0 章结束时你能构建、运行、调试，并且知道失败的测试是练习的起点。

语言的表面先于类型系统。类型系统里的反例（装箱、可变结构体、可空、穷尽的 `switch`）需要你已经读得懂控制流。集合和 LINQ 放在类型之后，因为它们就是泛型和接口；延迟执行则是后面所有「这段代码什么时候真正跑」的原型。

内存紧跟集合：你刚写完会分配的查询，就去测量它。异步放在内存之后，因为状态机、`ValueTask` 和同步上下文只有在你分得清堆上有什么的时候才具体。元编程解释库里的魔法（特性、表达式树、源生成器）。运行时把 JIT、IL、AOT 和裁剪接上，并说明反射为什么和 Native AOT 冲突。

测试的设计故意不放在最前。第 0 章和第 1 章已经用 xUnit 当裁判。第 8 章才讨论替身、属性测试和快照，那时你有异步、发布配置和失败模式可以测。ASP.NET Core 是这些机制的第一个大型宿主。数据放在 Web 之后，持久化才有应用服务可挂，而不是一个单独的玩具 `DbContext`。弹性和可观测性放在数据之后，因为它们需要一个会失败的依赖。诊断和发布收束这条链路。毕业设计不再引入新机制。

Blazor、MAUI、桌面 UI 不在主线里。它们是界面栈。这门课走语言、运行时、服务器和数据。

## 路线图

| 章 | 标题 | 状态 | 锻坊加上的一层 |
| --- | --- | --- | --- |
| [00](chapters/00-environment/README.md) | 环境与工具链 | 已完成 | 启动自检 |
| [01](chapters/01-fundamentals/README.md) | C# 基础 | 已完成 | 内存日志内核 |
| [02](chapters/02-type-system/README.md) | 类型系统 | 已完成 | 封闭的领域类型 |
| [03](chapters/03-collections-linq/README.md) | 集合、LINQ 与执行模型 | 已完成 | 报表查询与延迟执行 |
| [04](chapters/04-memory-performance/README.md) | 内存、GC 与性能 | 已完成 | `Span<T>` 热路径和基准 |
| [05](chapters/05-async-concurrency/README.md) | 异步、线程与并行 | 已完成 | 有界通道导入 |
| [06](chapters/06-metaprogramming/README.md) | 反射、特性、源生成器、表达式树 | 已完成 | 审计描述的源生成器 |
| [07](chapters/07-runtime/README.md) | JIT、IL、程序集、AOT、裁剪 | 已完成 | 探针的 AOT / 裁剪记录 |
| [08](chapters/08-testing/README.md) | 测试 | 已完成 | 属性测试和快照 |
| [09](chapters/09-aspnetcore/README.md) | ASP.NET Core | 已完成 | HTTP、gRPC、SignalR |
| [10](chapters/10-data/README.md) | EF Core、Dapper、事务 | 已完成 | 持久化和迁移 |
| [11](chapters/11-architecture/README.md) | 架构与分布式基础 | 已完成 | 重试、缓存、追踪 |
| [12](chapters/12-diagnostics-deploy/README.md) | 诊断、容器、CI | 已完成 | 镜像和排障步骤 |
| [毕业设计](capstone/README.md) | 锻坊 | 已完成 | 把上面的层收成一个服务 |

每一章都含课文、可运行示例、广度练习、带星号的难题、参考解答和本章项目。毕业设计把这些层收成一个能启动的服务，并附设计备忘。

## 锻坊

毕业设计是一个个人工程日志服务，不是最后才出现的新题目。第 0 章回答这台机器能不能编译，第 1 章在内存里把条目的不变量定下来，第 2 章把非法输入收成封闭的决定，第 3 章把报表查询和延迟执行放在同一条日志上，第 4 章把报表文本的热路径留在 `Span<T>` 上，第 5 章用有界通道把导入变成可取消的生产者和工人，第 6 章用源生成器写出审计描述，不再在运行时反射那些类型，第 7 章记下探针能不能裁剪、能不能 AOT，以及插件上下文能不能卸掉，第 8 章用属性测试和快照锁住平局日和一天的报表文本，第 9 章把同一份日志收成 HTTP、gRPC 和 SignalR，第 10 章用 EF Core 把日志、迁移和发件箱放进 SQLite，并用 Dapper 跑一条参数化的报表，第 11 章给出会失败的出站调用：熔断、单飞缓存，以及从 HTTP 穿到通道的追踪。第 12 章加上结构化日志、指标、健康探针、体面停止和容器镜像。终点的行为和评分在 [capstone/README.md](capstone/README.md)。

## 怎么用

安装 [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)。在仓库根目录：

```bash
dotnet --version
dotnet run --project chapters/00-environment/examples/ProbeDemo
dotnet run --project chapters/01-fundamentals/examples/FundamentalsDemo
```

两个示例都应退出码 0，并分别打印 `ProbeDemo: ok` 和 `FundamentalsDemo: ok`。

建议按章号往下读。每一章的 README 写了阅读顺序和动手命令。先自己做 `exercises/` 里的桩，再对照 `solutions/`。不要把解答抄进练习再当成自己写的。

做第 1 章练习：

```bash
dotnet test --project chapters/01-fundamentals/tests/Ch01.Tests.csproj
```

不传 `CourseMode` 时测试引用练习。桩会抛 `NotImplementedException`，所以一开始是红的。这是起点。

对照解答：

```bash
dotnet test --project chapters/01-fundamentals/tests/Ch01.Tests.csproj -p:CourseMode=Solution
```

读完第 12 章之后做毕业设计。先跑自检，再启动服务：

```bash
export Forge__SigningKey=0123456789abcdef0123456789abcdef
dotnet run --project solutions/capstone -- --check
dotnet test --project capstone/tests/Capstone.Tests.csproj -c Release -p:CourseMode=Solution
```

整仓健康检查，也是 CI 的第一条：

```bash
./scripts/test-solutions.sh
```

调试用 Debug 配置。[`.vscode/launch.json`](.vscode/launch.json) 指向两个示例的 Debug 输出。Release 会打开优化，局部变量可能对不上源码，第 0 章解释了这一点。

## 仓库地图

```text
chapters/          课文、示例、章节测试
exercises/         桩。方法体只有 NotImplementedException
solutions/         参考解答。公开签名必须和练习一致
tests/self-check/  签名、链接、示例、桩的形状
capstone/          毕业设计说明、设计备忘、排障步骤、镜像和测试
```

测试项目如何在两边之间切换，写在第 0 章。[`CONTRIBUTING.md`](CONTRIBUTING.md) 是维护者的检查命令。[`docs/chapter-template.md`](docs/chapter-template.md) 是新章节的结构。

自检在解答模式里一起跑：每个练习文件都有同路径解答、公开 API 一致、练习仍是桩、解答不是桩、Markdown 相对链接指向仓库内的文件、示例能跑完。CI 在 `ubuntu-latest` 和 `windows-latest` 上先跑解答模式，再确认练习模式确实失败。[`.github/workflows/ci.yml`](.github/workflows/ci.yml)

## 进度

| 部分 | 课文 | 示例 | 练习与测试 | 解答 | 项目 |
| --- | --- | --- | --- | --- | --- |
| 第 0 章 环境 | 有 | 有 | 有 | 有 | 锻坊探针 |
| 第 1 章 基础 | 有 | 有 | 有 | 有 | 日志内核 |
| 第 2 章 类型 | 有 | 有 | 有 | 有 | 封闭决定 |
| 第 3 章 集合 | 有 | 有 | 有 | 有 | 报表查询 |
| 第 4 章 内存 | 有 | 有 | 有 | 有 | Span 热路径 |
| 第 5 章 异步 | 有 | 有 | 有 | 有 | 有界通道导入 |
| 第 6 章 元编程 | 有 | 有 | 有 | 有 | 审计描述生成器 |
| 第 7 章 运行时 | 有 | 有 | 有 | 有 | 探针的 AOT / 裁剪记录 |
| 第 8 章 测试 | 有 | 有 | 有 | 有 | 属性测试和快照 |
| 第 9 章 ASP.NET Core | 有 | 有 | 有 | 有 | HTTP、gRPC、SignalR |
| 第 10 章 数据 | 有 | 有 | 有 | 有 | 持久化和迁移 |
| 第 11 章 架构 | 有 | 有 | 有 | 有 | 重试、缓存、追踪 |
| 第 12 章 诊断 | 有 | 有 | 有 | 有 | 镜像和排障步骤 |
| 毕业设计 | 有 | 有 | 有 | 有 | 锻坊服务 |

## 许可证

[MIT](LICENSE)
