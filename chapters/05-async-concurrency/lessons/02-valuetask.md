# Task 和 ValueTask

`Task` 是堆上的对象。
它表示一份还没完成、或已经完成的操作，可以被多个等待者看到，也可以挂延续。
`ValueTask` 和 `ValueTask<T>` 是结构体。
已经完成的结果可以直接放在结构体里，不必再分配一个任务对象。
还没完成时，它里面通常是一个 `IValueTaskSource` 或一个 `Task`。
结构体省下的是「已经有结果」那一条路径，不是所有路径。

## 已经完成时，包装本身可以不分配

示例对同一个 `object` 做一万次包装。
一次真实输出：

```text
wrap-vt-10000=0 wrap-task-10000=720000
```

`new ValueTask<object>(item)` 再读 `Result`，一万次的分配差是 0。
`Task.FromResult(item)` 是 720000 字节，一次 72 字节。
这 72 字节是任务对象，不是那个 `item`。
`item` 在循环外面就建好了。
所以 `ValueTask` 适合「大多时候已经完成」的缓存、池的租用命中、以及刚刚算完的同步结果。
[`CompletedCache<T>`](../../../exercises/ch05/CompletedCache.cs) 每次 `ReadAsync` 都 `return new ValueTask<T>(value)`。
两次读取都得到同一个值。
不要把一个 `ValueTask` 字段留着反复等待。
每次调用造一个新的已完成结构体，这才是 0 字节那一行的写法。

## 必须只消费一次

已完成的 `new ValueTask<int>(42)` 在这套 SDK 上连 `await` 两次也还是 42。
`Task` 支撑的 `ValueTask` 也是。
`ManualResetValueTaskSourceCore<int>.GetResult` 连调两次，两次都返回 9。
这些都不是「可以消费两次」的许可。
它们只说明：有的实现把结果留在结构体里，第二次读还读得到。
池化的源不会。

通道的 `WaitToWriteAsync` 在容量被占满时返回一个还没完成的 `ValueTask<bool>`。
示例先记下 `IsCompleted` 是 false，读走一个元素，再 `await` 那个 `ValueTask`。
然后第二次看 `IsCompleted`：

```text
pending-before=False read=1 pending-after=True
channel-again=The result of the operation was already consumed and may not be used again.
```

异常类型是 `InvalidOperationException`。
源在第一次消费之后就把这次操作还回池里。
再读状态，读到的可能是别人的下一次操作，所以运行时直接拒绝。
规则因此是：一个 `ValueTask` 只 `await` 一次，或者只碰一次 `Result` / `IsCompleted` 的组合。
需要交给两个人，先 `.AsTask()`，然后每个人都等那个 `Task`。
`AsTask` 会在未完成的路径上分配，这是你为了共享付出的成本。

`GetAwaiter().GetResult()` 同样消费它。
在同步上下文里用 `GetResult` 等待未完成的 `ValueTask`，还会把第 4 课的死锁带回来。
未完成就 `await`。
已经完成并且你确定只有一个消费者，才读 `Result`。

## 真的要等的时候，它不一定更便宜

`ValueTask` 的文档把省分配限制在同步完成。
一旦方法里有 `await`，状态机仍然要存在。
上一章量过：没用的分配会被优化掉，用过的对象不会。
这里一样。
不要把公共 API 全换成 `ValueTask` 来「显得快」。
调用者如果总是 `.AsTask()`，你省下的那次分配又回来了，还多了一层容易用错的类型。
缓存命中、通道的同步读写、令牌桶里立刻拿到令牌，这些才是它的位置。
[`TokenBucket.AcquireAsync`](../../../exercises/ch05/TokenBucket.cs) 在还有令牌时返回 `ValueTask.CompletedTask`，要等时才返回一个真正的任务。

## 源和版本号

未完成的 `ValueTask<T>` 通常持有一个 `IValueTaskSource<T>` 和一个 `short` 令牌。
源实现 `GetStatus`、`OnCompleted` 和 `GetResult`。
令牌用来识别「这一次操作」。
操作完成后源可以被下一次 `WaitToWriteAsync` 复用，令牌变了，旧的 `ValueTask` 再调用 `GetStatus` 就走到你看到的那句 already consumed。
`ManualResetValueTaskSourceCore<T>` 是写这种源时的工具。
这套 SDK 上对它连续 `GetResult` 两次仍然返回 9。
通道的池化操作则拒绝第二次。
两种都见过之后，规则只能按更严的那个来：消费一次。

`AsTask` 在未完成时分配一个 `Task` 并把完成转给它。
这是把 `ValueTask` 交进 `List<Task>` 或 `WhenAll` 的正当办法。
已经完成时，`Result` 不必经过 `AsTask`。
示例量的是 `Result` 和 `FromResult`，不是 `AsTask`。
不要把 0 字节理解成「调用 `AsTask` 也不分配」。

同步完成的 `await` 不会把状态机装箱。
`CompletedCache` 连 `async` 都不用，因此也没有状态机。
下一课的字段列表属于真正有 `await` 的方法。

## 常见错误

- 把 `ValueTask` 存进字段，先看 `IsCompleted`，再 `await` 同一次。通道那一行就是这个错误。
- 用两次 `await` 在 `new ValueTask<int>(42)` 上「通过了」，就认为所有 `ValueTask` 都能这样。池化的源会抛。
- 在热路径上对已经完成的结果调用 `Task.FromResult`。这一万次是 720000 字节。
- 让调用者必须 `AsTask` 才能把结果放进 `List<Task>`。如果结果本来就要被很多人等，签名就应该是 `Task`。
- 在 `GetResult` 里同步等待。未完成的值任务不是给你堵线程用的。

## 可运行的例子

`dotnet run --project chapters/05-async-concurrency/examples/AsyncDemo` 打印 `wrap-vt-10000`、`wrap-task-10000` 和 `channel-again`。
720000 是这一次、这一万次、这个运行时的任务对象大小。
合同是已完成的 `ValueTask` 包装差为 0，而 `Task.FromResult` 更大。
不要把 72 写进断言。
[`CompletedCache<T>`](../../../exercises/ch05/CompletedCache.cs) 让你把「每次一个新的已完成值任务」写成可以测的类型。

## 检查点

1. 为什么一万次 `ValueTask` 包装是 0，而 `Task.FromResult` 是 720000？
2. `new ValueTask<int>(42)` 能 await 两次，为什么仍不能当成规则？
3. 通道第二次查询状态时的异常原文是什么？
4. 什么时候应该先 `AsTask`？
5. 缓存的 `ReadAsync` 为什么每次 `new ValueTask<T>`，而不是返回同一个字段？

<details>
<summary>答案</summary>

1. 已完成的 `ValueTask` 把引用放在结构体里。`Task.FromResult` 每次分配一个任务对象，这次是 72 字节。
2. 那是结果已经在结构体里的实现。池化的 `IValueTaskSource` 消费一次后会把操作还回去，再读就是错的。
3. `The result of the operation was already consumed and may not be used again.`
4. 两个或更多等待者要看同一份结果时。共享的是 `Task`，不是 `ValueTask`。
5. 字段里的那一个实例只能消费一次。每次调用造一个新的已完成结构体，读取者各自消费自己的那一个。

</details>
