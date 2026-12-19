# 毕业设计：锻坊

状态：**已完成**。

锻坊是一个个人工程日志服务。它从第 0 章的环境探针和第 1 章的内存内核长出来，而不是在最后一周新起一个题目。各章交给它的那一层：

| 章 | 加上的一层 |
| --- | --- |
| 00 | 启动自检：SDK、TFM、配置 |
| 01 | 内存日志：校验、查找、汇总、改标题、行解析 |
| 02 | 封闭的领域类型，可空引用类型零警告 |
| 03 | 报表查询，以及延迟执行发生在哪里 |
| 04 | 报表热路径的 `Span<T>` 与基准 |
| 05 | 有界通道导入，取消与背压 |
| 06 | 源生成器产生的审计描述 |
| 07 | 探针的 Native AOT / 裁剪发布记录 |
| 08 | 状态机的属性测试，报表的快照 |
| 09 | Minimal API、中间件、选项、一种认证、gRPC 与 SignalR |
| 10 | EF Core、迁移、一条 Dapper 报表、事务 |
| 11 | 出站重试、缓存、贯穿请求的追踪 |
| 12 | 镜像、CI、一份追踪步骤 |

毕业设计不引入新的机制。参考实现在 [`solutions/capstone`](../solutions/capstone)，练习桩在 [`exercises/capstone`](../exercises/capstone)。四个设计问题的答案在 [design-memo.md](design-memo.md)。

## 运行

安装 .NET 11 SDK 之后，在仓库根目录：

```bash
export Forge__SigningKey=0123456789abcdef0123456789abcdef
dotnet run --project solutions/capstone -- --check
```

自检通过时打印 `Forge: ok`，退出码 0。签名密钥短于 32 字节时非零退出。

启动服务：

```bash
export Forge__SigningKey=0123456789abcdef0123456789abcdef
dotnet run --project solutions/capstone
```

对照解答跑测试：

```bash
dotnet test --project capstone/tests/Capstone.Tests.csproj -c Release -p:CourseMode=Solution
```

不传 `CourseMode` 时测试引用练习。桩会抛 `NotImplementedException`，所以一开始是红的。

容器：

```bash
docker build -f capstone/Dockerfile -t forge .
docker run --rm -e Forge__SigningKey=0123456789abcdef0123456789abcdef -p 8080:8080 forge
```

## 运行时的最低行为

- 进程启动时跑第 0 章那种自检，不满足则非零退出。实现是 [`ForgeSelfCheck.Run`](../solutions/capstone/SelfCheck.cs)。
- 能通过 HTTP 添加条目、按标签列出、改标题、跑报表，并用有界通道导入。非法输入返回 RFC 9457 `ProblemDetails`，而不是 500 和一个空体。
- 重启之后条目还在。空库上 [`ForgeStore.Migrate`](../solutions/capstone/Store.cs) 建起模式。
- 改标题和发件箱处在 [设计备忘](design-memo.md) 写明的事务边界上。报表查询用参数化的 Dapper。
- 出站调用会失败。重试、超时、熔断和单飞缓存在 [`OutboundGateway`](../solutions/capstone/Outbound.cs)。
- 一次创建请求能在追踪里同时看到 `forge.http`、`forge.db` 和 `forge.outbound`。
- `dotnet test` 覆盖状态规则和端点。属性测试锁着平局日和重复标题。一天的报表有 Verify 快照。

## 设计备忘要回答的问题

1. 哪一条不变量是第 1 章就定下的，后面没有改口？
2. 你拒绝了哪种扩展（例如把标签搜索做成全文索引）？在什么负载下你会收回这个拒绝？
3. 发布物是 JIT 还是 AOT？反射或源生成器留在哪一侧，为什么？
4. 至少一次投递如果重复，哪一个操作是幂等的，哪一个不是？

答案在 [design-memo.md](design-memo.md)。

## 评分

每一项独立。缺证据就是缺那一项，不靠「整体感觉」补。

| 项 | 通过的证据 |
| --- | --- |
| 正确性 | 上面的最低行为能在干净的机器上按本页的命令跑通 |
| 失败行为 | 空白标题、重复标题、过期或错误的认证、出站超时，各有一个断言 |
| 数据 | 迁移可以在空库上建起模式；报表查询与修改的事务边界写在备忘里并与代码一致 |
| 测试 | 状态规则有属性测试；端到端测试不依赖本机路径 |
| 可操作性 | 容器能启动；CI 构建并测试；[runbook.md](runbook.md) 写明卡住时先采 counters 还是 trace |
| 取舍 | 四个备忘问题都有答案，而且答案指向具体代码 |
