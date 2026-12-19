# 重试、熔断、超时和套期

出站调用会失败。
策略是在失败的形状上选择，不是把 Polly 的全部策略都套上。

重试只适用于幂等操作。
`RetrySchedule.ExecuteAsync` 在 `InvalidOperationException` 上再试。
失败两次、第三次成功，工厂被调用 3 次。
如果那次调用是「创建一篇日志」，三次调用就是三篇。
第 10 章的幂等键就是为了这个。
没有键，重试会把副作用做多遍。
非 `InvalidOperationException` 不重试。
`ArgumentException` 立刻冒出。

不带抖动的指数退避是 `first * 2^attempt`。
基数 200 毫秒时，第 0、1、2 次重试的间隔是 200、400、800 毫秒。
`ArchitectureDemo` 打印 `retry-ms=200,400,800`。
这是纯函数，测试不睡觉。
Polly 8.7 的 `UseJitter` 用的是去相关抖动。
包文档写明：第一次重试的中位数接近基数 `f`，随后的中位数接近 `f * 2^t`。
第 0 次和第 1 次的实际延迟落在 0 到 `f * 2^(t+1)`。
更后的次数落在 0 到 `f * (2^(t+1) - 2^(t-1))`。
测试不把非零的 `Task.Delay` 交给 `FakeTimeProvider` 再从另一条线程 `Advance`。
那样做时，等待不会在这一次探测里结束。
所以流水线测试把等待留在纯函数里，执行器用零等待只数次数。

熔断和重试不同。
它不把同一次调用多试几遍。
它在失败比例过高时拒绝后续调用，给依赖恢复的时间。
`JournalBreaker` 和 `PollyGate` 用同一组数，跑同一套测试：

- 最少 4 次调用。
- 失败比例 0.5。
- 采样窗口 10 秒。
- 断开 5 秒。
- 只把 `InvalidOperationException` 算作失败。

四次失败本身仍是 `InvalidOperationException`。
电路在第四次之后打开。
下一次调用，手写的是 `CircuitOpenException`，Polly 的是 `BrokenCircuitException`。
`FakeTimeProvider` 前进 4 秒，仍是打开。
再前进 1 秒，也就是满 5 秒，半开的试探成功，随后的调用也成功。
半开试探如果再失败，抛出的是原来的 `InvalidOperationException`，再下一次又是打开。
三次失败不打开，因为没到 4 次。
采样窗口外的失败不算。
三次失败后把时钟前进 10 秒，再失败三次，电路仍关着。
`ArgumentException` 四次也不打开。

超时是「这次不要再等」。
`CallTimeout.ExecuteAsync` 用 `TimeProvider.CreateTimer` 在到期时取消这次调用。
动作在 5 秒内完成，返回原值。
动作挂在门上时，前进 4 秒，任务仍未完成。
再前进 1 秒，抛 `TimeoutException`，消息是 `The call timed out.`。
负的时长抛 `ArgumentOutOfRangeException`。
超时取消的是这一次调用的令牌。
调用方自己的取消仍按取消处理，不改写成超时。

套期是「第一次还没完成，就再发一次」。
`Hedge.RunAsync` 在主调用已经成功时不会启动第二次。
主调用还挂着、信号先到时，第二次运行，返回 5，计数是 1。
生产里那个信号是 `Task.Delay(delay, time)`。
测试用 `TaskCompletionSource`，所以不必推进时钟，也不会和 `FakeTimeProvider` 的等待缠在一起。
套期同样要求操作幂等。
两次都成功时，你必须能忍受做了两遍。

`Microsoft.Extensions.Http.Resilience` 的 `AddStandardResilienceHandler` 会带上默认的重试间隔。
那些间隔是真的等待。
这一章的测试不用它。
生产注册可以套标准处理器，但幂等和熔断的数字要写明，不能靠默认值。

★ 手写熔断是这一章的难题之一。
`JournalBreaker` 的状态是 Closed、Open、HalfOpen。
它和 `PollyGate` 跑同一套 `BreakerTests`。
打开时的异常类型可以不同，状态转换必须相同。

## 和 Polly 对齐的那一组断言

手写熔断和 `PollyGate` 共用 `BreakerTests` 的数据行 `journal` 和 `polly`。
四次失败后打开、4 秒仍打开、满 5 秒试探成功、半开失败后再打开、三次失败不打开、窗口外的失败不计、`ArgumentException` 不计。
这些断言不比较异常的具体类型名，打开状态接受两种异常。
其余调用要求精确的 `InvalidOperationException` 和消息 `down`。

采样用 `now - sample.At >= SamplingDuration` 丢掉旧样本。
恰好 10 秒的旧失败不再计数。
若改成严格小于，恰好 10 秒的三次失败会留下来，第四次新的失败会把电路打开，Polly 那一行仍是绿的，手写那一行变红。
窗口的边界是按 Polly 8.7 在这次测试里的行为对齐的，不是按一个更宽松的不等式。

自定义最少次数也会打开。
`MinimumThroughput = 2`、`FailureRatio = 1` 时，两次失败之后下一次就是 `CircuitOpenException`。
默认值不是唯一能测的一组。
测试锁的是规则，默认值只是 `BreakerSettings` 上的那一组。

## 常见错误

- 对创建类的 POST 无条件重试。
- 用线程睡眠等熔断恢复。时钟是 `TimeProvider`。
- 把第四次失败本身断言成 `CircuitOpenException`。打开发生在它之后。
- 半开失败时期望 `CircuitOpenException`。那一次抛的是操作自己的异常。
- 套期和重试当成一回事。重试是失败之后。套期是还没失败就再发一次。
- 超时之后仍把调用方的取消说成 `TimeoutException`。

## 可运行的例子

`ArchitectureDemo` 用 `JournalBreaker` 和 `FakeTimeProvider` 打印：

```text
fail1=InvalidOperationException
fail2=InvalidOperationException
fail3=InvalidOperationException
fail4=InvalidOperationException
open=CircuitOpenException
after-4s=CircuitOpenException
half-open=ok
retry-ms=200,400,800
```

Polly 的同序测试在 `BreakerTests`，打开时的类型名是 `BrokenCircuitException`。
超时的 4 秒和 5 秒在 `RetryTests`，示例不跑那条挂起的调用。

## 检查点

1. 四次失败的下一次调用是什么？
2. 前进 4 秒为什么还不够？
3. 半开失败抛什么？
4. 为什么重试次数测试不用 `Task.Delay`？
5. 套期在主调用已成功时做了什么？
6. 挂起的调用在超时满 5 秒时抛什么？

<details>
<summary>答案</summary>

1. 手写实现是 `CircuitOpenException`。Polly 是 `BrokenCircuitException`。
2. 断开时长是 5 秒。4 秒仍打开。
3. `InvalidOperationException`。再下一次才是打开。
4. 从另一条线程 `Advance` 不能可靠地结束 Polly 的等待。次数用零等待，间隔用纯函数。
5. 不启动第二次。`hedges` 是 0。
6. `TimeoutException`，消息是 `The call timed out.`。前进 4 秒时任务还没完成。

</details>
