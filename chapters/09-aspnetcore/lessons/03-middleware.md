# 中间件的顺序和幂等键

中间件是一条链。
每个组件决定调用 `next`，或者自己写完响应。
顺序错了，后面的组件看不到用户，或者把不该缓存的响应存下来。
`JournalApplication` 里的顺序是：

1. `UseExceptionHandler`
2. `UseCors`
3. `UseRateLimiter`
4. `UseAuthentication`
5. `UseAuthorization`
6. `UseOutputCache`
7. `IdempotencyMiddleware`
8. 端点、控制器、gRPC、SignalR

CORS 在认证之前。
浏览器的预检 `OPTIONS` 不带 `Authorization`。
如果认证先跑，预检会被当成未登录的请求。
实测允许的来源是：

```text
> OPTIONS /entries HTTP/1.1
> Origin: https://journal.example
< 204
< Access-Control-Allow-Credentials: true
< Access-Control-Allow-Headers: Authorization,Content-Type,Idempotency-Key
< Access-Control-Allow-Methods: GET,POST,PUT,OPTIONS
< Access-Control-Allow-Origin: https://journal.example
```

没有 `WWW-Authenticate`。
`https://evil.example` 的预检不会回 `Access-Control-Allow-Origin`。
来源是白名单，并且 `AllowCredentials` 不能和 `AllowAnyOrigin` 一起用。

授权在幂等中间件之前。
未登录的 `POST /entries` 在授权层就结束了，状态 401，`WWW-Authenticate: Bearer`，正文空。
这张 401 不会进幂等存储。
同一把 `Idempotency-Key` 稍后再带令牌，得到的是 `201`，响应头里没有 `Idempotency-Replayed`。
如果顺序反了，第二次会把第一次的 401 重放给已经登录的人。

输出缓存只标在匿名的 `GET /catalog` 上。
不要把带 `Authorization` 的 `GET /entries` 放进输出缓存，否则一个人的列表会发给下一个人。

## 幂等键

`POST` 带 `Idempotency-Key` 时，`IdempotencyMiddleware` 按「主体 + 换行 + 键」存储第一次的状态码、`Content-Type`、正文和 `Location`。
第一次响应没有 `Idempotency-Replayed`。
第二次原样写回，并加上这个头，`Location` 仍是 `/entries/1`。
列表里只有一条。
换一把键会得到 `/entries/2`。
两个主体用同一把键，各得各的条目，因为槽位里有主体。

键去掉两端空白后为空，就当没有这把键，两次 `POST` 是两次创建。
长于 128 的键直接 `400`，正文是 `Idempotency-Key must be 1..128 characters.`，存储里没有条目。
128 整可以创建。

并发的两张相同的键不能各跑一遍处理器。
`IdempotencyStore` 用一把锁让第一个调用者启动工厂，后来的人等待同一件 `Task`。
测试用 `HoldGate` 把第一个请求停在端点里，等到 `WaitForJoiner` 之后再 `Release`。
两条响应都是 `201`，第二条带 `Idempotency-Replayed: true`，`Location` 都是 `/entries/1`。
工厂抛异常时槽位会清掉，下一次可以再试，不会把失败的任务永远留在字典里。

这是中间件，不是端点过滤器。
它要包住 `next`，把响应正文先写进 `MemoryStream`，再抄回原来的流，这样才存得下来。
过滤器看得到参数，看不到已经写完的字节。

## 重放时多出来的头

第一次 `POST` 的 `Location` 是 `/entries/1`，没有 `Idempotency-Replayed`。
第二次同一主体、同一把键：

```text
Idempotency-Replayed: true
Location: /entries/1
```

状态码仍是 201，正文的 `id` 仍是 `"1"`。
中间件把第一次的状态、媒体类型、正文和 `Location` 存进 `IdempotentResponse`，第二次写回去。
`X-Journal-Filter` 是端点过滤器在第一次调用 `next` 时加上的，重放路径不再调用 `next`，所以不要假设第二次还有这个过滤器头。
测试锁的是重放头、`Location` 和正文，不是过滤器。

`HoldGate.Arrived` 在第一个请求进入端点时完成。
`IdempotencyStore.WaitForJoiner` 在第二个请求挂上同一件任务时完成。
然后 `Release`。
没有这两道信号，测试就只能猜第一个是不是已经停在处理器里。
键长 128 仍是 201。
129 是 400，列表里不会多出条目。
只含空白的键当成没有键，第二次 `Location` 是 `/entries/2`。
不同主体共用字符串 `same` 时，第二个人得到 `/entries/2`，而且没有重放头。
槽位是 `subject + "\n" + key`，不是键本身。

## 一次 POST 经过哪些层

带令牌、带 `Idempotency-Key: ship-1`、正文是合法标题的 `POST /entries`，按上面的顺序：

异常处理调用 `next`。
CORS 看到的不是预检，调用 `next`。
限流策略只挂在 `/events` 上，这次请求不计数。
认证读 `Authorization`，把 `sub` 放进 `HttpContext.User`。
授权的回退策略看到已登录的用户，调用 `next`。
输出缓存没有标在这条路由上，调用 `next`。
幂等中间件发现是 `POST` 且键非空，用主体和键占用槽位，再调用 `next`。
端点过滤器写下 `X-Journal-Filter`，然后创建条目，`TypedResults.Created` 写出 201 和 `Location`。
中间件把这段状态和正文存下来，抄回原来的响应流。

同一把键的第二次请求在幂等层就写回存储的 201，不再进入端点。
所以第二次没有过滤器头。
未登录的同路径请求在授权层就结束，幂等层看不到它。
`OPTIONS` 在 CORS 层结束，认证层看不到它。
三条请求分别停在授权、CORS 和幂等，不是都走到端点再返回不同的状态码。

## 常见错误

- 把认证放在 CORS 前面。预检没有令牌，浏览器看到的是 401，不是允许的来源。
- 把幂等中间件放在授权前面，把 401 重放给后来的合法用户。
- 只用键、不把主体算进槽位。用户 A 的重放会变成用户 B 的响应。
- 缓存带凭证的 GET。输出缓存默认不按用户分开。
- 幂等键用 `Thread.Sleep` 去「等第一个写完」。测试用 `HoldGate` 和 `WaitForJoiner`，没有睡眠。

## 可运行的例子

`ApiDemo` 的 `OPTIONS` 段就是上面的 204。
幂等重放在 `IdempotencyTests`，不在示例进程里。示例的 `POST` 没有这把键，所以每次都是新的创建。

## 检查点

1. 预检为什么必须在认证之前？
2. 401 为什么不能进幂等存储？
3. 槽位的键除了 `Idempotency-Key` 还有什么？
4. 并发的第二次请求为什么不会再执行 `Add`？
5. 输出缓存为什么只放在 `/catalog`？

<details>
<summary>答案</summary>

1. 预检不带 `Authorization`。先认证会把它挡成 401。
2. 后来带令牌的同一把键会重放那次拒绝。
3. 当前主体。两个用户不共享一把键。
4. 它等待第一个调用者已经启动的那件任务，工厂只跑一次。
5. 那条路由匿名，正文不随用户变。带凭证的列表不能这样缓存。

</details>
