# 异常

异常表示「这个方法没有完成你请求的事」。它不是另一种返回值。用异常来表示分支里的正常情况（例如解析器试三个格式），调用方会用 `try` 包住循环，成本和控制流都会变差。能预期的失败用返回值或 `Try` 方法，例如地板除法。调用者违反了契约（`null`、空标题、越界分数）用异常。

## 抛什么

- `ArgumentNullException`：参数是 `null`。`ParamName` 用 `nameof`。
- `ArgumentException`：参数不合法，但不是 `null`。它和 `ArgumentNullException` 是不同的类型。测试用精确类型，抛成父类或子类都不算对。
- `ArgumentOutOfRangeException`：数值不在约定区间。
- `FormatException`：文本的形状或日期不对。
- `DivideByZeroException`、`OverflowException`：整数运算自己抛的，不要包一层。
- `NotImplementedException`：还没写。它不是业务失败。练习桩用它，做完就不要留。

`ArgumentNullException` 继承 `ArgumentException`。捕获父类型会把 `null` 和「空白字符串」混在一个 `catch` 里。调用方如果只想处理空白，会误处理 `null`。所以抛的时候就分开。

[`RequireText`](../../../exercises/ch01/Guards.cs) 把这些收成一个小函数：`null` 用调用者给的参数名去抛 `ArgumentNullException`，空白抛 `ArgumentException`，成功返回 Trim 之后的文本。参数名本身也要检查，否则报错会指向一个空名字。

## catch、throw、finally

`catch (InvalidOperationException ex)` 只接这一种（以及它的子类，如果运行时抛出子类）。顺序是从上到下，更具体的写在前面。

`throw;` 重新抛出刚才接到的那个异常，栈上仍能看到原来的抛出点。`throw ex;` 把当前行当成新的抛出点，原来的帧会从 `StackTrace` 里消失。分析器 **CA2200** 会报后者。示例为了把差别跑出来，在那一行关掉了这条警告，并且给两个方法加上 `NoInlining`，免得 Release 把方法内联掉之后两边都看不见 `Inner`。正常代码不要关 CA2200。你想翻译异常时，抛一个新的异常并把原来的当作 `InnerException`，而不是 `throw ex`。

`finally` 在 `return` 把值交给调用者之前运行。示例里的顺序是先记下 `try;`，再在 `finally` 里记下 `finally;`，调用者拿到的仍是 `return` 的 1。用 `finally` 做清理，不要在里面再 `return` 去盖住原来的结果。那个行为难读，也容易在维护时改错。

不要捕获 `Exception` 然后吞掉。日志加重新抛出，或者不捕获，让它走到进程的未处理异常。空的 `catch` 是在删除证据。
