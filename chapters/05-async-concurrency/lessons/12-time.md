# TimeProvider

`DateTime.UtcNow` 和 `Task.Delay` 读的是机器的时钟。
测试若要等一秒才知道超时是否生效，就会随负载偶发失败，而且套件会变慢。
`TimeProvider` 把「现在几点」和「过一会儿叫我」收成一个可以替换的类型。
产品代码用 `TimeProvider.System`。
测试用 `FakeTimeProvider`，调用 `Advance` 把时间往前拨。

## 钟和延迟

示例：

```text
delay-before=False delay-after=True now=2026-12-05T00:00:00.5000000+00:00
```

`FakeTimeProvider` 从 2026-12-05 00:00:00Z 开始。
`Task.Delay(500ms, time)` 在 `Advance` 之前没有完成。
拨 500 毫秒之后，延迟完成，`GetUtcNow` 是同一时刻加上这 500 毫秒。
没有任何线程睡了半秒。
`CreateTimer` 走同一条路径。
[`Cooperative.Timeout`](../../../exercises/ch05/Cooperative.cs) 用它在延迟结束时取消令牌。
拨两秒，两秒的源变为已取消。
拨四秒，五秒的源仍然未取消。
延迟是 0，不等拨钟，源在返回前就取消。

`FakeTimeProvider` 在 `Microsoft.Extensions.TimeProvider.Testing` 里，不在共享框架里。
练习项目不引用它。
练习只依赖 `TimeProvider`，测试把假时钟传进去。
这样产品代码不会带着测试包。

## 令牌桶

[`TokenBucket`](../../../exercises/ch05/TokenBucket.cs) 是这一课的星号练习。
容量是桶里最多有多少令牌。
每隔 `refillInterval` 补充一枚，但不超过容量。
构造时桶是满的。
容量小于 1、间隔不是正数、时钟是 `null`，都拒绝。

还有令牌时，`AcquireAsync` 同步取走一枚，返回已完成的 `ValueTask`。
没有令牌时，调用者排进队列，桶用 `Task.Delay(剩余时间, timeProvider)` 等到下一枚。
`FakeTimeProvider.Advance` 一个间隔，队首的等待者完成，令牌被他取走。
再拨一个间隔，下一位才完成。
一次拨两个间隔、容量够的时候，两个等待者一起被放开，因为补充按流逝的时间计算，不是按「定时器响了几次」少算。
拨很多个间隔也不会让可用令牌超过容量。
取走一枚再拨十秒，容量 2 的桶读出来仍是 2。

取消排在队列里的等待者，不消耗令牌。
`ReadAvailable` 在取消之后仍是 0，如果桶本来就是空的。
之后再拨一个间隔，那一枚没人领的令牌回到桶里，读数是 1。
已经取消的令牌在 `AcquireAsync` 入口就抛 `OperationCanceledException`，不会占住队列。

公平性来自队列，不来自「谁先被线程池叫醒」。
两个等待者按 `AcquireAsync` 的调用顺序离开。
测试记录 1 然后 2。
这在单线程的测试里是确定的：两次调用都在 `Advance` 之前返回了未完成的 `ValueTask`。

## 不要在桶里睡眠

实现如果用 `Thread.Sleep` 或没有 `TimeProvider` 的 `Task.Delay`，测试就得等真实间隔。
本章的测试不允许这样做。
生产里的 `TimeProvider.System` 仍然对应真实时间，行为不变。
只是「时间过去了」这件事在测试里由 `Advance` 宣布。

定时器回调里要能处理源已经被释放。
`Cancel` 抛 `ObjectDisposedException` 时把它吃掉，再把自己 `Dispose`。
否则一次超时会留下周期为无限的定时器，测试进程越跑句柄越多。

## 别打开自动前进

`FakeTimeProvider` 有 `AutoAdvanceAmount`。
把它设成一个正的时间间隔后，等待本身会把假时钟往前推。
测试看起来像真的等过了那段时间，`Advance` 和自动前进叠在一起，断言就不再说明是谁让延迟完成的。
这一章的测试保持默认值。
只有显式的 `Advance` 移动 `GetUtcNow`。
示例里的 `now=` 因此正好是起点加上 500 毫秒，不是「跑测试花掉的墙钟」。

`GetTimestamp` 和 `GetElapsedTime` 也来自同一个提供者。
用 `Stopwatch` 量假时钟驱动的等待，量到的是墙钟，通常接近 0。
那不能用来证明延迟「真的等了 500 毫秒」。
证明是 `delay-before=False` 然后 `delay-after=True`，以及 `now` 的增量。
产品代码如果要超时，把同一个 `TimeProvider` 传给延迟和传给 `Timeout`。
混用 `TimeProvider.System` 和假时钟，测试拨的是一个钟，代码等的是另一个。

定时器的周期参数用 `Timeout.InfiniteTimeSpan` 表示只触发一次。
周期若是补充间隔，回调会反复进来。
令牌桶不用周期定时器。
它每次只武装一段剩余时间，醒来后再看队列。
这样取消最后一个等待者之后，不会留下一个仍在滴答的周期回调。

## 常见错误

- 在库里直接调用 `DateTime.UtcNow`，又希望测试控制时间。把 `TimeProvider` 从构造函数传进来。
- `Advance` 之前就断言等待者已经完成。假时钟不会自己走。
- 补充逻辑用 `Thread.Sleep`。测试会变慢，而且在忙碌的 CI 上不稳定。
- 让令牌超过容量。拨十秒不该把容量 2 变成 12。多出来的时间只是把桶装满。
- 取消等待者时仍把令牌减掉。取消表示他没拿到许可，下一枚应留给队列里的别人，或在没人等时回到桶里。
- 把测试包引用进练习项目。`FakeTimeProvider` 只出现在测试和示例里。

## 可运行的例子

示例打印 `delay-before`、`delay-after` 和 `now=` 那一行。
桶的排队、容量和取消在 [`TokenBucketTests`](../tests/TokenBucketTests.cs)。
拨一个一秒的间隔只放开队首，再拨一次才放开下一位。
这些断言在 Ubuntu 和 Windows 上使用同一个假时钟，不读墙钟。

## 检查点

1. `FakeTimeProvider` 的 `Advance` 代替了什么？
2. 为什么练习项目不引用测试包？
3. 桶在构造之后、任何 `AcquireAsync` 之前有多少令牌？
4. 为什么一次拨两个间隔可以放开两个等待者？
5. 取消正在等的 `AcquireAsync` 之后，令牌数为什么不变？

<details>
<summary>答案</summary>

1. 它代替真实时间的流逝。登记在这个提供者上的延迟和定时器会在拨过它们的期限时完成。
2. 产品类型只需要抽象的 `TimeProvider`。假时钟是测试工具，不应成为练习程序集的依赖。
3. 等于容量。桶从满开始。
4. 补充量按流逝时间和间隔相除，再被容量封顶。两个间隔而且容量够，就是两枚令牌，队列里的两个人都能取走。
5. 他还没取到令牌。取消只是离开队列。令牌仍是 0，直到下一个间隔把它补回来并且没有人正在等。

</details>
