# 不稳定的测试

不稳定是同一份二进制，有时绿有时红。
失败跟着调度走，不跟着断言的合同走。
这个仓库里已经有两件，都出在示例自检，而不是「某个测试写得不严格」。

## 已经完成的任务被 ConfigureAwait(false) 留在原地

第 5 章的上下文示例要看到 `configure-false=none`。
Ubuntu 的 CI 却打印 `configure-false=ui`。
`CaptureAsync` 把完成 `TaskCompletionSource` 的工作排进线程池，然后才 `await`。
池线程有时在 `await` 注册之前就把任务完成了。
对一个已经完成的任务，`ConfigureAwait(false)` 不会换线程，延续在当前同步上下文里同步往下走。
Windows 上那次任务还没完成，所以看起来像对的。
修法是先登记等待，再由另一个线程完成任务。
课文里的那句就是这个坑，不需要再复述机制以外的故事：失败取决于完成和 `await` 谁先发生。

## 还没失败的任务被提前收集

未观察任务的示例要在终结时看到 `AggregateException`。
Ubuntu 打印 `unobserved-type=none`。
`Task.Run` 还排在池里时就 `GC.Collect`，任务仍被池根着，终结器不跑。
Windows 上任务碰巧已经失败并且没有别的根，事件就出现了。
修法是在一个不会内联的方法里等到 `IsFaulted`。
读 `IsFaulted` 不触碰 `Exception`，所以失败仍算未观察。
方法返回后唯一的局部根消失，再收集。
这里的不稳定同样是根还在不在，不是断言把 `AggregateException` 写成了别的类型。

## 怎么避免把这种东西写进套件

不要用 `Thread.Sleep` 等一个竞态「大概结束了」。
睡得短，快的机器绿、慢的机器红。
睡得长，套件变慢，仍然有一次会不够。

共享的可变静态，加上测试类并行，是同一种病。
集合夹具如果只读，顺序无关。
如果每个测试都往同一个列表里加元素再断言长度，长度取决于谁已经跑完。

修不稳定测试时，先找谁和谁在赛跑，或者谁还握着根。
把那份顺序写进代码。
放宽断言，例如「有时是 ui 有时是 none 都算对」，会把真的回归藏起来。

## 怎么读那两次 CI

两次都是同一提交，Ubuntu 红、Windows 绿。
打印出来的记号不同，断言没有放宽。

上下文那次，期望是 `configure-false=none`。
Ubuntu 打出 `configure-false=ui`。
代码在 `chapters/05-async-concurrency/examples/AsyncDemo/Program.cs`，合同在 `ContextFlow.AfterYieldAsync`。
先问的是：完成发生在 `await` 登记之前，还是之后。
现行修法是先登记等待，再让另一个线程完成任务。

未观察那次，期望是 `unobserved-type=AggregateException`。
Ubuntu 打出 `unobserved-type=none`。
先问的是：收集发生时，任务是不是已经失败，以及池是不是还握着它。
现行修法在一个不会内联的方法里等到 `IsFaulted`，方法返回后再收集。
读的是 `IsFaulted`，不是 `Exception`。

两处的期望字符串都还在。
没有改成「ui 或 none 都可以」。

## Windows 上的两件环境失败

同一提交也可以一边绿一边红，而两边都没有在赛跑。
第 8 章第一次上 CI 时，Ubuntu 全绿，`windows-latest` 红了三条。都不是计时。

快照两条是 `VerifiedLineEndingException`：验证文件里有 `\r`。
Git 在 Windows 上按 `*.txt text` 把 `*.verified.txt` 检出成 CRLF。
正文和 Ubuntu 相同。
修法写在 `.gitattributes`：`*.verified.txt` 和 `*.received.*` 都是 `text eol=lf`。
不打开 Verify 的换行容忍。容忍会让错误的检出也变绿。细节在 [快照](06-snapshots.md)。

容器那条是 `DockerImageNotFoundException`，响应 `No such image: alpine:3.20`。
日志里先连上 `npipe://./pipe/docker_engine`，操作系统是 Windows Server，然后 `no matching manifest for windows(10.0.26100)/amd64`。
`docker info` 的退出码是 0，所以「Docker 在不在」挡不住它。
要问的是守护进程的 `OSType` 是不是 `linux`。
不是就跳过，并在原因里写上实际的值。细节在 [集成测试](08-integration.md)。

这三处和上面两件竞态的共同点是：同一提交，两台机器结果不同。
不同点是，这里没有谁和谁在赛跑。
一边是检出规则，一边是容器的操作系统。
放宽断言解决不了它们。

## 常见错误

- 用睡眠把失败率压低，然后说测试稳定了。
- 在已经完成的任务上断言 `ConfigureAwait(false)` 换了线程。
- 在任务还被线程池引用时就断言终结器跑过了。
- 并行测试共享一个可变列表，再断言精确个数。
- 把环境差异写成失败，或用更宽的断言把它盖住。CRLF 用 `eol=lf`。Windows 容器用 `OSType` 跳过。

## 可运行的例子

这两件的现行代码在第 5 章的 `AsyncDemo` 和 `ContextFlow`。
本章不再复制那个竞态。
`ClockTests` 用 `FakeTimeProvider.Advance` 代替睡眠。
`ContainerTests` 在没有 Docker 时跳过。

## 检查点

1. `configure-false=ui` 是在什么顺序下出现的？
2. 为什么等到 `IsFaulted` 不会把异常变成已观察？
3. `Thread.Sleep` 为什么不能当同步手段？
4. 共享列表加并行，断言会跟着什么变？
5. 没有 Docker 时，容器测试应该怎样结束？

<details>
<summary>答案</summary>

1. 任务在 `await` 登记之前就已经完成，延续留在当前上下文。
2. 读 `IsFaulted` 不访问 `Exception`。观察发生在读取异常或等待任务时。
3. 它只是碰运气的延迟。机器一变，间隔就不够或浪费。
4. 跟着哪些测试已经写过列表。顺序不是合同。
5. 跳过，套件仍然通过。Docker 在而回声错误时才失败。

</details>
