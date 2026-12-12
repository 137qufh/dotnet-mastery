# async 状态机

`async` 方法不是「在后台线程跑的方法」。
编译器把它切成一段一段。
每一段结束在一个 `await`。
操作还没完成时，方法返回一个没完成的 `Task`，局部变量活在堆上的状态机里。
完成之后，延续从下一段接着跑，而且不一定回到原来的线程。

## 编译器实际生成的字段

示例里的方法是：

```csharp
public static async Task<int> SampleAsync(int value, Task pause)
{
    int local = value + 1;
    await pause;
    return local + 2;
}
```

反射读到的状态机和字段是：

```text
machine=<SampleAsync>d__0
fields=<>1__state,<>t__builder,value,pause,<local>5__2,<>u__1
```

这些名字是编译器的，不是你可以调用的 API。
`<>1__state` 是 `int`，记住下一次该从哪一段继续。
`-1` 通常表示还没开始或已经结束，`0` 表示停在第一个 `await`。
数字会随编译器变，测试不锁死某个魔数。
`<>t__builder` 是 `AsyncTaskMethodBuilder<int>`。
它负责创建那个 `Task`，并在结束时写入结果或异常。
`value` 和 `pause` 是参数，被复制进状态机，因为 `await` 之后还要用。
`<local>5__2` 是局部变量 `local`。
它跨过了 `await`，所以不能只留在栈上。
`<>u__1` 是 `TaskAwaiter`，保存正在等的那个等待者。

方法被调用时，先同步执行到第一个 `await`。
`pause` 已经完成，就继续同步执行，调用者拿到的是已完成的任务。
`pause` 还没完成，状态机被装箱到堆上，`pause` 完成后再调用生成的 `MoveNext`。
这就是「`await` 把方法切开」的字面意思。
没有 `await` 的 `async` 方法也会被编成状态机，只是通常一次就走完。
能不用 `async` 就不用：直接 `return Task.FromResult` 或 `return new ValueTask<T>`，连状态机都不生成。
[`CompletedCache<T>`](../../../exercises/ch05/CompletedCache.cs) 就是这样。

## 你能观察到的顺序

[`AsyncSequence.RunAsync`](../../../exercises/ch05/AsyncSequence.cs) 把三步写进调用方的列表。
`"start"` 写在第一个 `await` 之前，所以方法返回时它已经在列表里。
第一个暂停完成，才出现 `"middle"`。
第二个暂停完成，才出现 `"end"`。
测试用的是默认的 `TaskCompletionSource`。
`SetResult` 在返回之前，就在调用它的线程上跑完这次延续，所以 `"middle"` 在 `SetResult` 返回时已经在列表里。
两个暂停都已经完成时，三次添加都发生，调用者 `await` 之后看到完整的三步。
这和状态机的字段对得上：`"start"` 在进入等待之前，还在最初那次同步执行里；后面的字符串在后来的 `MoveNext` 里。

异常也从这里出去。
`await` 之前抛出的异常，如果方法是 `async` 的，通常被装进返回的任务，而不是同步抛给调用者。
这一章的公共方法因此把参数检查放在非 `async` 的外壳里，再调用私有的状态机方法。
`null` 立刻抛 `ArgumentNullException`。
练习桩也是同步的 `throw`，自检才能认出它是桩。
你自己写的 `async` 方法如果第一行就检查参数，调用者必须 `await` 才看得到那个异常。

## 延续跑在哪

`MoveNext` 被谁调用，决定了后半段在哪个线程。
没有任何同步上下文时，它多半被线程池调度。
有同步上下文时，默认会投回那个上下文。
下一课测量这件事。
状态机本身不保证线程。
它只保证：局部变量还在，`await` 前后的代码不会重入交错在同一次执行里。
两次调用是两个状态机。
一个状态机不会同时跑两段 `MoveNext`，除非你在等待期间从另一个线程再入同一个实例，而生成的机器不是为那个设计的。

`ConfigureAwait(false)` 写在 `await` 上，影响的是这一次等待结束时要不要回上下文。
它不改变状态机的字段，也不取消令牌。
它只改变 `<>u__1` 那个等待者完成之后把 `MoveNext` 送到哪。

## 建造器和同步完成

返回 `Task<int>` 的方法，字段 `<>t__builder` 的类型是 `AsyncTaskMethodBuilder<int>`。
返回 `ValueTask<int>` 时，建造器换成 `AsyncValueTaskMethodBuilder<int>`。
示例的方法返回 `Task<int>`，所以你看到的是前者。
建造器在第一次暂停时才把状态机装箱。
如果 `pause` 已经完成，`await` 发现等待者已经结束，`MoveNext` 就在调用者的线程上继续跑完，任务以完成状态返回。
[`AsyncSequence`](../../../exercises/ch05/AsyncSequence.cs) 的两个暂停都是 `Task.CompletedTask` 时，三步都在这次调用里写完。
调用者 `await` 一个已完成的任务，不会再调度一次。

局部变量如果在 `await` 之后不再使用，编译器可以不把它放进状态机。
示例里的 `local` 在 `await` 之后还要加 2，所以它出现了，名字是 `<local>5__2`。
编号是编译器的临时编号。
断言只检查 `<>1__state` 和 `<>t__builder` 还在，不检查这个编号。

`async` 方法的公开外壳如果只是 `return` 一个已经在跑的任务，就没有自己的状态机。
这一章的 `SumAsync`、`CountAsync` 和 `MessagesAsync` 都是这样：检查参数，然后返回私有状态机方法的任务。
异常在检查处同步抛出，在私有方法里才进入任务。

## 常见错误

- 以为 `async` 会新开线程。没有 `await` 的话，它就在调用者的线程上跑完。有 `await` 时，后半段在完成通知到来的地方跑。
- 在 `await` 之后使用调用栈上的 `Span<T>`。状态机可能在另一段栈上恢复。跨等待的数据必须在堆上，或在等待前复制出去。
- 把参数检查写在 `async` 方法体里，又用同步的 `Assert.Throws` 去接。异常在任务里。
- 为了「看起来异步」给纯计算加上 `async` 和 `Task.Yield`。你制造了状态机和一次调度，计算本身没有变快。
- 在锁里 `await`。`lock` 不能跨 `await`。等待期间一直占着锁，池线程和别的请求都会堆在外面。

## 可运行的例子

示例打印 `machine=` 和 `fields=` 两行，并断言里面有 `<>1__state` 和 `<>t__builder`。
字段的完整名单来自 SDK 11.0.100 的这一次编译，下一次编译器可能给局部变量换一个编号。
顺序合同在 [`AsyncSequence`](../../../exercises/ch05/AsyncSequence.cs) 的测试里：先 `"start"`，再 `"middle"`，再 `"end"`。

## 检查点

1. `<>1__state` 记住的是什么？
2. 为什么 `local` 会变成状态机的字段？
3. `"start"` 为什么在 `RunAsync` 返回时就已经写进列表？
4. 参数检查为什么放在非 `async` 的外壳里？
5. `ConfigureAwait` 改变的是状态机的哪一部分行为？

<details>
<summary>答案</summary>

1. 下一次 `MoveNext` 该从哪一段继续。
2. 它在 `await` 之后还要读。栈帧可能已经消失，所以编译器把它放进状态机。
3. 第一个 `await` 之前的代码在调用时同步执行。暂停还没完成，方法已经返回，但这行已经跑过了。
4. 这样 `null` 会同步抛出。放进 `async` 方法里，异常被装进任务，调用者要 `await` 才看得到。
5. 它不改字段布局。它决定等待结束后把 `MoveNext` 送回同步上下文，还是留在线程池。

</details>
