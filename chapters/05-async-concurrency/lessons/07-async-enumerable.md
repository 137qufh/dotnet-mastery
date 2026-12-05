# IAsyncEnumerable

`IEnumerable<T>` 在每次 `MoveNext` 时同步产生下一项。
下一项如果要等 I/O，同步枚举只能堵住线程。
`IAsyncEnumerable<T>` 把 `MoveNext` 变成 `MoveNextAsync`。
`await foreach` 是它的消费语法：等到下一项，处理，再等。
取消和提前退出是这个循环的一部分。

## 生产

[`Sequences.RangeAsync`](../../../exercises/ch05/Sequences.cs) 从 `start` 开始产生 `count` 个整数。
`count` 小于 0 时，方法在返回枚举器之前抛 `ArgumentOutOfRangeException`。
调用者还没进入循环就失败，这和参数检查放在状态机外面是同一条规则。
`count` 是 0，循环一次也不进。
从 3 开始的 4 个数是 3、4、5、6。
从 `int.MaxValue` 开始再要两个数，第二个递增进 `checked`，抛 `OverflowException`。
加法若是不检查的，会静默变成负数，调用者还以为序列是递增的。

私有迭代器带 `[EnumeratorCancellation]`。
`await foreach` 如果自己带着令牌，编译器会把它传给枚举器。
公开方法也接受一个令牌参数，测试把令牌直接传进来。
两项都要有：库的调用者会用参数，`await foreach` 的取消语法走特性。
只写特性、公开方法却不转发，显式传入的令牌会被丢掉。

循环在每次 `yield return` 之前检查令牌。
测试在收到第一项之后取消。
循环抛出取消，列表里只有那一项。
已经交出去的项不会被收回。
还没产生的项不会再产生。

## 消费

`await foreach` 结束时会释放枚举器。
枚举器如果持有通道阅读器或文件句柄，`DisposeAsync` 就是归还的地方。
用 `break` 离开循环也会释放。
用 `GetAsyncEnumerator` 手写时，你要自己 `await using`。
忘了释放，通道的读者就一直占着，生产者会堵在有界写入上。

不要把异步序列收成 `List<T>` 再返回，除非调用者确实需要随机访问并且你承受得住全部材料都在内存里。
导入管道用通道而不是先物化一整份列表，就是为了让慢的消费者挡住快的生产者。
序列是这个压力的拉取一侧：消费者要下一项时，生产者才做下一项。
通道是推的一侧：生产者写入，满了就等。
两者都避免「先把一百万行读进 `List<string>`」。

`IAsyncEnumerable<T>` 不是线程安全的枚举。
一个枚举器不要两个 `await foreach` 同时拉。
要广播，把项写进通道，让每个消费者有自己的读者，或者接受一次复制。

## 和同步序列的边界

已经在内存里的数组不需要异步序列。
`foreach` 就够了。
硬把它包成 `async` 迭代器，每一项都付一次状态机。
异步序列用于下一项本身要等：网络、磁盘、通道里还没有元素。
[`WordCounts`](../../../exercises/ch05/WordCounts.cs) 的输入因此是 `IReadOnlyList<string>`。
单词已经在手里。
并行的是计数，不是枚举器的 `MoveNext`。

## 取消和 ConfigureAwait 怎么写在循环上

`await foreach (int value in Sequences.RangeAsync(1, 5, token))` 把令牌放进参数。
序列如果是别人写的、参数里没有令牌，`await foreach` 可以写成 `.WithCancellation(token)`。
两种都要在迭代器里真正检查，特性才会把令牌送到 `ThrowIfCancellationRequested`。
只在外面写 `WithCancellation`、迭代器却从不读 `[EnumeratorCancellation]` 的参数，循环不会停。

`await foreach` 也有 `ConfigureAwait(false)`。
库在消费自己的序列时应该写上，理由和第 4 课相同：不要把调用者的同步上下文拖进每一次 `MoveNextAsync`。
应用程序在 UI 上要更新界面时，可以保留默认，让每一项都回到那个上下文。
这会让循环变串行地经过 UI 线程。
大批量导入不要这样做。
导入用通道和工人，工人上是 `ConfigureAwait(false)` 的世界。

提前 `break` 仍然释放枚举器。
释放时如果还有挂起的 `ReadAsync`，通道或流应在 `DisposeAsync` 里结束它。
我们的范围序列没有额外资源，释放是空的。
习惯仍然要养成：消费侧用 `await foreach`，不要把 `GetAsyncEnumerator` 的结果存进字段又忘了释放。

`IAsyncEnumerator<T>.MoveNextAsync` 返回 `ValueTask<bool>`。
`true` 表示 `Current` 有新值，`false` 表示结束。
`await foreach` 把这个值任务消费一次。
手写循环时不要把 `MoveNextAsync` 的结果存下来再看第二次，理由和第 2 课的通道一样。
结束之后读 `Current` 没有定义。
把最后一项留在调用者自己的变量里。

## 常见错误

- 在异步迭代器里忽略令牌。取消了 `await foreach`，循环还在把其余行拉完。
- `count < 0` 放到第一次 `MoveNextAsync` 才抛。调用者无法在开始前拒绝参数，资源可能已经打开。
- 手写枚举器而不 `DisposeAsync`。底层的等待一直挂着。
- 两个循环共享一个枚举器。`MoveNextAsync` 会交错。
- 为了接口统一，把内存中的数组也包成异步序列。你为每一项分配状态机，却没有任何 I/O。
- 无检查地 `value++`。跨过 `int.MaxValue` 时序列变成负数，调用者不会看到异常。

## 可运行的例子

这一课的合同在测试里，不在示例的打印行里。
`RangeAsync(3, 4)` 得到 3、4、5、6。
取消发生在第一项之后，集合里只有第一项。
示例证明的是时钟和状态机那些跨课的事实。
序列的输出用断言锁住，因为顺序和个数是精确的，不需要一段控制台日志才算数。
你仍然可以在一个小程序里 `await foreach` 并把数字打印出来，期望就是这四个数。

## 检查点

1. `count < 0` 为什么在调用 `RangeAsync` 时就抛，而不是在循环里抛？
2. `[EnumeratorCancellation]` 和参数上的令牌各给谁用？
3. 取消之后，已经 `yield` 的项还在不在？
4. 什么时候不该把数据源写成 `IAsyncEnumerable<T>`？
5. 为什么溢出用 `checked`？

<details>
<summary>答案</summary>

1. 参数在进入状态机之前就错了。调用者可以不开始枚举就失败。
2. 特性接住 `await foreach` 自己的令牌。参数接住调用者显式传入的令牌。两个都要转发进循环。
3. 在。已经交给调用者的项属于调用者。取消停止的是后面的项。
4. 下一项已经在内存里、不需要等待的时候。数组用 `foreach`。
5. 不检查的递增会绕过 `int.MaxValue` 变成负数。调用者看到的应是异常，不是一条悄悄变向的序列。

</details>
