# Dispose，而不是终结器

终结器在 GC 决定回收对象之后的某个时刻运行。
这个时刻跨操作系统、跨 Server GC 和 Workstation GC 都不稳定。
这一章不把「等终结器跑完」写成测试合同。
需要释放的东西，用 `IDisposable` 或 `IAsyncDisposable`，在离开作用域时释放。

## using 是 try/finally

```csharp
using (resource)
{
    throw new InvalidOperationException("stop");
}
```

循环体或语句体抛了，`Dispose` 仍然被调用。
[`CounterResource`](../../../exercises/ch04/Resources.cs) 把调用次数记下来。
抛出之后次数是 1。
再调用一次 `Dispose`，次数仍是 1。
`Dispose` 必须可以重复调用。
第二次什么都不做。
`Use` 在释放之后抛 `ObjectDisposedException`。

## 未密封类型的模式

[`Gate`](../../../exercises/ch04/Resources.cs) 没有终结器。
它仍然按标准形状写：

```csharp
public void Dispose()
{
    Dispose(true);
    GC.SuppressFinalize(this);
}

protected virtual void Dispose(bool disposing)
{
    if (_disposed) return;
    _disposed = true;
    if (disposing) ManagedReleases++;
}
```

`disposing` 为 true 表示是使用者调用的，可以碰其他托管对象。
为 false 表示从终结器进来，那些对象可能已经死了。
我们不提供终结器，所以 false 这条路没有测试。
`SuppressFinalize` 仍然要调用。
派生类如果以后加上终结器，不会在已经释放之后再跑一遍。
分析器 CA1816 要求这一点。
练习桩只抛 `NotImplementedException`，所以桩上关掉了这条诊断。解答里必须调用。

密封类型不需要 `protected virtual Dispose(bool)`。
`CounterResource` 是密封的，一个公开的 `Dispose` 就够了。
不要给每个密封类都配一个终结器。
终结器让对象多活一轮回收，并且把线程池拉去跑不确定的代码。

## await using

[`AsyncCounter`](../../../exercises/ch04/Resources.cs) 实现 `IAsyncDisposable`。
`await using` 在块结束时调用 `DisposeAsync`，包括块里抛出的时候。
测试在 `await using` 之后再调用一次，次数仍是 1。
`DisposeAsync` 返回 `ValueTask.CompletedTask`，因为这里没有真正的异步取消。
有异步刷新要做时，才把工作放进这个方法。
不要在 `DisposeAsync` 里调用阻塞的 `Dispose`，也不要在同步 `Dispose` 里 `.GetAwaiter().GetResult()`。

## 检查点

1. 为什么这一章不测试终结器的运行时机？
2. `using` 的块抛异常时，`Dispose` 还会跑吗？
3. `Dispose(bool)` 的 `false` 为什么不能碰别的托管对象？
4. 密封类为什么不必写 `protected virtual Dispose(bool)`？

<details>
<summary>答案</summary>

1. 时机随 GC 模式和操作系统变。合同应该是 `Dispose` 被调用，而不是「某一次回收之后」。
2. 会。`using` 是 `try/finally`。
3. 那是终结器路径。其他托管对象可能已经回收。
4. 没有派生类需要覆盖它。一个公开的 `Dispose` 就完整了。

</details>

练习：[Resources](../../../exercises/ch04/Resources.cs)。
