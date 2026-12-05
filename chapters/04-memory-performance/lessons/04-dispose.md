# Dispose、SafeHandle 和终结器

内存由 GC 回收。
文件句柄、套接字、非托管内存不会。
`IDisposable.Dispose` 是你把这些资源交回去的方法。
终结器是最后的保险，它在 GC 终于发现对象死亡之后才跑，而且跑在专用线程上，顺序和时机都没有保证。
能在 `Dispose` 里做的事，不要留给终结器。

## using 声明的作用域

`using` 声明从这一行开始，到所在块结束。
它在块的末尾调用 `Dispose`，包括块里抛异常的情况。
一次真实运行的打印顺序是：

```text
-- using --
inside
disposed
after block
```

对应的形状是：

```csharp
{
    using var door = new Door();
    Console.WriteLine("inside");
}
Console.WriteLine("after block");
```

`Dispose` 发生在右花括号处，发生在后面的语句之前。
写在 `using` 同一行后面的代码已经看不到一个未释放的对象。
循环里的 `using` 声明在每一次迭代结束时释放。
不要把它理解成「循环结束后才释放」。
那是块的范围，不是循环的范围。

`using` 语句（带自己的花括号）和 `using` 声明调用的是同一个 `Dispose`。
声明少一层缩进，作用域更容易看错。
资源必须在方法的中间就交回去时，自己加一层花括号，不要让它活到方法末尾。

## 完整的释放模式

一个可能被继承的类型需要三步，而不是只写一个 `Dispose`。

1. 公开的 `Dispose()` 调用 `Dispose(true)`，然后 `GC.SuppressFinalize(this)`。
2. `Dispose(bool disposing)` 里，`disposing` 为真才碰其他托管对象。终结器调用的是 `Dispose(false)`，那些托管对象可能已经死了。
3. 终结器只调用 `Dispose(false)`。有了公开的 `Dispose` 并且调用过 `SuppressFinalize`，终结器就不再排队。

[`Gate`](../../../exercises/ch04/Resources.cs) 按这个形状写。
`ManagedReleases` 只在 `disposing` 为真时增加。
第二次 `Dispose` 不再增加。
密封的 [`CounterResource`](../../../exercises/ch04/Resources.cs) 没有继承，也就不需要 `Dispose(bool)` 和终结器。
它的 `Dispose` 必须幂等：第二次调用是空操作，`Use` 在释放之后抛 `ObjectDisposedException`。
幂等不是可选项。
`using` 和手写的 `finally` 可能对同一个对象都调用一次。

练习里的 `Gate.Dispose` 只有 `throw new NotImplementedException()`。
分析器要求 `Dispose` 调用 `SuppressFinalize`，所以练习文件用 pragma 关掉了这条，否则存根无法编译。
解答必须真的调用 `SuppressFinalize`。
不要把 pragma 抄进解答。

## SafeHandle

句柄不是 `IntPtr` 字段加一个终结器就安全了。
在终结器和另一条线程的 `Dispose` 之间，原始指针可能被提前复用。
`SafeHandle` 把「句柄还活着」和「释放只发生一次」放进运行时能理解的临界区。
`SafeHandleZeroOrMinusOneIsInvalid` 把 `0` 和 `-1` 当作无效句柄。

一次真实运行：

```text
-- safehandle --
invalid=False closed=False
released
after closed=True
```

`SetHandle(1)` 之后句柄值是 1，所以 `IsInvalid` 是 `false`，`IsClosed` 也是 `false`。
第一次 `Dispose` 调用 `ReleaseHandle`，打印 `released`。
第二次 `Dispose` 不再调用它。
之后 `IsClosed` 是 `true`。
释放逻辑写在 `ReleaseHandle` 里，而不是写在终结器里。
`SafeHandle` 自己有终结器，会在你忘记 `Dispose` 时兜底，而且不会把同一个句柄释放两次。
包装操作系统句柄时，优先继承 `SafeHandle`，不要自己写 `~MyHandle()`。

## 终结器复活

终结器里把 `this` 存进静态字段，对象就又活了。
这叫复活。
如果同时 `GC.ReRegisterForFinalize(this)`，它还会再进终结器队列。
下面这个类型故意这样做。
一次本地运行的输出是：

```text
-- resurrection --
finalizer resurrect
saved=True
finalizer resurrect
savedAfter=True
```

第一次终结器把对象放进 `Saved`。
把 `Saved` 置空再强制回收，终结器又跑了一次，并且因为 `Saved` 当时是空的，它再次复活。
这不是推荐写法。
这是一个坑：终结器不是「恰好跑一次」的析构函数，复活会让它再跑。
时机依赖 GC，所以这个程序不进 CI。
业务类型不要复活。
需要在终结器里做的唯一一件事，是释放非托管资源，并且忍受它可能很晚、也可能因为进程退出而根本不跑。

`IAsyncDisposable` 给的是异步释放。
[`AsyncCounter`](../../../exercises/ch04/Resources.cs) 是密封的，`DisposeAsync` 幂等，返回 `ValueTask.CompletedTask`。
`await using` 的作用域规则和 `using` 相同。
不要为了同步的计数器去实现异步接口。
只有释放本身需要 `await` 时才用它。

## 常见错误

- `Dispose` 不幂等。第二次调用再次归还池里的数组，或再次关闭句柄。
- 在终结器里访问其他托管对象。那些对象可能已经被终结。
- 实现了终结器，却不在 `Dispose` 里 `SuppressFinalize`。对象进入终结队列，回收要多一轮。
- 在终结器里复活对象并重新注册。上面的输出就是它会再跑一次的证据。
- 把 `using` 声明放在循环体内，以为资源会留到循环结束。它在每次迭代结束时释放。
- 用 `IntPtr` 保存操作系统句柄，自己在终结器里 `CloseHandle`。用 `SafeHandle`。

## 可运行的例子

这一课的三段输出来自一个 Release 小程序，类型就是上面的 `Door`、`DemoHandle` 和故意复活的 `Zombie`。
仓库里要你实现的是 [`Resources.cs`](../../../exercises/ch04/Resources.cs)。
`CounterResource` 的第二次 `Dispose` 不增加 `DisposeCalls`。
`Gate` 的第二次 `Dispose` 不增加 `ManagedReleases`。
`Use` 在释放后抛 `ObjectDisposedException`。
这些是测试锁住的行为，不依赖终结器的时机。

## 检查点

1. 为什么打印顺序是 `inside`、`disposed`、`after block`？
2. `Dispose(false)` 为什么不能碰其他托管对象？
3. `SafeHandle` 的第二次 `Dispose` 为什么没有第二行 `released`？
4. 复活再加 `ReRegisterForFinalize` 会产生什么现象？
5. 密封类型还需要终结器吗？

<details>
<summary>答案</summary>

1. `using` 声明在块结束时调用 `Dispose`，然后才执行块后面的语句。
2. 终结器线程调用 `Dispose(false)` 时，引用到的其他托管对象可能已经终结。只释放非托管资源。
3. `SafeHandle` 保证 `ReleaseHandle` 只运行一次。第二次 `Dispose` 看到句柄已经关闭。
4. 终结器会再跑。这次运行里两行都是 `finalizer resurrect`，而且第二次之后 `Saved` 又不是空的。
5. 不需要。密封类型如果只持有托管资源，一个幂等的 `Dispose` 就够了。非托管句柄交给 `SafeHandle`，让它自己终结。

</details>
