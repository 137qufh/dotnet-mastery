# 检查点

这一章把「测试在说什么」和「宿主在怎么跑」分开。
MTP 的总结数的是用例，包括跳过。
VSTest 的那句 `Passed!` 是另一套文本。
断言锁合同：合并后的区间、更早的忙碌日、修剪后的通知、假时钟拨动之后的到期。

## 数据、设计和替身

`[InlineData]`、`[MemberData]` 和 `[ClassData]` 是同一条理论的三种供数方式。
夹具共享只读的起点，不共享会变的计数。
手写的 `RecordingNotifier` 留下字符串。
NSubstitute 的 `Received` 检查调用。
返回值仍然要断言。

1. 空白消息为什么要同时看返回值和通知列表？

## 属性和快照

相接的闭区间 `[1,2]` 与 `[3,4]` 并成 `[1,4]`。
种下的合并漏掉相接，缩小停在点 0 和点 1。
快照里的日子保留，`generated=` 被换成 `<clock>`。

2. 缩小的终点为什么比某一次的种子重要？

## 接缝、宿主和分数

种子 1 的前两掷在这次 SDK 上是 2 和 1。
合同是重放相等。
`/health` 的正文是 `ok`。
没有 Docker 时容器测试跳过。
Stryker 在 VSTest 小项目上，从只测 `Band(95)` 的 16.67% 到补边界后的 94.44%。
覆盖率在补上「平局之后又出现一次」之前是 109/110 行、65/66 分支。
缺的是 `Seen` 返回 true 的那一行。
补上之后同一命令是 110/110 和 66/66。
`Length >= 0` 在 100% 下仍然没有区分度。

3. 16.67% 和 94.44% 之间，产品代码变了吗？
4. 为什么 100% 的 `CoverageSample` 仍可能在说谎？

## 不稳定

已完成的任务不会因为 `ConfigureAwait(false)` 换线程。
还被线程池根着的任务不会在这次收集里终结。
这两件都是顺序问题。
睡眠不建立顺序。

5. 修那两个 CI 失败时，为什么没有把断言改成「ui 或 none 都可以」？

## 练习模式留下哪五条

`CourseMode=Exercise` 时本章套件是 173 失败、5 通过、1 跳过，退出码 2。
通过的五条不调用练习存根：

- `ClassOriginTests.The_class_fixture_is_the_injected_instance`
- `CollectionOriginTests.The_collection_fixture_has_the_same_fixed_start`
- `SecondCollectionOriginTests.A_second_class_in_the_collection_sees_that_start`
- `DrillTests.The_origin_fixture_offset_is_utc`
- `HostTests.Health_returns_ok`

跳过的仍是容器那一条。
自检脚本只要求这个项目的退出码不是 0。
五条通过不代表练习做完了。

## 常见错误

- 用 VSTest 的输出格式解析 MTP 的总结。
- 把 received 快照提交进仓库。
- 用覆盖率的百分比代替「改一个符号测试会不会红」。
- 在夹具里累加，再断言精确次数。

## 可运行的例子

```bash
dotnet run --project chapters/08-testing/examples/TestDemo
dotnet test --project chapters/08-testing/tests/Ch08.Tests.csproj -c Release -p:CourseMode=Solution
```

示例以 `TestDemo: ok` 结束。
套件在没有 Docker 时有一条 skipped。

<details>
<summary>答案</summary>

1. 两者是同一条规则的两侧。只锁一边时，另一边可以是错的。
2. 种子重放某一次随机。缩小留下的才是仍然失败的最小输入。
3. 没有。只加了测试。
4. `Length >= 0` 对所有真实字符串都为真。执行过这个条件不等于比较写对了。
5. 那样会把「必须离开 UI 上下文」和「必须看到未观察异常」这两条合同拆掉。修的是完成和收集的顺序。

</details>
