# 限流、缓存和 CORS

三条都是横切能力，都容易配成「看起来开了，其实没有边界」。

## 限流

`GET /events` 挂着策略 `events`。
拒绝状态码设成 429。
这个 SDK 的 `FixedWindowRateLimiterOptions` 没有 `TimeProvider` 属性。
如果用内置的固定窗口，测试只能睡觉等窗口过去。
`ClockWindowLimiter` 自己读应用里的 `TimeProvider`：一分钟最多 2 次。
窗口用 `GetUtcNow()` 的差，不用 `DateTime.Now`。

两次 `GET /events` 是 200。
第三次是 429。
把假时钟拨 59 秒，仍然 429。
再拨 1 秒，窗口重新打开，又是 200。
拨满一分钟之后的下两个请求成功，第五个再次 429。
`AcquireAsync` 和 `AttemptAcquire` 走同一扇窗口。
租约失败时 `IsAcquired` 为 false，没有 `Retry-After` 元数据。
`IdleDuration` 和统计是空的，本章没有用它们做判断。

SSE 的间隔也来自 `TimeProvider` 的 `Task.Delay`。
限流看的是请求次数，不是连接还开着没有。
间隔为 0 时三次帧一次写完，仍然只占一个许可。

## 两种缓存

`GET /catalog` 标了 `CacheOutput`。
处理器每调用一次，`CatalogCounter` 加一，正文是 `catalog N`。
连续两次 GET，正文都是 `catalog 1`，计数停在 1。
第二次没有进处理器。
这条路由匿名。
带令牌的列表没有这个特性。

`GET /stats` 用 `HybridCache.GetOrCreateAsync`。
工厂把 `StatsCounter` 加一。
两次 GET 正文都是 `1`，计数是 1。
混合缓存先看进程内，再可以看分布式后端。
本章没有配第二级，工厂只跑一次已经说明「同一把键不会每次都算」。
键是固定的 `stats`，不是用户 id。
和输出缓存一样，不要把某人的条目列表放进一把全局键。

输出缓存看的是 HTTP 响应。
混合缓存看的是你交给它的工厂返回值。
前者省的是整段序列化，后者省的是一次计算。
两个计数器分开，就是为了不把这两种「只跑了一次」混成一句。

## CORS 要写明来源

策略 `journal` 只允许 `https://journal.example`。
方法是 GET、POST、PUT、OPTIONS。
头是 `Authorization`、`Content-Type`、`Idempotency-Key`。
`AllowCredentials` 开着，所以不能把来源写成星号。
允许的来源得到 204 和上面这些 `Access-Control-Allow-*` 头。
`https://evil.example` 没有 `Access-Control-Allow-Origin`。
中间件顺序那一节已经说过预检为什么在认证之前。
这里的合同是来源列表和方法列表，不是顺序。

## 窗口的边界

许可是 2，窗口是一分钟，起点是假时钟的 `2026-12-05T08:00:00Z`。
第 1、2 次 `AttemptAcquire` 成功，第 3 次失败。
`Advance(59 秒)` 仍然失败。
再 `Advance(1 秒)` 成功。
HTTP 上同一套数字：两次 `GET /events` 为 200，第三次 429，拨满一分钟后再 200。
拨满之后的第 3 次又是 429，说明新窗口也是两个许可，不是「过期一次就永久打开」。
`/catalog` 的正文是 `catalog 1`，第二次相同，`CatalogCounter.Read()` 为 1。
`/stats` 的正文是 `1`，`StatsCounter.Read()` 为 1。
两个 1 来自不同的计数器。
把它们加在一起会把输出缓存和混合缓存说成同一层。
拒绝码是 `Status429TooManyRequests`，不是限流中间件不配置时可能留下的另一档。
租约对象在失败时 `MetadataNames` 为空，`TryGetMetadata("Retry-After")` 为 false。
本章没有把「还要等多少秒」写进响应。
客户端只看 429。
窗口是否打开，由测试拨动 `FakeTimeProvider` 来证明，而不是解析一个头。
CORS 成功时还有 `Access-Control-Allow-Credentials: true`，以及方法列表里的 `PUT`。
`Idempotency-Key` 在允许的请求头里，否则浏览器的预检会把它拿掉，幂等中间件永远看不到这把头。

## 常见错误

- 用内置固定窗口却在测试里 `Thread.Sleep` 一分钟。这个类型上没有时钟缝，所以本章换了读 `TimeProvider` 的窗口。
- 把 429 留成默认的拒绝码。调用方会把它当成网关故障。本章写成 `Status429TooManyRequests`。
- 输出缓存一个返回用户列表的 GET。第二个人拿到第一个人的正文。
- `HybridCache` 的键不含租户，工厂里却读了当前用户。
- `AllowAnyOrigin` 再加 `AllowCredentials`。浏览器会拒绝，策略本身也不该这样写。

## 练习

`ClockWindowLimiter` 在练习里构造函数和 `AttemptAcquireCore` 都抛出。
解答用锁更新窗口起点和已用次数。
`CatalogCounter.Next` 和 `StatsCounter.Next` 是两个独立的递增。
CORS 策略写在 `JournalApplication.Build` 里，名字是 `journal`。
练习的 `Build` 整段抛出，所以 CORS 测试在练习模式下不会走到 204，而是 `NotImplementedException`。
假时钟的起点在限流测试里是 `2026-12-05T08:00:00Z` 或 `09:00:00Z`。
具体是哪一个整点不重要，重要的是 `Advance` 的 59 秒和随后的 1 秒。

## 可运行的例子

`ApiDemo` 的 `OPTIONS` 段是允许的来源。
429 和缓存计数在 `EdgeTests`、`LimiterTests` 和 `DrillTests`，不在示例里睡等待。

## 检查点

1. 为什么不直接用 `FixedWindowRateLimiterOptions` 的时钟？
2. 拨 59 秒之后第三次请求是什么状态？
3. `/catalog` 调用两次，计数器是多少？
4. 输出缓存和混合缓存各缓存什么？
5. 凭据和任意来源为什么不能一起开？

<details>
<summary>答案</summary>

1. 这个 SDK 的该选项类型没有 `TimeProvider`。测试要拨动的是我们自己的窗口。
2. 429。窗口还没满一分钟。
3. 1。第二次是缓存的 `catalog 1`。
4. 输出缓存缓存 HTTP 响应。混合缓存缓存工厂算出来的值。
5. 带凭据的响应必须写明一个具体来源，不能是星号。

</details>
