# Microsoft.Testing.Platform 和 VSTest

`dotnet test` 现在有两套宿主。
这门课的测试项目设置 `UseMicrosoftTestingPlatformRunner`，走 Microsoft.Testing.Platform（MTP）。
`global.json` 里 `"test": { "runner": "Microsoft.Testing.Platform" }` 把仓库的默认也定在这一边。
VSTest 是旧的 `dotnet test` 协议，很多工具还假设它在。

## 两份真实输出

本章测试在 MTP 下的结尾是：

```text
Running tests from .../DotNetMastery.Chapter08.Tests.dll (net11.0|x64)
skipped ... Alpine_echoes_when_docker_is_available
Test run summary: Passed!
  total: 179
  failed: 0
  succeeded: 178
  skipped: 1
```

`total` 把跳过算进去。
`succeeded` 不含跳过。
Docker 不在时，容器测试记为 skipped，退出码仍是 0。

同一套 SDK 上，一个只引用 xUnit 2 和 `Microsoft.NET.Test.Sdk` 17.14.1、并且不打开 MTP 的小项目，输出是另一句话：

```text
Passed!  - Failed:     0, Passed:    20, Skipped:     0, Total:    20, Duration: 58 ms - GradeTests.dll (net11.0)
```

这是 VSTest 适配器的总结。
字段名字和 MTP 不同。
脚本如果用正则去抓 `Passed!`，在本章的项目上会落空。

SDK 11 对「还想用 VSTest 目标、但项目已经带上 Microsoft.Testing.Platform」会直接失败：

```text
Testing with VSTest target is no longer supported by Microsoft.Testing.Platform on .NET 10 SDK and later.
```

所以不能在同一个项目里既打开 MTP，又指望 `vstest.console` 去跑它。

## 工具站在哪一边

覆盖率这次用的是 MTP 的参数，包是 `Microsoft.Testing.Extensions.CodeCoverage` 18.12.0：

```bash
dotnet test --project chapters/08-testing/tests/Ch08.Tests.csproj -c Release -p:CourseMode=Solution \
  --coverage --coverage-output-format cobertura --coverage-output /tmp/ch08.cobertura.xml
```

它写出一份 cobertura 文件。
Stryker.NET 5.2.0 仍通过 VSTest 发现测试。
对着本章这个 MTP 项目，它报找不到 testhost，或者发现 0 个测试。
把 `Grade` 和对应测试放到仓库外面、用 xUnit 2 的 VSTest 项目，Stryker 才能真正跑突变。
那次测量在 [突变](09-mutation.md)。
不是 MTP 算错了，是两边的发现协议还没有接上。

`dotnet test --solution` 会构建解决方案里的每个项目。
Web 宿主如果放进 `examples/`，自检会对它 `dotnet run`，而 `app.Run()` 不返回。
宿主因此放在 `chapters/08-testing/host`，由测试项目引用，不作为示例启动。

## 分析器跟着包一起升

Verify.XunitV3 33.9.0 要求 `xunit.v3.extensibility.core` 4.0.4。
中央包把 `xunit.v3.mtp-v2` 从 4.0.3 升到 4.0.4，否则还原报 NU1608。
4.0.3 依赖 `xunit.analyzers` 2.3.0。
4.0.4 依赖 2.4.0。

2.4.0 把 xUnit1051 报成错误：接受 `CancellationToken` 的调用要传入 `TestContext.Current.CancellationToken`。
本章的 `GetStringAsync`、`StartAsync` 和 `ExecAsync` 传的就是它。
漏传，构建会红。
第 5 到第 7 章有意传入自己的标记。
它们的 `.editorconfig` 把 xUnit1051 设为 `none`，第 5 章同时关掉 CA2012，第 6、7 章关掉 CA1305、CA1822、CA1859。
升到 4.0.4 之后，这些章节的测试项目仍然能编过，规则留在本章的新测试上。

## 常见错误

- 用 VSTest 的 `Passed!` 文本判断本章 CI。MTP 的总结是 `Test run summary`。
- 在 MTP 项目上再加 `Microsoft.NET.Test.Sdk`，希望 Stryker 和 `dotnet test` 同时高兴。SDK 11 拒绝这种 VSTest 目标。
- 把会阻塞的 Web 项目放进 `examples/`。自检要每个示例退出码 0。
- 把 skipped 当成失败。Docker 不在时容器测试跳过，套件仍然通过。
- 用一个项目的过滤语法套到另一个宿主上。MTP 的 `--filter FullyQualifiedName~Name` 在这次运行里有效。

## 可运行的例子

```bash
dotnet test --project chapters/08-testing/tests/Ch08.Tests.csproj -c Release -p:CourseMode=Solution --nologo
```

看总结里的 `total`、`succeeded` 和 `skipped`。
容器那一行在没有 Docker 的机器上是 skip，不是 fail。

## 检查点

1. 本章默认的测试宿主是哪一个？
2. MTP 总结里的 `total` 包不包括 skipped？
3. 为什么 Stryker 5.2 不能直接跑本章的测试项目？
4. SDK 11 对 MTP 项目上的 VSTest 目标说了什么？
5. Web 宿主为什么不放在 `examples/`？

<details>
<summary>答案</summary>

1. Microsoft.Testing.Platform。项目设置了 `UseMicrosoftTestingPlatformRunner`。
2. 包括。`succeeded` 才是通过的条数，skipped 另计。
3. 它用 VSTest 发现测试。这个项目没有那套 testhost。
4. .NET 10 SDK 起不再支持。要走新的 `dotnet test`。
5. 自检会 `dotnet run` 每个示例。`app.Run()` 不退出。

</details>
