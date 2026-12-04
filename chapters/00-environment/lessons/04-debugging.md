# 调试，以及 Debug 和 Release 的差别

调试器做的事很具体：在某一条指令前停下，看当时的局部变量，再决定下一跳是步过还是步入。工具的菜单每年都在改，这件事不变。

## 配置不是「调试版」和「正式版」的口味

SDK 风格项目在 SDK 11.0.100 上，下面两个属性是实测值（`dotnet build -getProperty:Optimize -getProperty:DefineConstants`）：

| 配置 | `Optimize` | `DefineConstants` |
| --- | --- | --- |
| Debug | `false` | `TRACE;DEBUG` |
| Release | `true` | `TRACE;RELEASE` |

Debug 不优化，所以局部变量和源码行大体还对得上。Release 允许编译器重排、内联、删掉它证明没用的写入。你在 Release 里「看不到变量」，常常是优化的结果，不是调试器坏了。

`DEBUG` 这个符号只在 Debug 配置里定义。用它包起来的检查在 Release 里不存在，不要用它承载正确性。正确性放在始终编译的代码和测试里。

本仓库的 CI 用 Release 跑测试和示例。示例里那些断言在优化打开时也必须成立。[`FundamentalsDemo`](../../01-fundamentals/examples/FundamentalsDemo/Program.cs) 对 `throw;` 和 `throw ex;` 的两个方法加了 `MethodImplOptions.NoInlining`，否则内联会把栈帧吃掉，观察本身就不成立。

## 怎么把调试器挂上

仓库带了 [`.vscode/launch.json`](../../../.vscode/launch.json)，类型是 `coreclr`，这是 C# 扩展使用的调试器形状。`program` 指向 Debug 输出里的 dll。先有一次 Debug 构建，那个路径才存在；`preLaunchTask` 会去做这件事。

Visual Studio 2026（18.x）随 .NET 11 SDK 一起提供，下载页写的是 18.12 包含 SDK 11.0.100。用它打开 `DotNetMastery.slnx` 时，断点、步过、步入、监视窗口是同一套概念。本课没有在图形界面里点过这些菜单，不以菜单路径作为要背的内容。

步过（step over）把调用当成一步。步入（step into）进入被调用的方法。想看的是方法内部就步入，想看的是调用前后的状态就步过。异常设置决定「抛出时打断」还是「未捕获时才打断」。`NotImplementedException` 在你做练习时会大量抛出，如果设置成抛出即停，调试练习会一直停在桩上。那是设置，不是业务错误。

## 一个不要用调试器去证明的结论

可选参数的默认值写在**调用点**，编进调用方的程序集。库以后把默认值从 `1` 改成 `42`，只重编译库、不重编译调用方，调用方仍得到 `1`。这是在 SDK 11.0.100 上用两个项目核对过的：先一起编译，再只改库的默认值并只构建库，运行原来的应用程序输出是 `1`。

所以默认参数不是「运行时去库里读一下当前默认值」。它是二进制兼容性的一个口子。公开 API 上新增默认参数要假设旧的调用方永远看不到新值。
