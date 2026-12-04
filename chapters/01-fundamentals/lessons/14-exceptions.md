# 异常、筛选器、成本

异常表示这个方法没有完成你请求的事。
它不是另一种返回值。
能预期的失败用 `Try` 或返回值，例如地板除法和表达式求值器。
调用者违反契约（`null`、空标题、越界分数）用异常。
用异常驱动普通分支，调用方会用 `try` 包住循环，控制流和分配都会变差。

## 抛哪一种

- `ArgumentNullException`：参数是 `null`。`ParamName` 用 `nameof`。
- `ArgumentException`：参数不合法，但不是 `null`。它和 `ArgumentNullException` 是不同类型。测试用精确类型。
- `ArgumentOutOfRangeException`：数值不在约定区间。
- `FormatException`：文本的形状或日期不对。
- `DivideByZeroException`、`OverflowException`：运算自己抛的，求值器把它们收成 `false`，因为那份契约把溢出定义成失败而不是崩溃。
- `NotImplementedException`：还没写。它不是业务失败。

`ArgumentNullException` 继承 `ArgumentException`。
`Assert.Throws<ArgumentException>` 在 xUnit 里要的是精确类型，不会把子类算进去。
捕获父类型则会把 `null` 和空白混在一个 `catch` 里。
所以抛的时候就分开。

[`RequireText`](../../../exercises/ch01/Guards.cs) 把 `null` 和空白收成一个函数。
参数名本身也要检查，否则报错指向一个空名字。

## 筛选器在 finally 之前

```csharp
try
{
    try { throw new InvalidOperationException("needle"); }
    finally { log.Append("inner-finally;"); }
}
catch (InvalidOperationException ex) when (ex.Message.Contains("miss"))
{
}
catch (InvalidOperationException ex) when (ex.Message.Contains("needle"))
{
    log.Append("caught-outer;");
}
```

示例断言的顺序是：

```text
filter:miss;filter:needle;inner-finally;caught-outer;
```

两个筛选器都跑完，然后才是 `finally`，然后才进入匹配的 `catch`。
筛选器属于第一遍搜索：运行时还没有展开栈。
`finally` 属于第二遍，栈真正展开的时候。
所以筛选器看见的是 `finally` 清理之前的状态。
不要在筛选器里依赖 `finally` 已经把资源关掉，也不要在筛选器里做必须执行的清理。
筛选器返回 false 时，这个 `catch` 不算匹配，搜索继续。

## throw 和 rethrow

`throw;` 发出 `rethrow`（`FE 1A`），原来的抛出点还在。
`throw ex;` 再发一次 `throw`，栈从这一行重算，`Inner` 会消失。
CA2200 报后者。
示例关掉警告只是为了把差别跑出来，并且禁止内联，否则 Release 可能让两边都没有 `Inner`。
正常代码要翻译异常时，抛一个新的，把原来的当作 `InnerException`。

## 成本是分配，不是一个万能的微秒数

在 SDK 11.0.100 上，一次测量里，抛 `InvalidOperationException` 让当前线程的分配字节增加了，普通 `return` 没有。
示例锁住的是不等式，不锁住那个字节数。
字节数随异常类型、消息和栈深度变化。
机制是稳定的：异常对象要分配，栈跟踪要填。
返回一个 `bool` 不要这些。
所以解析器和求值器对「用户输入不合法」返回 `false`，而不是抛异常来表示普通失败。
`null` 仍然抛，因为那不是输入不合法，是调用错了。

不要捕获 `Exception` 然后吞掉。
空的 `catch` 是在删除证据。

## 检查点

1. 为什么空白标题不是 `ArgumentNullException`？
2. 筛选器相对 `finally` 谁先运行？
3. `throw ex` 丢掉的是什么？
4. 为什么表达式求值器对除以零返回 `false`，对 `null` 表达式抛异常？

<details>
<summary>答案</summary>

1. 调用者给了字符串，只是 Trim 之后没有内容。`null` 是没给。
2. 筛选器先运行。`finally` 在栈展开时运行。示例的日志顺序就是证据。
3. 原来的抛出点。IL 是重新 `throw`，不是 `rethrow`。
4. 除以零是表达式的值域问题，契约定义成失败。`null` 是调用者没有给出表达式。

</details>

练习：[Guards](../../../exercises/ch01/Guards.cs)、[ExpressionEvaluator](../../../exercises/ch01/ExpressionEvaluator.cs)。
## 求值器怎么用这两种失败

`TryEvaluate(null, out _)` 抛 `ArgumentNullException`。
`TryEvaluate("1/0", out value)` 返回 false，`value` 是 0。
除法指令会抛 `DivideByZeroException`。
求值器接住它，因为契约把「表达式没有 int 值」定义成 false。
它不接住 `ArgumentNullException`，因为那发生在解析开始之前。
筛选器的例子则说明：即使你接住异常，条件为假时搜索还会继续，并且 `finally` 比匹配的 `catch` 体更早。
日志顺序是证据，不是示意。
