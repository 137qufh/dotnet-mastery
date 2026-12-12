# 08 测试

状态：**已完成**。

xUnit v3 的 `[Fact]`、`[Theory]` 和夹具决定一组测试怎么跑。Microsoft.Testing.Platform 是这个仓库的宿主，VSTest 是另一套总结文本，Stryker 5.2 仍站在 VSTest 那一侧。断言锁行为：区间怎么并、平局日取哪一天、空白消息发不发送。属性测试在小范围里抽输入。快照锁住一天的文本，时钟先清洗。

示例 [`TestDemo`](examples/TestDemo/Program.cs) 打印 `merged=1..4`、`busy=2026-12-05`、`roll=2,1`、`due=True waiting=False` 和 `band=A/F`。它以 `TestDemo: ok` 结束。

## 阅读顺序

1. [xUnit v3 的模型](lessons/01-xunit.md)
2. [Microsoft.Testing.Platform 和 VSTest](lessons/02-platform.md)
3. [测试设计](lessons/03-design.md)
4. [手写替身和 NSubstitute](lessons/04-doubles.md)
5. [属性测试和缩小](lessons/05-properties.md)
6. [快照和清洗](lessons/06-snapshots.md)
7. [时间、随机和 IO 接缝](lessons/07-seams.md)
8. [集成测试和容器](lessons/08-integration.md)
9. [Stryker 突变](lessons/09-mutation.md)
10. [覆盖率，以及它为什么会说谎](lessons/10-coverage.md)
11. [不稳定的测试](lessons/11-flakes.md)
12. [检查点](lessons/12-checkpoint.md)
13. [项目：日志的属性和快照](lessons/13-project-journal.md)

## 动手

```bash
dotnet run --project chapters/08-testing/examples/TestDemo
dotnet test --project chapters/08-testing/tests/Ch08.Tests.csproj
```

不传 `CourseMode` 时测试引用练习。对照解答：

```bash
dotnet test --project chapters/08-testing/tests/Ch08.Tests.csproj -p:CourseMode=Solution
```

练习在 [`exercises/ch08`](../../exercises/ch08)。解答在 [`solutions/ch08`](../../solutions/ch08)。健康检查宿主在 [`host/HealthHost`](host/HealthHost)，由测试项目引用，不作为示例启动。

## 交给锻坊的一层

平局日取更早的日期，一天的报表文本用快照锁住，时钟行先清洗。通知和存储用替身。区间合并用属性测试守住「覆盖的点不变、相接的闭区间要并」。
