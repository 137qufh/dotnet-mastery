# 内置的 OpenAPI

文档应该从路由生成，而不是另维护一份会过期的 YAML。
`AddOpenApi` 和 `MapOpenApi` 是模板里的内置生成器，不是 Swashbuckle。
映射本身 `AllowAnonymous`，否则回退授权会把文档挡成 401，生成文档的人还要先拿一张令牌。

`ApiDemo` 在同一进程里请求：

```text
> GET /openapi/v1.json HTTP/1.1
< 200 bytes=3561
```

字节数会随路由增减变化，测试不锁 3561。
锁的是文档里出现 `/entries`、`/health`、`/events`，以及控制器的 `/legacy/entries/{id}`。
没有令牌也能取到这份 JSON。
这说明匿名例外写在映射上，不是写在「开发环境才启用」的习惯里。
生产要不要暴露文档是部署的决定。
本章的合同是：一旦映射了，未登录的 GET 得到 200，并且路径来自真正注册的端点。

## 文档里有什么

Minimal API 的组 `/entries` 和控制器的绝对路径进的是同一份文档。
漏掉 `MapControllers` 时，传统路径不会出现。
漏掉 `JournalRoutes.Map` 时，`/entries` 不会出现。
测试因此同时找这两段字符串。
找到只说明路径被发现了，不说明授权、问题文档的架构或幂等头已经被写进操作对象。
那些要另看操作上的元数据。
本章没有把 `Idempotency-Key` 加成 OpenAPI 参数。
客户端如果只读文档，不会知道这把头。
这是文档和中间件之间的缝，课文把它说出来，而不是假装生成器看见了每一个头。

SSE 的路径在文档里。
生成器不会把 `text/event-stream` 的三帧样本写进例子。
流的形状以 `EdgeTests` 读到的正文为准。

## 和 Swagger UI

内置生成器负责 JSON。
本章没有再加一个 UI 包。
浏览器里点「Try it out」不是合同。
合同是 `GET /openapi/v1.json` 的状态码和路径列表。
UI 会过期，路由上的 `MapGet` 不会单独再写一份说明。

AOT 和裁剪会要求 JSON 的类型在编译期可见。
第 7 章已经量过裁剪。
这里的文档生成同样依赖那些在路由委托里出现的 `CreateBody`、`RetitleBody` 和 `StoredEntry`。
把它们改成 `object` 再在运行时分支，文档里的架构会空。

## 文档里能对上的路径

一次成功的 `GET /openapi/v1.json` 是 200，不带 `Authorization`。
断言里同时出现的字符串是：

- `/entries`
- `/health`
- `/events`
- `/legacy/entries/{id}`

前三个来自 `JournalRoutes.Map` 和单独的 `MapGet`。
最后一条来自控制器的 `[HttpGet]` 模板，并且只有 `MapControllers` 执行了才会出现。
示例只打印状态码和字节数。
字节数在加上路由之后会变，所以示例用它给人看规模，测试不去等于 3561。
`Idempotency-Key`、`X-Journal-Filter` 和 `Idempotency-Replayed` 都不在这份检查里。
它们是中间件和过滤器的头。
生成器没有被要求描述它们。
若要让客户端从文档里发现幂等键，要把头登记成操作参数，而不是指望 `UseMiddleware` 被扫进去。
健康检查和事件流也在文档里，而且它们是匿名的。
如果有人把回退策略理解成「文档可以匿名，健康检查必须带令牌」，`/health` 的 200 会直接反驳。
匿名是每条映射自己标的，不是生成器的副作用。
控制器模板里的 `{id}` 要原样出现。
写成 `/legacy/entries/1` 会把具体一次调用和路由模板混在一起。

## 常见错误

- 文档路由忘了 `AllowAnonymous`，回退策略把它变成 401。
- 用字节数当断言。加一条路由，3561 就变了。
- 手写第二份 YAML，和 `MapGroup` 各改各的。
- 以为中间件读的头会自动出现在文档里。`Idempotency-Key` 现在就不会。
- 只在 Development 生成，却在生产的检查清单里写「文档已验证」。环境一换，路由就不在了。

## 练习

文档没有单独的类型。
它取决于 `JournalApplication.Build` 是否调用 `AddOpenApi` 和 `MapOpenApi`。
练习的 `Build` 抛出之后，`GET /openapi/v1.json` 不会发生。
解答里这条映射是 `AllowAnonymous`。
路径字符串来自 `JournalRoutes.Map` 和 `LegacyEntryController` 上的模板。
改路由而不改测试里的 `Contains`，文档测试会先红，这是故意的。
示例打印 `bytes=3561` 只说明这一次生成的文档有这么多字节。
下次加字段，这个数会变，人可以看，断言不可以靠它。
文档的媒体类型由生成器决定，测试只看状态码和路径，不比较 `Content-Type` 的参数顺序。

## 可运行的例子

```bash
dotnet run --project chapters/09-aspnetcore/examples/ApiDemo -c Release
```

输出里有 `GET /openapi/v1.json` 的 200。
路径断言在 `EdgeTests.OpenApi_lists_the_entry_routes_without_a_token` 和 `DrillTests.OpenApi_lists_the_legacy_controller`。

## 检查点

1. 本章用的是哪一个生成器入口？
2. 为什么文档路由要匿名？
3. 测试锁文档的什么，不锁什么？
4. `Idempotency-Key` 为什么不会出现在这份 JSON 里？
5. 控制器路径要怎样才会进文档？

<details>
<summary>答案</summary>

1. `AddOpenApi` 和 `MapOpenApi`，文档在 `/openapi/v1.json`。
2. 回退策略要求登录。文档映射不匿名的话，GET 是 401。
3. 锁 200 和若干路径字符串。不锁字节数，也不锁 `traceId` 那种会变的字段。
4. 它是中间件读的头，没有登记成端点参数。
5. `MapControllers` 要执行，动作上的路由模板才会被发现。

</details>
