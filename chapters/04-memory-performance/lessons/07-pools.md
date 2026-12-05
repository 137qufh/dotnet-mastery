# ArrayPool 和自己的缓冲区

`stackalloc` 活不过方法。
每次 `new byte[n]` 把压力交给 GC，大了还会进大对象堆。
`ArrayPool<T>` 把数组租出去，用完还回来。
池里的数组是普通的堆数组，可以被 GC 看见。
池省下的是反复分配和回收，不是「这块内存不在堆上」。

## Rent 返回的往往更大

`ArrayPool<byte>.Shared.Rent(minimumLength)` 的合同是：数组长度至少是 `minimumLength`。
共享池按桶来备数组。
这次在 SDK 11.0.100 上对 `Shared` 的实际返回值是：

```text
rent 1 -> 16
rent 16 -> 16
rent 17 -> 32
rent 32 -> 32
rent 33 -> 64
rent 64 -> 64
rent 100 -> 128
rent 1000 -> 1024
rent 4096 -> 4096
rent 4097 -> 8192
```

`Rent(16)` 和 `Rent(32)` 恰好等于请求。
`Rent(17)` 是 32，`Rent(33)` 是 64，`Rent(4097)` 是 8192。
示例把 `Rent(17)` 写进了输出，`rent-17=32`，用完 `Return`。
你的逻辑必须用自己记下的「写入了多少」，不能用 `array.Length` 当数据长度。
多出来的槽是旧数据，或者是默认值，反正不是这次的输入。

桶的大小是运行时的实现。
测试不断言 `Shared.Rent(17).Length == 32`，只断言 `>= 17`。
上面的表是这一次的观察，用来理解「为什么租来的数组比我要的长」，不是公开合同。
换一个运行时，桶可以变，`>= n` 不会变。

`Return(array, clearArray: true)` 在归还前把数组清掉。
池会把数组再租给别人。
不清的话，下一位租用者可能读到你的令牌、密码或上一条报表。
共享池的默认 `Return` 不清。
放过程过敏感数据的缓冲区，明确传 `true`。
清零有成本。
纯数值、确定会被完全覆盖的缓冲区，可以不清，但要在注释里说明下一位租用者会先写后读。

## 归还必须恰好一次

`ArrayPool.Shared` 对同一个数组 `Return` 两次，这次测量打印的是 `second-return=no-throw`。
池的实现不替你记账。
接着再 `Rent(17)` 两次，输出是：

```text
len=32
same=True
a-is-first=True
b-is-first=True
```

第一次租到的长度是 32。
两次归还同一实例之后，接下来两次租用拿到的是同一个对象，而且就是最初那一块。
两个调用方会同时写它。
这是数据错乱，不是一个干净的异常。
所以包装类型自己记「已经归还过」。
这个别名是共享池这一次的行为，不写进单元测试。
池的内部结构可以变。
变不了的是：你不能依赖它替你发现第二次 `Return`。

`ArrayPool<T>.Create(maxArrayLength, maxArraysPerBucket)` 用来限制单块数组的上限，以及每个桶留下几块。
`Shared` 不把这两个旋钮交给调用方。
库代码用 `Shared`，是为了和进程里其他组件共用已经存在的桶。
应用如果知道缓冲区不会超过某个上界，自建池可以避免桶里留下远远大于业务需要的数组。
自建池的合同和 `Shared` 相同：`Rent` 至少给 n，第二次 `Return` 仍然要你自己拒绝。

归还之后，那块数组不再属于你。
别名实验里，后两次 `Rent` 拿到的就是已经 `Return` 过的那一块。
在 `Return` 之后继续写它，就是在写下一位租用者的缓冲区。
`PooledBuffer.Dispose` 清掉自己的字段，让之后的 `Write` 抛 `ObjectDisposedException`，而不是静默写进已经归还的数组。

[`PooledBuffer`](../../../exercises/ch04/PooledBuffer.cs) 就是这个包装。
构造时 `Rent(minimum)`，`minimum < 1` 抛 `ArgumentOutOfRangeException`，池是 `null` 抛 `ArgumentNullException`。
`Write` 在剩余空间不够时 `Rent(needed)`，把旧内容复制过去，再用 `clearArray: true` 归还旧数组。
`WrittenLength` 是数据，`Capacity` 是租来的数组长度，它可以更大。
`Dispose` 归还一次。
第二次 `Dispose` 抛 `InvalidOperationException`，并且不再 `Return`。
释放之后的 `Write` 和 `CopyWritten` 抛 `ObjectDisposedException`。
`CopyWritten` 的目标太短，抛 `ArgumentException`。

测试使用一个返回精确长度的假池，所以「先写 4 字节再写 2 字节」可以断言恰好两次 `Rent`、一次 `Return`。
对 `Shared` 不能这样断言，因为第一次租来的数组可能已经比 6 还长，增长根本不会发生。
假池把增长逻辑测清楚。
`Shared` 的桶表用来理解生产环境里的长度。

`MemoryPool<T>` 租出的是 `IMemoryOwner<T>`，里面是 `Memory<T>`。
规则相同：用 `owner.Memory.Span` 时不要假定长度等于你请求的长度，`Dispose` 归还一次。
跨 `await` 时持有 owner，不要持有 span。

## 常见错误

- 用 `rented.Length` 当本次数据的长度。`Rent(17)` 这次返回的是 32。多出来的 15 个字节不是输入。
- 相信 `Shared.Return` 会在第二次调用时抛异常。它不抛。重复归还要由你的类型拒绝。
- 归还时不清除，又把池给下一个请求用。敏感数据留在桶里。
- 增长时先 `Return` 旧数组再复制。旧数组的内容可以立刻被下一位租用者覆盖。先复制，再归还。
- 在 `Dispose` 里归还，又在终结器里归还一次。`PooledBuffer` 不设终结器，释放只走 `Dispose`，并且第二次抛异常。

## 可运行的例子

桶表来自对 `ArrayPool<byte>.Shared` 的一次 Release 运行，输出已全部列在上面。
示例重复其中一行：`rent-17=32`。
[`PooledBuffer`](../../../exercises/ch04/PooledBuffer.cs) 用假池锁住增长和双重归还。
写 4 个字节再写 2 个字节，`WrittenLength` 是 6，租用两次，归还一次。
第二次 `Dispose` 之后，归还次数仍然是 1。

## 检查点

1. `Rent` 的合同是「至少 n」还是「恰好 n」？
2. 为什么 `Rent(17)` 这次是 32，而 `Rent(16)` 是 16？
3. 为什么不能靠 `Shared.Return` 的异常来防止双重归还？
4. `clearArray: true` 在保护谁？
5. 测试为什么用假池而不是 `Shared` 来数 `Rent` 的次数？

<details>
<summary>答案</summary>

1. 至少 n。调用方必须自己记录有效长度。
2. 共享池按桶供给。16 落在现成的桶上，17 进入下一个桶。这是这次运行的观察，合同只保证 `>= 17`。
3. 这次测量里第二次 `Return` 不抛。池会把同一数组放进桶两次。
4. 下一位租用者。不清零，他可能读到你留下的数据。
5. `Shared` 可能一次就租出比 6 更长的数组，增长不会发生，次数不稳定。假池返回精确长度，增长才是确定的。

</details>
