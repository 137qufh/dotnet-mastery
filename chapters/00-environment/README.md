# 00 环境与工具链

状态：**已完成**。课文、可运行示例、练习、参考解答和本章项目都在。

这一章让你在自己的机器上得到一条可靠的反馈回路，并且知道 `dotnet build` 交出去的是 IL，不是源码，也不是机器码。

## 阅读顺序

1. [SDK、运行时、目标框架](lessons/01-sdk-runtime-tfm.md)
2. [安装、global.json 与命令](lessons/02-install-and-cli.md)
3. [项目、解决方案，以及这个仓库](lessons/03-projects-and-this-repo.md)
4. [编译器发出的 IL](lessons/04-compiler-and-il.md)
5. [调试，以及 Debug 和 Release](lessons/05-debugging.md)
6. [检查点](lessons/06-checkpoint.md)
7. [本章项目：锻坊探针](lessons/07-project-probe.md)

## 动手

```bash
dotnet run --project chapters/00-environment/examples/ProbeDemo
dotnet test --project chapters/00-environment/tests/Ch00.Tests.csproj
```

示例应当打印 `ProbeDemo: ok`。练习在 [`exercises/ch00`](../../exercises/ch00)。桩抛 `NotImplementedException` 时测试是红的，这是起点。

```bash
dotnet test --project chapters/00-environment/tests/Ch00.Tests.csproj -p:CourseMode=Solution
```

## 交给锻坊的一层

[`ProbeReport`](../../exercises/ch00/ProbeReport.cs) 是以后启动时的自检。星号题 [`DotnetInfoParser`](../../exercises/ch00/DotnetInfo.cs) 读取 `dotnet --info` 的文本。服务本身还没有。
