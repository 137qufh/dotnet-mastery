# ArrayPool 和自己的缓冲区

`ArrayPool<T>.Shared.Rent(n)` 的合同是长度至少为 `n`。
这一进程里 `Rent(16)` 和 `Rent(32)` 返回的就是 16 和 32。
别的请求大小会落到更大的桶上。
测试只锁「不短于请求」。
数组来自池，不是 `new`。
用完必须 `Return`。
在 SDK 11.0.100 上，对同一块数组 `Return` 两次，`Shared` 没有抛异常。
池不负责发现重复归还。
重复归还会把同一块数组再借给别人，两处同时写入。

## 归还必须记在自己身上

[`PooledBuffer`](../../../exercises/ch04/PooledBuffer.cs) 接受一个 `ArrayPool<byte>`。
测试用的池按请求的长度分配，这样增长次数是可预测的。
`minimum` 小于 1 抛 `ArgumentOutOfRangeException`。
null 池抛 `ArgumentNullException`。

`Write` 在剩余空间不够时再 `Rent` 一块更大的，把已写的字节复制过去，然后 `Return` 旧的那块，并且 `clearArray: true`。
清空是为了不要把日志文本留在下一次借出的数组里。
从 4 字节写到 6 字节时，租金次数是 2，归还次数是 1。
旧数组还回去了，新数组还在对象里。
内容是 `1, 2, 3, 4, 5, 6`。

`Dispose` 把当前数组归还并清空，然后把「已经归还」记下来。
第二次 `Dispose` 抛 `InvalidOperationException`，并且不再调用 `Return`。
归还次数因此停在 1。
`Write` 和 `CopyWritten` 在归还之后抛 `ObjectDisposedException`。
`CopyWritten` 的目标比已写字节短，抛 `ArgumentException`，不写入一半。

`MemoryPool<T>.Shared.Rent` 返回一个 `IMemoryOwner<T>`。
`using` 它就会归还。
它适合 `Memory<T>` 要跨异步的时候。
纯同步的字节拼接用 `PooledBuffer` 这种显式的 `Rent` / `Return` 更容易看清谁还回去了。

## 检查点

1. `Rent` 的数组为什么可能比请求的更长？
2. 为什么不能靠 `ArrayPool.Shared` 发现重复 `Return`？
3. 增长时为什么要 `clearArray: true`？
4. 第二次 `Dispose` 为什么必须在调用 `Return` 之前失败？

<details>
<summary>答案</summary>

1. 池按内部的桶大小出借。合同只保证不短于请求。
2. 这一 SDK 上对同一数组 `Return` 两次不会抛。检测必须写在包装类型里。
3. 下一次借到这块数组的人不应看见上一次的日志字节。
4. 否则同一块数组会被归还两次。包装先记标志，再归还。

</details>

练习：[PooledBuffer](../../../exercises/ch04/PooledBuffer.cs)。
