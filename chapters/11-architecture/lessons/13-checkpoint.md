# 检查点

1. 领域为什么不能引用 `MemoryEntryStore`？
2. 空标题和 null 商店，各是什么失败？
3. 这一章的 CQRS 有几个存储？
4. 四次 `InvalidOperationException` 之后、时钟不动，下一次调用是什么？
5. 前进 4 秒和前进满 5 秒，电路有何不同？
6. 两个并发的 `StampedeCache` 未命中，工厂跑几次？
7. 处理程序返回 false 时，消息还在吗？
8. `message.handle` 的父级跨度是谁？
9. Aspire 不替你决定的一件事是什么？
10. 功能开关除了 `true` 还有哪些值算开启？
11. 挂起的调用在超时满 5 秒时抛什么？
12. `HandlerLifetime` 和 `PooledConnectionLifetime` 各管什么？

<details>
<summary>答案</summary>

1. 存储是基础设施。领域只守不变量。NetArchTest 会失败。
2. 空标题是 `Result`。null 商店是 `ArgumentNullException`。
3. 一个。
4. 手写熔断是 `CircuitOpenException`。Polly 是 `BrokenCircuitException`。
5. 4 秒仍打开。满 5 秒进入半开，成功的试探会关上电路。
6. 1 次。
7. 在。`Pending` 是 1。
8. `http.server`。那一跨度的父级是 `http.client`。
9. 熔断阈值，或缓存的新鲜窗口。
10. 没有。`TRUE` 可以，因为它就是 `true`。`yes` 和 `1` 不行。
11. `TimeoutException`，消息是 `The call timed out.`。
12. 前者轮换处理器。后者限制池里一条连接的寿命。

</details>

## 示例的一整段

`ArchitectureDemo` 在假时钟 `2026-12-12T08:00:00Z` 上跑手写熔断，然后算退避，再跑追踪和开关。
成功时标准输出是：

```text
fail1=InvalidOperationException
fail2=InvalidOperationException
fail3=InvalidOperationException
fail4=InvalidOperationException
open=CircuitOpenException
after-4s=CircuitOpenException
half-open=ok
retry-ms=200,400,800
trace-parent-ok=true
flag-cache=true
flag-missing=false
entry=ship events=1
ArchitectureDemo: ok
```

`fail1` 到 `fail4` 是四次依赖失败，电路还没打开。
`open` 才是打开后的拒绝。
`after-4s` 证明断开时长不是 4 秒。
`half-open=ok` 是再前进 1 秒之后的试探。
`retry-ms` 是没有抖动的指数，不是某一次随机抽样。
`trace-parent-ok` 不打印 span id。
id 每次运行都变，关系不变。
`flag-missing` 是没有键的 `Imports`，不是配了 false 的 `Cache`。
`events=1` 是创建时的领域事件，还没有重命名。

任何一行 `Expect` 失败，名字会打到标准错误，进程退出码是 1。
自检把退出码 0 当成回归。
课文里的这几行和程序不一致时，改课文。

示例不打印超时、缓存和收件箱。
那三组在测试里，用门和假时钟，不靠标准输出。
超时的断言是：前进 4 秒任务未完成，再前进 1 秒得到 `The call timed out.`。
缓存的断言是：并发未命中时工厂次数是 1。
收件箱的断言是：处理失败后 `Pending` 仍是 1。

## 失败时先看哪一条

架构测试红，先看类型名，不要放宽 `IsSuccessful`。
领域文件里多出来的 using 通常就是原因。

熔断测试红，先分清是第四次调用还是第五次。
第四次仍应是 `InvalidOperationException`。
第五次才是打开。
4 秒和 5 秒不要合成一次 `Advance`。
手写那一行红、Polly 那一行绿时，先看采样窗口是不是用了 `>=`。

缓存测试红，先看工厂计数是在锁内增加的，还是在 await 之后。
计数若在 await 之后，第二个调用会再启动一个工厂。
陈旧窗口的测试若读到 `b` 而不是 `a`，说明调用在等刷新，没有先返回旧值。

追踪测试红，先看是不是 `NotSupportedException`。
那是同步 `Send` 没有实现。
若是父级 id 对不上，检查 `traceparent` 是否来自客户端活动的 `Id`。
若是服务器跨度没有记录，检查 `AddSource` 的名字是不是 `DotNetMastery.Chapter11`。

开关测试红，先看字符串里有没有空格。
`OrdinalIgnoreCase` 不去掉空白。
`yes` 变绿，说明比较被换成了更宽的解析。

超时测试红，先看 4 秒那一次是不是已经完成。
定时器必须走传入的 `TimeProvider`。
用系统时钟的 `CancelAfter`，假时钟前进不会触发它。

收件箱测试红，先看失败路径有没有把消息取出。
`Pending` 若在失败后变成 0，确认发生在处理之前。

## 这一章故意不证明的事

不证明 Polly 抖动的某一次随机延迟。
间隔测试用的是没有抖动的指数。
不证明真实 DNS 变更。
HTTP 测试用桩，寿命属性可以精确比较。
不启动 Aspire AppHost。
四行组合说明用字符串断言，不靠仪表板。
不把消息代理拉进 CI。
通道代替那一跳，父级关系仍要接上。

## 可运行的例子

```bash
dotnet run --project chapters/11-architecture/examples/ArchitectureDemo -c Release
dotnet test --project chapters/11-architecture/tests/Ch11.Tests.csproj -c Release -p:CourseMode=Solution
```

示例的最后一行是 `ArchitectureDemo: ok`。
不传 `CourseMode` 时测试引用练习。
练习的方法体只有 `throw new NotImplementedException();`。
解答模式必须全绿，练习模式必须失败。
两条都成立，桩才仍是桩。
