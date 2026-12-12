# 配置和选项

端点里不要到处写 `Configuration["Journal:MaxTitleLength"]`。
字符串键散落之后，改一个名字要靠搜索。
选项模式把一节配置绑成 `JournalLimits`：`MaxTitleLength`、`SigningKey`、`EventInterval`。
绑定发生在 `AddOptions<JournalLimits>().Bind(section)`。
缺了键就用类上的默认值：标题最长 80，间隔 1 秒，签名密钥是空字符串。

## 三种读法

`IOptions<T>` 是单例，第一次解析之后把值留着。
`IOptionsSnapshot<T>` 跟 scope 走，一个请求一份。
`IOptionsMonitor<T>` 的 `CurrentValue` 会在配置重新加载之后更新。

`OptionsTests.Monitor_sees_a_reloaded_maximum` 用内存配置。
先绑成 40。
`CurrentValue.MaxTitleLength` 是 40。
然后给根配置赋值并 `Reload()`。
`CurrentValue` 变成 12。
只赋值、不 `Reload`，这套内存提供程序不会通知监视器，值停在 40。
这是这次 SDK 上实测的顺序，不是「赋值就等于热更新」。

`Configure<JournalLimits>(section)` 会登记配置的 change token。
`AddOptions<T>().Bind(section)` 在同一次试验里没有把监视器接上这个 token。
宿主里要热更新，用会登记 token 的那条重载。

## ValidateOnStart

空的签名密钥能绑上，但签不出能用的 JWT。
`LimitValidation` 实现 `IValidateOptions<JournalLimits>`：

- `MaxTitleLength` 必须在 1 到 200。
- `SigningKey` 的 UTF-8 字节数至少 32。
- `EventInterval` 不能是负的。

`ValidateOnStart` 把这次检查挪到宿主启动，而不是第一次有人读选项的时候。
测试直接 `JournalApplication.Build` 再 `StartAsync`。
短密钥抛的是：

```text
OptionsValidationException
SigningKey must be at least 32 bytes.
```

`MaxTitleLength=0` 则是 `MaxTitleLength must be 1..200.`
`EventInterval=-00:00:01` 则是 `EventInterval must not be negative.`
三条都是启动失败，请求还没进来。
32 字节整（测试常量 `0123456789abcdef0123456789abcdef`）通过。
31 个 `k` 不通过。
间隔为 0 通过，SSE 测试靠这个不睡觉。

密钥太短时，JWT 的 `SymmetricSecurityKey` 不会拿空字节去构造。
`Build` 只在长度够 32 时才放进 `TokenValidationParameters`。
不够的情况由选项验证拒绝启动，而不是让第一张令牌抛一个密码学异常。

## 谁在读当前值

`JournalStore` 保存的是 `IOptionsMonitor<JournalLimits>`，在 `Add` 和 `TryRetitle` 里读 `CurrentValue.MaxTitleLength`。
不是在构造函数里把 80 抄进字段。
`StoreTests.The_maximum_is_read_on_each_call` 用一个测试用的监视器：上限先是 2，`ship` 被拒绝；改成 80 之后同一句 `Add` 成功。
如果构造时抄走了 2，后面的修改不会生效。

签名密钥本身不热更新进已经建好的 `TokenValidationParameters`。
那份密钥在 `Build` 时读了一次。
改配置不会换验证密钥。
课文把「会变的上限」和「启动时固定的密钥」分开，避免说成所有选项都会跟着 `Reload` 走进 JWT 中间件。

## 启动参数

示例把三件东西放在命令行上，而不是 appsettings 文件里：

```text
--Journal:SigningKey=0123456789abcdef0123456789abcdef
--Journal:MaxTitleLength=80
--Journal:EventInterval=00:00:00
```

密钥 32 个 ASCII 字符，正好 32 字节。
间隔为 0 是为了演示进程不要停在 SSE 上。示例自己并不请求 `/events`。
测试工厂用同名的内存键覆盖。
后加入的配置源赢。
因此工厂不必删除命令行源，只要自己的键在最后。

