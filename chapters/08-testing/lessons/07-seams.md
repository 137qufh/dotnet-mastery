# 时间、随机和 IO 接缝

会变的东西从参数进来：时钟、随机数、存储。
测试给一份假的。
产品代码不调用 `DateTime.UtcNow`、`new Random()` 或 `File.ReadAllText`。

## 时钟

`DueGate` 保存构造时传入的 `TimeProvider`。
`IsDue` 比较 `GetUtcNow()` 和截止时刻。
截止时刻本身算已到期。

`FakeTimeProvider` 来自 `Microsoft.Extensions.TimeProvider.Testing` 11.0.1。
起点放在 `2026-12-05T09:00:00Z`，截止是 10:00，`IsDue` 为 false。
`Advance(2 小时)` 之后为 true。
`Advance(TimeSpan.Zero)` 不会让下一分钟变成已到期。
比截止早一个 tick，仍是 false。

没有 `Thread.Sleep`。
等待的是你把时钟拨到哪，不是墙钟。

## 两种假时钟

示例里的 `FixedTime` 继承 `TimeProvider`，只重写 `GetUtcNow`，返回构造时的那个 `DateTimeOffset`。
它不会走动。
`TestDemo` 把它钉在 `2026-12-05T12:00:00Z`，所以 11:00 已到期，13:00 还在等，打印 `due=True waiting=False`。
`FakeTimeProvider` 多一个 `Advance`。
「先不到期，拨两小时后再到期」用它。
`DueGate` 只看基类。
产品如果改去读 `GetLocalNow`，只重写 `GetUtcNow` 的假时钟就不再控制那条路径。
现在的 `IsDue` 不读本地时间。

## 随机

`Dice.Roll(random, sides)` 调用 `random.Next(1, sides + 1)`。
`sides < 1` 抛 `ArgumentOutOfRangeException`。
`new Random(1)` 两次，各掷两下，都是 `2` 然后 `1`：

```text
roll=2,1
```

同一个种子再构造一个 `Random`，序列相同。
测试锁的是「同一种子得到同一序列」和「结果落在 1 到 6」。
不锁「种子 1 在下一个运行时必须仍是 2」。
`Random` 的算法可以在运行时里改。
这次 SDK 上种子 1 的前两下就是 2 和 1，示例把这个事实打印出来，断言的是重放相等。

## 存储

`ITextStore` 只有 `Read` 和 `Write`。
`MemoryTextStore` 用序数字典。
`A` 和 `a` 是两个名字。
`NoteFile.Save` 把文本 Trim 后写入，并返回写入的字符串。
空白名字抛 `ArgumentException`。
读一个没有的名字得到 null，不是空字符串。

`System.IO.Abstractions` 是另一条路：它把整个 `System.IO` 表面包成接口。
你能替换 `File`、`Directory`、`Path`。
代价是测试依赖那套大接口，生产代码也得从那些接口走进来。
本章的笔记只读写一段文本，两个方法就够。
要模拟目录遍历或文件锁时，再考虑那个库，而不是先把它加进每个项目。

## 常见错误

- 在产品里 `DateTime.UtcNow`，测试里 `Thread.Sleep` 等到它过期。
- 断言 `Random` 某一种子的具体点数，把它当成跨运行时的合同。
- 用真文件系统的临时目录做单元测试，再忘了删。内存存储没有这个残留。
- 把 `System.IO.Abstractions` 加进来，只为了写一个字符串。
- 假时钟不调用 `Advance`，却断言时间过去了。

## 可运行的例子

`TestDemo` 打印：

```text
roll=2,1
due=True waiting=False
```

`due=True` 是固定时钟已过 11:00，`waiting=False` 是同一时钟还没到 13:00。
假时钟的拨动在 `ClockTests`。

## 检查点

1. `DueGate` 为什么接收 `TimeProvider` 而不是直接读 UTC？
2. 截止时刻本身算不算已到期？
3. 种子测试锁的是哪一句，而不是具体的 2 和 1？
4. `MemoryTextStore` 对 `A` 和 `a` 怎样？
5. 什么时候才值得用一整套 `System.IO` 抽象？

<details>
<summary>答案</summary>

1. 测试要拨动时间。墙钟不能在断言前跳两小时。
2. 算。`GetUtcNow() >= due`。
3. 同一个种子的两次序列相等，并且每一下都在 1 到面数之间。
4. 序数比较，它们是两个键。
5. 你真的要模拟目录、锁或路径规则时。一段文本用两个方法就够。

</details>
