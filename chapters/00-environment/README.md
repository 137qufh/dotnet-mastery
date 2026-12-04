# 00 环境与工具链

状态：**已完成**。课文、可运行示例、练习、参考解答和本章项目都在。

这一章不教语言的全貌。它让你在自己的机器上得到一条可靠的反馈回路：改代码、构建、运行、看测试、用调试器停在某一行。后面每一章都假设这条回路已经存在。

## 阅读顺序

1. [SDK、运行时、目标框架](lessons/01-sdk-runtime-tfm.md)
2. [安装、global.json 与命令](lessons/02-install-and-cli.md)
3. [项目、解决方案，以及这个仓库](lessons/03-projects-and-this-repo.md)
4. [调试，以及 Debug 和 Release 的差别](lessons/04-debugging.md)
5. [检查点](lessons/05-checkpoint.md)
6. [本章项目：锻坊探针](lessons/06-project-probe.md)

## 动手

示例（应当打印 `ProbeDemo: ok` 并以退出码 0 结束）：

```bash
dotnet run --project chapters/00-environment/examples/ProbeDemo
```

练习在 [`exercises/ch00`](../../exercises/ch00)。测试默认打在练习上，桩会抛 `NotImplementedException`，所以失败是起点，不是仓库坏了：

```bash
dotnet test --project chapters/00-environment/tests/Ch00.Tests.csproj
```

参考解答在 [`solutions/ch00`](../../solutions/ch00)。对照用，不要把它复制进练习再假装自己写过。维护者用下面的命令对解答跑同一套测试：

```bash
dotnet test --project chapters/00-environment/tests/Ch00.Tests.csproj -p:CourseMode=Solution
```

## 交给锻坊的一层

[`ProbeReport`](../../exercises/ch00/ProbeReport.cs) 是锻坊以后启动时的自检：SDK 是否够新、目标框架是不是 `net11.0`、配置名是不是 Debug 或 Release。星号题 [`DotnetInfoParser`](../../exercises/ch00/DotnetInfo.cs) 读取 `dotnet --info` 的文本。服务本身还没有，先把「这台机器能不能编译这门课」说清楚。
