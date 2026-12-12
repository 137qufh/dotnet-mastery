# Minimal API 和控制器

两条路由都可以到同一份 `JournalStore`。
本章用 Minimal API 写创建、列表、读取和改标题，用一个控制器写 `GET /legacy/entries/{id}`。
选择不是口味。
Minimal API 适合一小段就说完的路由：参数、结果、没有一层基类。
控制器适合已经有筛选器、约定和 `IActionResult` 的那一片，或者你要把一组动作放在一个类里给别人继承。
两边都调用 `EntryGate` 和 `TitleRules`。
传统路径不是另一套权限。

## 路由组、过滤器和 TypedResults

```csharp
RouteGroupBuilder entries = app.MapGroup("/entries")
    .RequireAuthorization()
    .AddEndpointFilter(...)
```

组上的授权和过滤器对组里每条路由生效，不用在四个方法上各写一遍。
过滤器在调用 `next` 之前写下 `X-Journal-Filter: on`。
创建成功和读取成功的响应里都有这个头。
它不检查标题。
标题规则在 `TitleRules`，过滤器和端点不要各写一遍。

创建用 `TypedResults.Created`。
实测：

```text
> POST /entries HTTP/1.1
> Authorization: Bearer <jwt>
> {"day":"2026-12-05","title":"ship","tag":"work"}
< 201 Created
< Location: /entries/1
< X-Journal-Filter: on
< Content-Type: application/json; charset=utf-8
< {"id":"1","owner":"ada","day":"2026-12-05","title":"ship","tag":"work"}
```

`Location` 是类型化的结果自己加的。
`id` 来自 `IdSource`，从 1 递增，测试不依赖随机 `Guid`。
正文里的 `owner` 是令牌的 `sub`，不是 JSON 里的字段。
请求体 `CreateBody` 只有 `day`、`title`、`tag`。
客户端写不进主人。

绑定是 JSON 到 `CreateBody`，查询字符串 `tag` 到 `List` 的参数。
`GET /entries?tag=work` 只留下标签正好是 `work` 的条目，`Work` 不算，比较是序号的。
空标签参数返回全部，并按 `id` 排序。

`PUT /entries/1` 先做门，再检查标题。
主人把标题改成 `shipped` 得到 200，`id` 仍是 1。
先检查标题会让陌生人用一份坏正文换到 400，从而知道这个 id 至少走进了验证。
先做门，陌生人始终是 404。这一条在授权那一节展开。

## 控制器什么时候还值得

`LegacyEntryController` 上有 `[Authorize]` 和 `[HttpGet("/legacy/entries/{id}")]`。
它读同一个存储，走 `EntryGate.StatusCode`。
主人得到 200，陌生人 404，没有令牌是 401。
OpenAPI 文档里有 `/legacy/entries/{id}`，说明控制器和 Minimal API 进的是同一份文档，不是两套宿主。

如果动作只是上面这种一行委托，再包一个控制器类没有增加信息。
如果一组动作要共享筛选器类、模型绑定约定，或者已经有控制器测试基类，控制器更合适。
本章两种都留着，是为了让这条界线有代码可指，不是为了把每个动词写两遍。

回退授权策略要求已登录。
`/health`、`/catalog`、`/stats`、`/events` 和 OpenAPI 显式 `AllowAnonymous`。
新路由如果忘了这两种之一，默认是要令牌的。
这比默认匿名、再指望每条路由记得 `RequireAuthorization` 更不容易漏。

## 上限就在这次绑定里

默认 80 时，80 个 `a` 是 201，81 个是 400，detail 含 `1..80`。
工厂把 `MaxTitleLength` 设成 4 时，`ship` 成功，`ships` 失败。
设成 200 时，200 个字符成功。
端点没有把 80 写死。
它读的是监视器的当前值，再交给 `TitleRules.Check`。
`GET /entries/1` 在创建之后返回同一份 JSON，并且带 `X-Journal-Filter: on`。
列表 `GET /entries?tag=work` 留下 `ship`，不留下标签为 `home` 的 `rest`。
`GET /legacy/entries/1` 对主人是 200，对 `bea` 是 404，对匿名是 401。
三条一起出现，才说明控制器没有另写一套门。
JSON 字段是 camelCase：`id`、`owner`、`day`、`title`、`tag`。
日期写成 `2026-12-05`，不是文化相关的短日期。
`IdSource` 在每个宿主里从 `"1"` 数起。
两个 `JournalStore` 各有自己的 `IdSource` 时，都会从 1 开始，测试因此不会把 id 当成进程全局。
改标题不改 id、主人、日期和标签。
`TryRetitle` 对未知 id 返回 false，存储测试直接看这个布尔值，HTTP 再把它变成 404。

## 常见错误

- 在 JSON 里接受 `owner`，再和令牌对一下「如果有的话」。没有令牌时请求体就成了身份。
- 过滤器和端点各写一套标题规则，改一处忘另一处。
- 用 `Results.Ok` 创建资源，客户端没有 `Location`。`TypedResults.Created` 把地址放进响应头。
- 查询标签用 culture 比较。`Work` 和 `work` 在序号比较下不是同一个标签。
- 默认匿名。漏写 `RequireAuthorization` 的新路由会公开数据。

## 练习

`exercises/ch09/JournalRoutes.cs` 的 `Map` 目前只抛 `NotImplementedException`。
解答把 `/health`、`/catalog`、`/stats`、`/events` 和 `/entries` 组注册进去。
`CreateBody` 和 `RetitleBody` 是自动属性，练习和解答一样，没有逻辑。
`LegacyEntryController.Get` 在练习里抛出，解答里走 `EntryGate`。
测试在 `CourseMode=Solution` 下调用这些类型。
练习模式一进 `Map` 或 `Get` 就失败，这是预期的。

## 可运行的例子

`ApiDemo` 打印上面的 `201`。
控制器和 `tag` 查询在 `HttpTests` 和 `DrillTests`。

## 检查点

1. 组上的 `RequireAuthorization` 覆盖哪些路由？
2. `X-Journal-Filter` 证明了什么，又没有证明什么？
3. `owner` 从哪来？
4. 为什么改标题要先做门？
5. 什么情况下控制器仍然合适？

<details>
<summary>答案</summary>

1. `/entries` 组里的 POST、GET、GET `{id}`、PUT `{id}`。
2. 过滤器跑过了。标题是否合法是 `TitleRules` 的事。
3. JWT 的 `sub`。请求体没有这个字段。
4. 否则陌生人可以用一份非法标题换到 400，和「不存在」区分开。
5. 一组动作要共享筛选器类或已有的控制器约定时。一小段委托用 Minimal API。

</details>
