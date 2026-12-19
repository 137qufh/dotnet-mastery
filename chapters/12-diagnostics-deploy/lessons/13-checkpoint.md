# 检查点

1. 最低级别是 Warning 时，插值洞在这次测量里调用了几次？
2. 示例里 `journal.adds` 的累计值是多少？
3. 数据库断开时，就绪和存活各是什么？
4. 高 CPU 时先看哪个工具？
5. 这次看到的 GC 开始事件名是什么？
6. .NET 11 的 chiseled 标签是什么？
7. 文件和环境都有同一个键时，读到哪一个？
8. 停止后新的 `/work` 是什么状态码？
9. `11.0.200` 算不算钉住的 SDK？
10. 不信任的客户端伪造转发头时，结果是什么？
11. 收集器在示例样本上给出什么分类？
12. 停止后进行中的 `/work` 最后返回什么？

<details>
<summary>答案</summary>

1. 1 次。
2. 2。
3. 就绪 Unhealthy。存活 Healthy。HTTP 上是 503 和 200。
4. `dotnet-counters`。
5. `GCStart_V2`。
6. `11.0-resolute-chiseled`。
7. 环境里的值。
8. 503。
9. 不算。
10. 仍是它自己的远程地址。
11. `MemoryLeak`。
12. 200，正文 `done`。

</details>

## 示例的一整段

`DiagnosticsDemo` 成功时打印：

```text
log=Added entry 1 for ada
interpolated=added ship x holes=1
adds=2
duration-sum=12
queue=3
ready-db-down=Unhealthy
live-db-down=Healthy
signal=MemoryLeak
dockerfile-problems=0
DiagnosticsDemo: ok
```

`holes=1` 说明插值洞被求值了。
`ready-db-down` 和 `live-db-down` 说明数据库失败只打就绪。
`signal=MemoryLeak` 来自保留量连续上升的样本。
`dockerfile-problems=0` 说明提交的 Dockerfile 通过校验。

任何一行断言失败，名字会打到标准错误，退出码是 1。
自检把退出码 0 当成回归。

## 失败时先看哪一条

日志测试红，先看最低级别。
Information 的添加日志在 Warning 上不应留下行。

指标测试红，先看有没有在观察之后读取可观察仪表。

健康测试红，先分清是就绪还是存活。
数据库断开时存活仍应成功。

监听器测试红，先看有没有等待 `GCStart_V2`。
Collect 返回不等于事件已经送到。

容器测试红，先看标签是不是 `11.0-resolute-chiseled`，用户是不是 `$APP_UID`。

停止测试红，先看是否先等到请求开始，再调用停止。
释放进行中的请求要放在 503 断言之后。

收集器测试红，先看分类顺序。
泄漏优先于慢请求。
p99 等于 200 不是慢。

## 这一章故意不证明的事

不证明某一次生产事故的 CPU 百分比。
计数器数字是这一次探针上的测量。
不在没有 Docker 的机器上构建镜像。
构建测试会跳过，静态校验仍然运行。
不连接真实的 Key Vault。
不把 `dotnet-counters` 的速率写进单元测试。

## 数字从哪一次测量来

插值洞的 1 次，来自最低级别为 Warning 的日志探针。
计数器 CSV 里的 1240 和用户态 CPU，来自 `dotnet-counters collect`。
gcdump 的 41 个大字节数组，来自同一次探针。
可用内存 11234 MB，来自那次 `GC.GetGCMemoryInfo`。
示例的 adds 2、queue 3、`MemoryLeak`，来自 `DiagnosticsDemo`。
换机器之后，工具数字要重测。
测试锁住的是分类规则和状态码，不是那一次的 CPU 速率。

练习模式必须失败。
解答模式必须通过。
Docker 构建在没有 Linux 守护进程时跳过，不把跳过当成静态校验失败。

工具课里的速率不要抄进断言。
断言锁的是状态码、分类和 Dockerfile 规则。
示例输出和测试不一致时，先重跑示例，再改课文。
不要为了保住旧句子去改已经测过的行为。
检查点的答案以测试和示例输出为准。
先跑示例，再对答案。
示例失败时，检查点先停住。

## 可运行的例子

```bash
dotnet run --project chapters/12-diagnostics-deploy/examples/DiagnosticsDemo -c Release
dotnet test --project chapters/12-diagnostics-deploy/tests/Ch12.Tests.csproj -c Release -p:CourseMode=Solution
```

示例的最后一行是 `DiagnosticsDemo: ok`。
不传 `CourseMode` 时测试引用练习。
