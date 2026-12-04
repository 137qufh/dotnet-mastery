# 调试，以及 Debug 和 Release

调试器做的事很具体：在某条指令前停下，看当时的局部变量，再决定步过还是步入。
菜单每年都在改。
不变的是：你停下的是某一次构建的产物，而那次构建的配置决定了局部变量还在不在。

## 配置不是两种口味

SDK 风格项目在 SDK 11.0.100 上，`dotnet build -getProperty:Optimize -getProperty:DefineConstants` 的结果是：

| 配置 | Optimize | DefineConstants |
| --- | --- | --- |
| Debug | false | TRACE;DEBUG |
| Release | true | TRACE;RELEASE |

练习 [`BuildDefaults`](../../../exercises/ch00/BuildDefaults.cs) 把这两列写成函数。
Debug 不优化，局部变量和源码行大体还对得上。
Release 允许重排、内联、删掉编译器证明观察不到的写入。
你在 Release 里「看不到变量」，先查是不是 `Optimize=true`，不要先怀疑调试器。

`DEBUG` 只在 Debug 里定义。
用它包起来的检查在 Release 里不存在。
正确性放在始终编译的代码和测试里。
CI 用 Release 跑测试和示例，所以示例里的断言在优化打开时也必须成立。

[`FundamentalsDemo`](../../01-fundamentals/examples/FundamentalsDemo/Program.cs) 对 `throw;` 和 `throw ex;` 的方法加了 `MethodImplOptions.NoInlining`。
没有它，Release 可能把 `Inner` 内联进 `Outer`，栈上不再有那个名字，你就分不清是 `rethrow` 保留了帧，还是优化把帧吃掉了。
观察手段本身必须先站住。

## 调试器怎么挂

[`.vscode/launch.json`](../../../.vscode/launch.json) 的类型是 `coreclr`，这是 C# 扩展使用的调试器形状。
`program` 指向 **Debug** 输出里的 dll：

```text
chapters/00-environment/examples/ProbeDemo/bin/Debug/net11.0/ProbeDemo.dll
```

先有一次 Debug 构建，这个路径才存在。
`preLaunchTask` 会去做。
Release 输出在 `bin/Release/...`，挂错目录就等于在调试另一份程序。

Visual Studio 2026（18.x）随 .NET 11 SDK 提供。
下载页写的是 18.12 包含 SDK 11.0.100。
用它打开 `DotNetMastery.slnx` 时，断点、步过、步入、监视是同一套概念。
本课没有在图形界面里点过这些菜单，不以菜单路径作为要背的内容。

步过把调用当成一步。
步入进入方法。
想看调用前后的状态就步过，想看方法内部就步入。
`NotImplementedException` 在你做练习时会大量抛出。
如果设置成「抛出即停」，调试会一直停在桩上。
那是设置，不是业务错误。

## 可选参数编进调用方

默认值是常量，写在调用点，编进调用方的程序集。
库把默认值从 `1` 改成 `42`，只重编译库、不重编译调用方，调用方仍得到 `1`。
这是在 SDK 11.0.100 上用两个项目核对过的。

所以默认参数不是「运行时去库里读当前默认值」。
公开 API 上新增默认参数，要假设已经编译好的调用方永远看不到新值。
新增重载往往比改默认值更不容易骗到旧程序。
第 1 章的 [`Calls`](../../../exercises/ch01/Calls.cs) 用 `params` 和 `ref`，不用默认参数来传递会变化的策略。

## 和日志相比

在方法入口打印参数，看见的是这次调用的值，看不见 IL 是 `add` 还是 `add.ovf`，也看不见 Release 删掉的局部变量。
打印适合确认数据。
调试器适合确认控制流停在哪一行。
两者都替代不了测试：测试在没有人坐在前面时仍然运行。

## 一次「只改了库」的构建

把默认参数实验按构建产物拆开，就看得清为什么旧程序不变。

1. 库方法是 `int Answer(int value = 1) => value;`，应用程序调用 `Answer()`。一起构建。应用程序的 IL 在调用点已经把 `1` 压栈。
2. 把库改成默认值 `42`，只构建库。库的元数据里默认值变了。
3. 不重新构建应用程序，直接运行原来的 dll。输出仍是 `1`。

调用方没有去库里读默认值。
它在自己被编译的那一次把常量抄走了。
这是 SDK 11.0.100 上两个项目的实测，不是对规范的转述。
所以调试「为什么线上还是旧默认值」时，要看的是调用方的构建时间，不是库文件的修改时间。

调试器附着的也是某一次构建。
`launch.json` 指向 `bin/Debug/net11.0/ProbeDemo.dll`。
你如果上次用 Release 构建，Debug 目录可能是旧的，甚至不存在。
断点打在新源码上、调试器却加载旧 dll，现象是「断点是空心的」。
先看路径里的配置名，再看源码。

## 检查点

1. Release 里局部变量消失，第一反应查什么？
2. 为什么观察 `throw;` 的示例要禁止内联？
3. 只更新库的默认参数，旧的调用方会看到新值吗？
4. `launch.json` 里的 dll 为什么在 `Debug` 目录？

<details>
<summary>答案</summary>

1. `Optimize` 是不是 true。Release 允许内联和删除观察不到的写入。
2. 否则 `Inner` 可能被内联进 `Outer`，栈上没有那个名字，实验失效。
3. 不会。默认值编在调用方。核对结果是库改成 42 之后，旧程序仍输出 1。
4. 调试要对着未优化、带调试符号的那份输出。Release 是另一份产物。

</details>
