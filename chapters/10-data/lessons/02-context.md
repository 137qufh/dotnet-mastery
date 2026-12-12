# DbContext 的寿命和池

`JournalContext` 是一次工作单元，也是标识映射。它记住这次加载过的实体，`SaveChanges` 比较这些快照和当前值，决定发哪些 `INSERT` 和 `UPDATE`。用完就释放。下一次操作再开一个。

不要把它做成单例。一个上下文不是线程安全的，也没有「请求结束就清空」的边界。两个请求共用一个上下文时，一个请求的未保存修改会混进另一个请求的 `SaveChanges`。测试用两个 `JournalDatabase.Create` 打开同一条连接字符串，两个实例不是同一个对象。这是默认的、不池化的用法。

池是另一回事。`AddDbContextPool` 在作用域结束、上下文被释放之后，把那个对象放回池里。下一个作用域可能拿到同一个实例。`ContextPoolDemo.ObserveReuse` 在这一章的内存库上测到：

- `SameInstance` 是 true。
- 释放前，跟踪器里有 2 个条目：日志本身，加上拥有的 `JournalOrigin`。复杂类型 `EntryTone` 不算单独的条目。
- 再次租出时，跟踪器是 0。上一轮 `Title = "pooled"` 没有留下来。

所以池化安全的前提是释放时状态被清掉。你仍然不能在释放之后继续用那个引用，也不能把池里的上下文存在单例字段里跨请求持有。持有的是已经还给池的对象，下一个请求会把它当空白上下文再用。

打开方式是一条连接字符串，外加一个一直开着的 `SqliteConnection`。内存库 `mode=memory&cache=shared` 在最后一个连接关掉时消失。测试和示例都先 `Open`，再 `Create`，最后一起释放。文件库没有这个要求，但连接池会把文件句柄留着。隔离那一课在删除临时文件之前调用 `SqliteConnection.ClearAllPools()`，否则 Windows 上文件还被占着。

`EnsureCreated` 按当前模型建表，不写 `__EFMigrationsHistory`。`Migrate` 才走迁移。这一课只区分「上下文什么时候创建和销毁」。迁移的差别在后面。

## 一次打开要握住什么

内存连接字符串的形状是 `file:journal-` 加一段十六进制，再加 `?mode=memory&cache=shared`。
`JournalDatabase.Open` 在前面加上 `Data Source=` 并 `Open`。
`Create` 用同一段字符串再 `UseSqlite`。
两个上下文因此看见同一张表。
`Memory_sources_differ` 只断言两次 `MemorySource()` 不相等，避免测试共用一个名字时互相清空。

池的观察要先有一行。
`ObserveReuse` 在作用域里 `First()`，把标题改成 `pooled`，数跟踪器，然后让作用域释放。
下一个作用域再解析。
如果库是空的，`First()` 会抛。
这不是池的失败，是调用顺序。
测试先 `SaveChanges`，再把连接字符串上的 `Data Source=` 去掉，把剩下的源交给 `ObserveReuse`。
`Create` 会再补上前缀。
多写一次前缀，池会打开另一个空库。

不传 `CommandCounter` 的 `Create` 一样能保存。
计数器是拦截器，不是上下文能工作的条件。
加载那一课才需要它。
这里的寿命测试只比较引用和跟踪器。

上下文可以是 `sealed`。
`AddDbContextPool<JournalContext>` 不要求你留一个可继承的子类。
选项在池创建时绑定到 SQLite。
换连接字符串就要换一个服务提供者，不要在一个池里混两个文件。

释放顺序是先上下文，再那条握住内存库的连接。
反过来说，先关连接，上下文上的下一次查询会发现库没了。
文件库没有这个问题，但连接池仍会占着文件。
隔离课在 `finally` 里 `ClearAllPools`，然后删 `.db`、`-wal` 和 `-shm`。
不清理的话，下一次测试的同名文件会撞上锁，错误 5，`database is locked`。

## 作用域和池各自保证什么

一个 HTTP 请求一个作用域，是第 9 章的宿主已经有的边界。
这一章不把上下文塞进那个宿主，避免两章的测试互相启动 Kestrel。
寿命的合同在 `ServiceProvider` 上测：作用域结束，实例回到池，跟踪器是 0。
请求管道以后只要按作用域解析 `JournalContext`，就是这同一个合同。

池的大小默认大于 1。
测试能复用到同一个实例，是因为第一个已经归还，池里有这个空闲对象。
如果第一个作用域还没释放就开第二个，你会得到另一个实例，跟踪器也是空的，但 `SameInstance` 是 false。
`ObserveReuse` 用 `using` 把第一个作用域先结束，再开第二个。
少了这个顺序，测试会误报池没生效。

归还时清空的是跟踪器和本地状态，不是数据库。
`pooled` 这个标题没有 `SaveChanges`，所以库里的标题仍是保存过的那一个。
池不是事务。
它不回滚，也不提交。
未保存的修改随着清空消失，这是丢改动，不是回滚到保存点。

单例里如果缓存了 `JournalContext`，下一次请求拿到的可能是别的请求已经在用的对象，也可能是已经释放的对象。
释放后再用，抛 `ObjectDisposedException`。
正在用时交叉 `SaveChanges`，会把别人的 `Added` 一起写出去。
两种都比「偶尔跟踪器不是 0」更难查。
所以字段里只留连接字符串或工厂，不留上下文。

## 练习

`JournalDatabase.Open` 和 `Create` 在练习里抛出。
`ContextPoolDemo.ObserveReuse` 也是。
解答里池的观察先建表、插入，再在两个作用域之间比较引用。
你要保持的是：归还之后跟踪器为 0，并且在这个单线程顺序下实例被复用。
不要为了让 `SameInstance` 变 true 而去 `Thread.Sleep`。
池是同步归还的。

`JournalContext` 的构造函数在练习里抛出，所以练习模式跑不起来是预期的。
不要把构造函数写成空的还去调用 `base`。
空体不是桩。
桩是且只是 `throw new NotImplementedException();`。

## 常见错误

- 在单例服务里保存 `JournalContext`。池化之后这个字段还会指向一个已经还给别人的实例。
- 以为池返回的是全新对象。同一实例会被复用，只是跟踪器被清空。
- 内存库没人保持连接就 `Create`。库是空的，或者刚建的表已经没了。
- 把 `EnsureCreated` 当成迁移。历史表不会出现。

## 可运行的例子

`DataDemo` 用 `JournalDatabase.Open` 握住内存库，再 `Create` 出带命令计数器的上下文。示例结束时连接和上下文都释放。池的复用数字在 `TrackingTests.A_pooled_context_is_reused_with_an_empty_tracker`，不在示例进程里，因为示例不需要第二个作用域。

## 检查点

1. 不池化时，两次 `Create` 是不是同一个实例？
2. 池在释放之后，跟踪器里还有几条？
3. 释放前的 2 条分别是什么？
4. 内存库为什么要留一个打开的连接？
5. `EnsureCreated` 会不会写入迁移历史？

<details>
<summary>答案</summary>

1. 不是。
2. 0。
3. `JournalEntry` 和它拥有的 `JournalOrigin`。`EntryTone` 不是单独的条目。
4. `cache=shared` 的内存库随最后一个连接关闭而消失。
5. 不会。`HasHistory` 在只调用 `EnsureCreated` 的库上是 false。

</details>