`JournalLimits` 上的默认值只在键缺失时出现。
工厂如果把 `MaxTitleLength` 设成 4，`ship` 仍是 201，`ships` 是 400。
默认的 80 没有再参与这次请求。
这就是绑定的当前值，不是类上的字段初始值被缓存住了。
`LimitValidation` 对 1 和 200 返回成功，对 201 失败。
31 字节的密钥失败，32 和 64 成功。
间隔恰好为 0 成功，负的一秒失败。
这些边界在 `LimiterTests` 和 `TableTests` 里，不需要把宿主拉起来。
宿主那一条只保留「短密钥让 `StartAsync` 抛 `OptionsValidationException`」，避免每一档长度都支付一次启动。

## 工厂会把这次异常换掉

`WebApplicationFactory.CreateClient` 不直接调用你的 `StartAsync`。
它包了一层 `DeferredHost`。
`Program.Main` 在另一条线程上 `Run`。
`ValidateOnStart` 失败时，`Run` 的 `finally` 会释放宿主，包括 `IServiceProvider`。
真正的 `OptionsValidationException` 被放进一个 `TaskCompletionSource`。
`DeferredHost.StartAsync` 紧接着做的是：

```csharp
_host.Services.GetRequiredService<IHostApplicationLifetime>()
```

如果释放先发生，这一行抛的是：

```text
System.ObjectDisposedException: Cannot access a disposed object.
Object name: 'IServiceProvider'.
```

Windows 上整套并行测试跑到这里时，这条竞态输了。
`A_short_signing_key_fails_at_start` 和 `A_zero_maximum_fails_at_start` 期望验证异常，实际拿到的是上面的释放异常。
Ubuntu 同一次提交赢了竞态，所以看到的仍是 `OptionsValidationException`。
这不是 EventLog 自己抛出的类型，而是启动失败之后工厂又去用已经释放的容器。
Windows 默认宿主会晚一点登记事件日志，失败路径更慢，更容易输。
合同仍然是验证异常。
所以这两条测试不走 `CreateClient`，而是对 `Build` 出来的应用调用 `StartAsync`，异常就是宿主抛出的那一个。

## 常见错误

- 在单例构造函数里读 `IOptions<T>.Value` 再存字段，然后以为 `IOptionsMonitor` 会改那个字段。
- 只 `Bind`，不 `ValidateOnStart`。错误要等第一条请求才出现，而且堆栈在业务代码里。
- 把签名密钥的长度检查放在发令牌的地方，宿主却能带着空密钥启动。
- 用 `Reload` 之前的赋值当作监视器已经更新。这次的内存配置不是这样。
- 在端点里继续读 `IConfiguration` 的魔法字符串，选项类成了摆设。
- 用 `CreateClient` 断言 `ValidateOnStart` 的异常类型。工厂的 `DeferredHost` 可能先碰到已释放的 `IServiceProvider`。

## 可运行的例子

`ApiDemo` 用命令行传入 `--Journal:SigningKey=` 和 `--Journal:MaxTitleLength=80`。
没有这把密钥，进程会在 `StartAsync` 时被 `OptionsValidationException` 拦住，打不出 `201`。

## 检查点

1. 为什么不在端点里读配置字符串？
2. `ValidateOnStart` 把失败挪到了什么时候？
3. 短密钥的异常类型和文本是什么？
4. 监视器在这次试验里还要哪一步才会从 40 变成 12？
5. `JournalStore` 为什么持有 `IOptionsMonitor` 而不是一个 `int`？

<details>
<summary>答案</summary>

1. 键名会散落。选项类把一节配置收成有类型的对象。
2. 宿主启动，第一条请求之前。
3. `OptionsValidationException`，`SigningKey must be at least 32 bytes.`
4. 对 `IConfigurationRoot` 调用 `Reload()`。只赋值不够。
5. 上限可能在进程活着的时候被重新加载。字段里的整数不会自己变。

</details>
