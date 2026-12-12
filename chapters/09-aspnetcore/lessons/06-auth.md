# 认证、授权和 404

认证回答「你是谁」。
授权回答「你能不能对这个条目做这件事」。
本章的认证是 JWT bearer，不是 cookie。
令牌由 `JournalTokens.Create` 用 HMAC-SHA256 签，发行者 `dotnet-mastery`，受众 `journal`，`sub` 是主体。
验证时 `MapInboundClaims` 设为 false，所以声明名保持 `sub`，不会被映射成另一套长 URI。
`ClockSkew` 是一分钟。
签名密钥就是选项里那把至少 32 字节的密钥。

没有令牌的 `POST /entries`：

```text
< 401 Unauthorized
< WWW-Authenticate: Bearer
< Content-Length: 0
```

坏的紧凑串、空的 Bearer，同样是 401。
回退策略要求已登录，所以忘了标匿名的路由不会默默公开。

## 资源授权

登录之后还要看这一个条目。
`EntryGate.Decide` 四档：

| 条件 | 决定 | HTTP |
| --- | --- | --- |
| 没有主体 | Anonymous | 401 |
| 有主体，没有条目 | Missing | 404 |
| 有主体，条目的主人不是他 | Hidden | 404 |
| 主人，序号相同 | Allowed | 200 |

`ada` 和 `Ada` 不是同一个人。
Hidden 和 Missing 都是 404，正文都是空的。
测试把陌生人改 `/entries/1`、改 `/entries/9`、以及对 `/entries/1` 提交空白标题，三次都是 404，而且前两次的正文相同。
空白标题如果先做验证，陌生人会拿到 400，和「没有这条」区分开。
那就是存在性泄露：攻击者知道 id 1 有一条别人的日志。
主人提交空白标题仍是 400 的问题文档，因为门已经让他过去了。
主人把标题改成 `shipped` 是 200，`id` 不变。

控制器 `GET /legacy/entries/{id}` 用同一个 `StatusCode`。
不要在控制器里返回 403、在 Minimal API 里返回 404。
两种表面必须同一套选择。
本章的选择是不泄露。
403 留给「这个人已经知道资源存在，只是角色不够」的管理接口。
日志条目的 id 是可以猜的递增数字，所以不能用 403。

## Cookie 和令牌

Cookie 由浏览器自动附上，CSRF 要另做。
适合同一站点的服务端渲染页面。
令牌放在 `Authorization` 头里，浏览器不会自动带到另一个源，CSRF 面小，但脚本能读到它，XSS 会把它偷走。
适合已经分离的前端、gRPC 和 SignalR 这种要自己带头的客户端。
本章没有发 cookie。
SignalR 用 `AccessTokenProvider` 把同一张 JWT 交出去。
没有令牌的 Hub 连接失败。
gRPC 的 `JournalBridge` 标了 `AllowAnonymous`。
这是故意留下的缺口：同一份存储，HTTP 要令牌，这条 RPC 只相信请求体里的 `owner`。
课文不把它说成已经授权。
补上的方式是服务端拦截器，而不是在请求体里再放一个可有可无的字段。

## 示例里的四次写入

`ApiDemo` 用 `ada` 和 `bea` 两张令牌，密钥相同，`sub` 不同：

```text
> POST /entries HTTP/1.1
< 401 Unauthorized
< WWW-Authenticate: Bearer

> POST /entries HTTP/1.1
> Authorization: Bearer <jwt>
< 201 Created
< Location: /entries/1
< {"id":"1","owner":"ada","day":"2026-12-05","title":"ship","tag":"work"}

> PUT /entries/1 HTTP/1.1
< 404 Not Found

> PUT /entries/1 HTTP/1.1
< 200 OK
< {"id":"1","owner":"ada","day":"2026-12-05","title":"shipped","tag":"work"}
```

第二次 `PUT` 的令牌是 `ada`。
第一次 `PUT` 的令牌是 `bea`，正文想把标题改成 `nope`。
404 的正文长度为 0。
200 的 `id` 仍是 1，标签仍是 `work`，变的只有标题。
令牌本身没有打印出来。示例只写 `Bearer <jwt>`，避免把签名密钥的材料留在课文的「成功输出」里。

## 验证参数

`AddJwtBearer` 里实际写下的是这些：

- `MapInboundClaims = false`。`sub` 保持 `sub`。默认映射会把它收成 `ClaimTypes.NameIdentifier` 那种长名字，`Subjects.Current` 就读不到。
- `ValidateIssuer`、`ValidIssuer = dotnet-mastery`。
- `ValidateAudience`、`ValidAudience = journal`。
- `ValidateLifetime = true`。
- `ValidateIssuerSigningKey = true`。密钥只在 UTF-8 长度至少 32 时放进 `IssuerSigningKey`。更短的配置到不了这里，启动已经被选项验证拒绝。
- `ClockSkew = 1 分钟`。`NameClaimType = sub`。

`JournalTokens.Create` 把 `nbf` 设成现在减去一分钟，`exp` 设成现在加一小时。
这样发出的令牌在本机立刻有效，不靠时钟偏移去补。
偏移的作用是：对方时钟快一点时，`nbf` 还在未来几秒的令牌仍然接受；刚过期不到偏移量的令牌也仍然接受。
设成 `TimeSpan.Zero` 之后，两台机器差两秒就可能把一张刚签的令牌判成还没生效。
本章留了一分钟，测试不把「差一秒就 401」当成合同。

回退策略 `RequireAuthenticatedUser` 是「有没有登录」，不是「能不能改这一条」。
框架里的资源授权是 `IAuthorizationHandler<TRequirement, TResource>`，由 `AuthorizeAsync(user, resource, policy)` 调用，失败通常写成 403。
本章没有登记那种处理器。
端点在回退策略已经放出 `ClaimsPrincipal` 之后调用 `EntryGate`。
403 如果从授权中间件写出来，陌生人就能把 403 和 404 分开。
把决定留在端点里，状态码才由 `EntryGate.StatusCode` 统一成 404。

## 常见错误

- Hidden 返回 403。递增 id 会让陌生人扫出哪些号有条目。
- 先验证标题再做门。非法标题的 400 同样泄露存在性。
- `MapInboundClaims` 保持默认，测试去找 `sub`，运行时声明名已经变了。
- 用 culture 比较主人。`Ada` 不应通过 `ada` 的条目。
- 把 gRPC 的匿名说成和 HTTP 一样安全。代码上 `AllowAnonymous` 就是缺口。

## 可运行的例子

`ApiDemo` 先打无令牌的 401，再打 `ada` 的 201，再用 `bea` 的令牌 `PUT` 得到 404，最后 `ada` 改成 `shipped` 得到 200。

## 检查点

1. 401 的响应头里有什么？
2. 为什么 Hidden 和 Missing 状态码相同？
3. 主人的坏标题为什么仍然是 400？
4. Cookie 和 bearer 令牌各把秘密放在哪？
5. gRPC 的 `AllowAnonymous` 意味着什么？

<details>
<summary>答案</summary>

1. `WWW-Authenticate: Bearer`。正文是空的。
2. 否则 403 和 404 的差别告诉陌生人这个 id 有条目。
3. 门已经确认他是主人。标题规则这时才该说话。
4. Cookie 在浏览器的 cookie 罐里，会自动附上。令牌在 `Authorization` 头里，由客户端自己带。
5. 这条 RPC 不检查 JWT，`owner` 来自请求体。HTTP 那一侧才做了认证。

</details>
