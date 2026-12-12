# 变更跟踪

同一个上下文里，两次按主键读取同一行，得到的是同一个对象。`ReferenceEquals` 是 true，状态是 `Unchanged`。这是标识映射。改 `Title` 之后状态变成 `Modified`。`SaveChanges` 只更新变了的列，并把 `Version` 加一。这件加一发生在上下文里，不是数据库的触发器。SQLite 没有 SQL Server 那种自动的 `rowversion`。

`AsNoTracking` 每次都是新对象，状态是 `Detached`。跟踪中的标题已经改成 `shipped`、还没保存时，不跟踪的查询读到的仍是库里的 `ship`。两件不跟踪的结果彼此也不是同一引用。报表如果不会把实体送回 `SaveChanges`，就用这条路径，避免快照占着内存，也避免稍后误保存。

`Add` 之后、保存之前是 `Added`。保存成功后是 `Unchanged`，`EntryId` 已经被 `RETURNING` 填上。

编译查询也会走这张映射。上下文里已经有一篇被改成 `local`、尚未保存的日志时，`FindCompiled` 返回的是那一个实例，标题是 `local`，不是库里的 `ship`。编译只省掉重复翻译，不绕过跟踪器。要用库里的值，先 `Reload`，或者换一个没有跟踪过这行的上下文。

`ExecuteUpdate` 不经过跟踪器。内存里的 `Tag` 仍是 `work`，状态仍是 `Unchanged`，库里的标签已经是 `later`。`Reload` 之后内存才跟上。版本号仍是 0，因为加一写在 `SaveChanges` 里，批量更新不调用它。并发那一课的令牌因此不会被这种语句推进。两套写法不要混在同一行上还假设版本已经变了。

## 一次修改的状态

从 `Add` 到合并，状态只经过这几步。
`EntryFactory.Create` 得到的对象还没进上下文，谈不上状态。
`Entries.Add` 之后是 `Added`，键仍是哨兵 0。
`SaveChanges` 发出 `INSERT ... RETURNING "Id"`，状态变成 `Unchanged`，`Id.Value` 是 1，`Version` 仍是 0。
插入不是修改，`BumpVersions` 只看 `Modified`。
新行的版本从 0 开始，这是对的。

把标题改成 `one` 再保存，状态在赋值时已经是 `Modified`，保存后回到 `Unchanged`，版本是 1。
再改成 `two` 并保存，版本是 2。
两次都走 `SaveChanges`。
中间没有 `ExecuteUpdate`。
如果在版本 0 时批量改标签，版本保持 0，随后这次 `SaveChanges` 仍从 0 起算。
两条路径的版本不要加在一起心算。

标识映射只在一个上下文里成立。
另一个 `Create` 读到的是新实例，标题是已提交的 `ship`。
你在第一个上下文里改成还没保存的 `local`，第二个上下文看不见。
编译查询如果打在第一个上下文上，返回的就是那个 `local` 实例，`ReferenceEquals` 为真。
打在第二个上下文上，返回库里的 `ship`。
「编译查询读的是库」只在这行还没被这个上下文跟踪时成立。

`AsNoTracking` 即使 `Include` 了标签，根和标签都是 `Detached`。
标签的名字仍是 `work`，因为值已经填进对象，只是没有快照。
把这个图再 `Add` 回去，上下文会把它当新行，而不是更新。
更新必须从跟踪中的实例走，或者先 `Attach` 并标明哪些属性改过。
这一章的写入测试不走附着，避免和「查询结果可以直接存」混在一起。

## 快照里有什么

`Unchanged` 时，当前值和原始值相同。
改标题之后，当前值是新的，原始值仍是读到的那个。
并发令牌的 `WHERE` 用原始值。
`SET` 用当前值。
`Reload` 把两者都换成库里的值。
不 `Reload` 就再保存，原始版本仍是旧的，更新还是 0 行。

`Detach` 会丢掉快照。
对象还在，上下文不认它。
再次查询会得到另一个实例。
这一章没有把 `Detach` 当成更新手段。
需要库里的新值时用 `Reload` 或新上下文。

拥有的 `JournalOrigin` 跟着根一起跟踪。
改 `Origin.Source` 也会把根标成 `Modified`，因为拥有类型没有自己的一行身份。
保存时 `UPDATE` 会带上 `Origin_Source`。
复杂类型的 `Tone.Name` 也在同一行里，改它同样是根的修改。
池计数把拥有类型单独数成一条，是跟踪器的内部条目，不是第二张表。
`ExecuteUpdate` 如果只 `SetProperty` 了 `Tag`，来源和语气都不会变，跟踪器里的来源也不会变。

`AsNoTracking` 连快照都不建。
两次调用两个对象，改其中一个不影响另一个，也影响不了下一次 `SaveChanges`，除非你再把它加回去。
报表用这条路径。
要改的路径不用。

## 练习

状态断言看的是 `EntityState`，不是字符串。
`Added`、`Unchanged`、`Modified`、`Detached` 各有一条测试。
编译查询和跟踪器的交互在 `The_compiled_query_returns_the_tracked_instance`。
你如果在编译查询前 `AsNoTracking`，引用就不会相同，那条测试会失败。
这条编译查询本身不带 `AsNoTracking`。

批量更新之后不要在同一条测试里既要求内存标签变了，又要求版本仍是 0。
内存标签不变，库里的标签变了，版本在新上下文里是 0。
三句话是三件测法。

## 常见错误

- 不跟踪的结果拿去 `SaveChanges`。它是 `Detached`，上下文不认为你改过它。
- 以为编译查询总是读到已提交的行。跟踪器里有旧实例时，返回的是旧实例。
- `ExecuteUpdate` 之后读内存里的属性做断言。那是更新前的值。
- 在批量更新之后期待 `Version` 增加。没有经过 `SaveChanges`。

`ChangeTracker.Entries()` 的计数含拥有类型。
一篇已跟踪的日志在池释放前是 2，不是 1。
`AsNoTracking` 之后再数，新增的对象不在里面。
原来跟踪的那篇还在，直到你 `Clear` 或释放上下文。
测试在比较不跟踪的副本之前，没有把跟踪器清空，所以 `shipped` 和 `ship` 能同时存在。

## 可运行的例子

跟踪和批量更新的对照在测试里，不在 `DataDemo` 的标准输出里。示例把并发冲突打出来，那是跟踪器拿着旧版本去更新的结果，机制在并发那一课。

## 检查点

1. 同一上下文两次读取，为什么是同一个对象？
2. 不跟踪的查询在本地已改标题时读到什么？
3. `Added` 什么时候变成 `Unchanged`？
4. 编译查询为什么会返回 `local`？
5. 批量更新之后，内存里的标签和版本各是什么？

<details>
<summary>答案</summary>

1. 标识映射按主键复用已经跟踪的实例。
2. 库里的 `ship`。对象是 `Detached`。
3. `SaveChanges` 成功，并且数据库把编号写回之后。
4. 这行已经在跟踪器里，编译查询把那个实例交出来。
5. 标签仍是更新前的 `work`，版本仍是 0。`Reload` 之后标签才是 `later`。

</details>
