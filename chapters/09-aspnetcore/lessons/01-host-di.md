# 宿主和依赖注入的生命周期

一个 ASP.NET Core 进程先是一个通用宿主，然后才是 HTTP。
`WebApplication.CreateBuilder` 把配置、日志和 DI 容器放在一起。
`Build` 得到的是还没监听端口的应用。
`StartAsync` 才开始接请求，`StopAsync` 把还在跑的请求停下来。
示例 `ApiDemo` 用的就是这个顺序：建起来，打几条 HTTP，再停，进程退出码 0。

## 三种生命周期

容器里的服务有三种活法。

- Transient：每次解析都是新对象。
- Scoped：一个请求（一个 scope）里是同一个对象，下一个请求换一个。
- Singleton：整个进程一个。

`RequestClock` 注册成 scoped。
同一个 scope 里解析两次，`Id` 相同。
两个 scope 的 `Id` 不同。
`DrillTests` 锁的是前一半，`ScopeTests.Without_validation_the_singleton_keeps_the_root_clock` 锁的是后一半。

## 被单例抓住的 scoped

`CaptiveSingleton` 的构造函数要一个 `RequestClock`。
它自己注册成 singleton。
单例只构造一次，于是它把当时那个 clock 留在字段里。
以后每个请求的 clock 都是新的，单例看不到。

不打开检查时，这能跑。
从根提供者解析出的单例，和后来 `CreateScope` 里的 `RequestClock`，`Id` 不相等。
单例两次解析是同一个对象。
这就是 captive dependency：编译通过，请求之间的状态串了。

打开 `ValidateScopes` 之后，解析这个单例会抛：

```text
System.InvalidOperationException
Cannot consume scoped service 'DotNetMastery.Chapter09.RequestClock' from singleton 'DotNetMastery.Chapter09.CaptiveSingleton'.
```

异常文本里同时有被消费的 scoped 类型和抓住它的 singleton 类型。
`ScopeCheck.Build(true)` 用 `ServiceProviderOptions.ValidateScopes`。
抛出发生在 `GetRequiredService<CaptiveSingleton>()`，不是在 `Build` 那一行。
容器先建好，第一次把这条非法的边走通时才拒绝。

开发环境的宿主默认会做类似的检查。
生产环境为了少一次遍历，往往关掉。
关掉不等于这条边变合法。
本章的测试把两种情况都跑了：开着必须抛这句，关着必须看到根上的 clock 和 scope 里的 clock 不是同一个。

## 宿主怎么用这些注册

`JournalApplication.Build` 把 `JournalStore`、`IdempotencyStore`、计数器和 `TimeProvider` 注册成 singleton。
它们没有请求级的可变身份。
`JournalLimits` 不注册成一个实例，而是 `AddOptions<JournalLimits>().Bind(...).ValidateOnStart()`，再加 `LimitValidation`。
选项的当前值在每次使用时读，不在单例构造时抄一份下来。
那是下一节的事，这里只定一条：会随请求变的东西不要进 singleton 的字段。

Kestrel 在示例里听 `127.0.0.1` 的端口 0。
`StartAsync` 之后从 `IServerAddressesFeature` 取出真正的地址。
测试不走这个套接字。
`WebApplicationFactory<Program>` 把服务器换成 TestServer，同一套 `Build` 里的管道仍然执行。

## 示例里的第一条响应

`ApiDemo` 启动之后的第一段是：

```text
> GET /health HTTP/1.1
< 200 OK
< Server: Kestrel
< Content-Type: text/plain; charset=utf-8
< ok
```

`Server: Kestrel` 说明这次走的是套接字，不是 TestServer。
地址来自端口 0，所以课文里没有 `localhost:5000`。
健康检查不解析 `CaptiveSingleton`，因此它不会把上面的 `InvalidOperationException` 打出来。
那句异常只在 `ScopeCheck.Build(true)` 的测试里出现。
示例要证明的是宿主能起来、能回答、能停下。
生命周期的两种开关是测试的事，避免演示进程为了抛异常再单独建一个容器。

`RequestClock` 的 `Id` 在字段初始化时用 `Guid.NewGuid()`。
这是身份，不是断言里要写死的值。
测试只比较相等或不相等。
把某一个 Guid 抄进课文，下一次运行就会对不上。

## 常见错误

- 把 `DbContext` 或任何 scoped 服务注入 singleton，再靠「生产环境没开 ValidateScopes」当没事。
- 只在 `Build` 时断言没有抛。检查发生在第一次解析。
- 在 singleton 里自己 `new` 一个本该按请求创建的对象，再以为容器会替你换。容器只在解析它自己的图时检查。
- 把 `StartAsync` 写成 `Run`，示例进程不退出。自检要求 `dotnet run` 的退出码是 0。
- 用 `Guid` 当请求 id 却把它缓存在 singleton 里。本章的 `RequestClock` 就是这个错误的最小形状。

## 可运行的例子

```bash
dotnet run --project chapters/09-aspnetcore/examples/ApiDemo -c Release
```

进程会打印 `GET /health` 的 `200` 和正文 `ok`，最后一行是 `ApiDemo: ok`。
captive 那句异常不在示例里，它在 `ScopeTests`。

## 检查点

1. `ValidateScopes` 在什么时候抛？
2. 异常文本里的两个类型各是什么角色？
3. 关掉检查时，单例里的 clock 和新 scope 的 clock 是什么关系？
4. 为什么 `JournalStore` 可以是 singleton，而 `RequestClock` 不行？
5. 示例为什么要 `StopAsync`？

<details>
<summary>答案</summary>

1. 第一次解析那个抓住 scoped 服务的 singleton 时，不是 `Build` 的瞬间。
2. `RequestClock` 是被消费的 scoped，`CaptiveSingleton` 是 singleton。
3. 不相等。单例留着根上那一个，scope 里是另一个。
4. 存储没有请求级身份。clock 的身份就是「这一次请求」。
5. `Run` 会一直阻塞。示例要在打完请求之后退出。

</details>
