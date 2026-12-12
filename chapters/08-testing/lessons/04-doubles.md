# 手写替身和 NSubstitute

替身代替你拥有的边界：通知、文件、时钟。
它不代替值对象。
`Interval` 没有接口。
测试直接构造它。
`INotifier` 是边界。
这一节用同一个 `Publisher.Publish` 看两种替身。

## 手写的记录器

`RecordingNotifier` 把 `Notify` 收到的字符串放进列表。

```csharp
var notifier = new RecordingNotifier();
int sent = Publisher.Publish(notifier, "  hello  ");
```

`sent` 是 1，列表是 `["hello"]`。
空白消息得到 0，列表仍空。
假对象就是普通的类。
它能在断言里被枚举、被比较。
没有新的 API 要学。
缺点是每个边界都要写一个小类，交互一多，列表就不够用。

## NSubstitute 6.2.0

同一调用：

```csharp
INotifier notifier = Substitute.For<INotifier>();
int sent = Publisher.Publish(notifier, "  hello  ");
notifier.Received(1).Notify("hello");
```

`Received(1)` 检查调用次数和参数。
`DidNotReceive().Notify(Arg.Any<string>())` 检查空白路径没有调用。
`Received.InOrder` 能看两次 `Publish` 的先后。
这些是 NSubstitute 6.2.0 在这个测试项目里实际通过的写法。

Moq 走另一条路：`Mock<INotifier>`，用表达式树写 `Setup` 和 `Verify`。
它能设置返回值、抛异常、严格模式（没 Setup 的调用即失败）。
表达式树让重构时重命名能跟着编译器走，也让测试读起来像配置而不是对象。
NSubstitute 读起来像对真对象说话，返回值用 `Returns`。
两者都容易测成「方法被调用了」，而忘了产品的返回值。
上面的测试因此先断言 `sent`，再看调用。
只写 `Received` 时，`Publish` 可以通知正确、却返回 0，测试仍然绿。

手写假对象适合你要检查一串结果、或者边界很小的时候。
库适合交互多、你不想维护第十个列表类的时候。
值对象、纯函数、区间合并，两边都不该上替身。

## 顺序也是调用的一部分

两次 `Publish`，先 `"a"` 再 `"b"`，NSubstitute 这样看：

```csharp
Received.InOrder(() =>
{
    notifier.Notify("a");
    notifier.Notify("b");
});
```

`Received(1)` 只数次数和参数。
两次都是 `"a"` 时它仍然满足「收到过 a、收到过 b」如果各有一次，但顺序反了它看不出来。
`InOrder` 把委托里的调用当成必须按这个次序发生。
手写列表用下标做同一件事：`Messages` 是 `["a", "b"]`。
列表在顺序上更直接，`InOrder` 在你已经用替身库时少写一个类。
空白路径用的是 `DidNotReceive().Notify(Arg.Any<string>())`。
`Arg.Any<string>()` 表示任意字符串都不该出现。
写成 `DidNotReceive().Notify("hello")` 会放过一次 `" "` 或别的文本。

## 只验证调用，重构也救不了

`NoteFile.Save` 的合同是：写入修剪后的正文，并把这段正文返回。
下面这种替身只问「写过没有」：

```csharp
ITextStore store = Substitute.For<ITextStore>();
NoteFile.Save(store, "note", "  body  ");
store.Received().Write("note", Arg.Any<string>());
```

`Arg.Any<string>()` 让 `"  body  "` 和 `"body"` 都算通过。
返回值没有断言。
实现可以写出未修剪的文本、返回空字符串，测试仍绿。
这就是替身用过了：它锁的是「有一次调用」，不是笔记里留下了什么。

套件里的写法换成 `MemoryTextStore`：

```csharp
var store = new MemoryTextStore();
string stored = NoteFile.Save(store, "note", "  body  ");
Assert.Equal("body", stored);
Assert.Equal("body", store.Read("note"));
```

返回值和读回是同一份正文。
未修剪的写入会让 `Read` 对不上。
NSubstitute 仍然适合「这次不该调用」和「两次调用的顺序」。
一旦你要看写进去的值，列表或内存存储比 `Arg.Any` 清楚。

## 常见错误

- 给 `Interval` 或 `Grade` 做接口，只为了能 `Substitute.For`。
- 只 `Verify` 调用，不断言返回值。
- 严格 mock 把「多了一次日志调用」当成产品失败。
- 假对象里再写一套业务规则。它应该记录或返回你给的值。
- 在替身里 `Thread.Sleep` 模拟延迟。时钟用 `TimeProvider`，见后面的接缝。

## 可运行的例子

`DoubleTests` 和 `DrillTests` 里的 `NSubstitute_records_two_publishes_in_order` 就是上面的调用。
命令：

```bash
dotnet test --project chapters/08-testing/tests/Ch08.Tests.csproj -c Release -p:CourseMode=Solution --filter FullyQualifiedName~DoubleTests
```

## 检查点

1. 为什么 `Publisher` 的测试先看返回值？
2. 手写假对象保存了什么？
3. `Received(1).Notify("hello")` 在检查什么？
4. Moq 和 NSubstitute 的表面差别是什么？
5. 什么类型不该做替身？

<details>
<summary>答案</summary>

1. 只检查调用时，返回值可以是错的。
2. 每次 `Notify` 的字符串，按调用顺序。
3. `Notify` 被调用了一次，参数是去掉两端空白的 `hello`。
4. Moq 用表达式树写 Setup/Verify。NSubstitute 让替身看起来像被调用的对象。
5. 值对象和纯函数。替身用于你拥有的边界。

</details>
