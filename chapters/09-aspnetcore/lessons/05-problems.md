# 验证和 Problem Details

非法输入要变成一份机器能读的文档，而不是空的 500，也不是各写各的纯文本。
本章的媒体类型是 `application/problem+json`。
这是 RFC 9457 规定的问题文档。
ASP.NET Core 的 `Results.Problem` 填出来的 `type` 不是 `about:blank`，而是状态码在 RFC 9110 里的那一节。
空白标题的实测正文是：

```text
HTTP 400
Content-Type: application/problem+json

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"Invalid title","status":400,"detail":"Title is required.","traceId":"..."}
```

`title` 是我们写的「Invalid title」。
`detail` 是 `TitleRules` 的那句原因。
`status` 是 400。
`traceId` 每次请求不同，测试不锁它的具体值，只锁类型、标题、状态和 detail。
81 个字符、超过配置上限时，detail 是 `Title must be 1..80 characters.`
上限改成 4 时，`ships` 走同一条 400，`ship` 仍是 201。
换行标题的 detail 里有 `newline`。

## 规则先于存储

`TitleRules.Check` 先 `Trim`。
全空白是「Title is required.」，修剪后的标题是空字符串。
`  ship  ` 变成 `ship`，并且算成功。
中间的空格留下来。
长度按修剪后的字符数，不是按字节。
超过 `maxLength` 失败，等于上限成功。
`\n` 和字符串中间的 `\r` 失败。
两端的 `\r` 会被 `Trim` 当成空白去掉，所以「只在末尾有一个回车」不会以换行的名义失败。
想拒绝换行，要在修剪之后仍能看见那个字符。

`JournalStore.Add` 再查一次。
不合法就抛 `ArgumentException`，消息是同一句原因，参数名是 `title`。
抛之前不会占用 id。
HTTP 层在调用 `Add` 之前已经返回了 Problem，所以浏览器看到的是 400 文档，不是未处理异常。
gRPC 没有 Problem Details，它把这个异常收成 `InvalidArgument`，detail 仍是 `Title is required.`
两条传输共用规则，错误的信封不同。

标签的换行在存储里拒绝，空标签和纯空白变成空字符串。
这不是 Problem 文档的一部分：HTTP 的创建路径在进存储之前只把标题送去 `TitleRules`。
标签的换行会从存储冒泡。
创建路径把已经检查过的标题传进去，标签再由 `CleanTag` 看。
测试直接打存储，确认换行标签抛 `ArgumentException`。

## 不要用异常当控制流的唯一信封

未登录是 401，正文空，头是 `WWW-Authenticate: Bearer`。
那不是 Problem 文档。
挑战发生在授权中间件，还没有进入我们的 `Results.Problem`。
缺条目和别人的条目是 404，正文也是空的。
只有「这个人可以改，但标题本身不合法」才是 400 的问题文档。
三种状态不要挤成同一种 JSON，否则客户端分不清该改标题、该登录，还是该换一个 id。

`AddProblemDetails` 和 `UseExceptionHandler` 在管道的最前面。
它们接住没有被端点转成结果的异常。
验证失败不要靠抛到这里再格式化。
端点已经知道原因，直接 `Results.Problem`。
没被接住的异常才走异常处理，避免每个 `ArgumentException` 都变成 500。

## 存储抛出的是同一句原因

HTTP 在进存储之前就返回了 Problem，所以客户端看不到异常类型。
直接调用 `JournalStore.Add` 时，空白标题抛 `ArgumentException`，消息以 `Title is required.` 开头，后面还有参数名 `title`。
id `1` 不会被占用，`Find("1")` 仍是 null。
改标题时存储再查一次。
已经存在的 `ship` 如果 `TryRetitle` 收到空白，抛异常，条目仍是 `ship`。
gRPC 把 `ArgumentException` 和 `FormatException` 都收成 `InvalidArgument`。
`day` 写成 `tomorrow` 时没有 Problem 文档，状态细节来自解析失败。
信封不同，`TitleRules` 和日期解析没有各写一套给 HTTP 专用的字符串。
81 个字符在默认上限下的 detail 含 `1..80`。
上限为 4 时，`ships` 失败而 `ship` 成功，说明数字来自绑定，不是写死的 80。
问题文档里的 `traceId` 形如 `0HNQO2D8VU7O7:00000001`，每次不同。
测试用 `Contains` 锁 `title`、`status`、`detail` 和那个 RFC 9110 的 URL。
等于整份 JSON 会把跟踪 id 变成易碎的断言。

## 常见错误

- 返回纯文本 `bad title`，客户端只能做字符串包含。
- 把 `traceId` 写进断言。它随请求变。
- 在 HTTP 和 gRPC 各写一套长度和换行规则。
- 先 `Add` 再 catch，用异常的参数名拼 HTTP 正文。规则函数已经返回了 `TitleCheck`。
- 401 也包成 Problem，把 `WWW-Authenticate` 弄丢。浏览器和令牌客户端靠那个头。

## 练习

`TitleRules.Check` 和 `TitleCheck` 在 `exercises/ch09/Rules.cs`。
练习的方法体只有抛出。
`JournalStore.Add` 和 `TryRetitle` 在解答里再调用 `Check`，所以存储测试和 HTTP 测试看到同一句 `Title is required.`
gRPC 的 `JournalBridgeService.Add` 捕获 `ArgumentException`。
三条调用链都要在你改规则时一起保持这句话，而不是各返回一种拼写。
`TitleCheck` 是 readonly record struct，字段是 `Ok`、`Title`、`Error`。
失败时 `Title` 可能仍带着修剪后的原文，例如超长的那一串，方便调用方打日志。
HTTP 只把 `Error` 放进 `detail`，不把整段标题回显进 `title` 字段。
`title` 固定是 `Invalid title`。

## 可运行的例子

示例里的 401 正文是空的，那是挑战，不是问题文档。
400 的 JSON 在 `HttpTests.A_blank_title_is_a_problem_document` 和 `CaseTests.The_problem_type_points_at_the_status_code_section`。

## 检查点

1. 问题文档的媒体类型是什么？
2. `type` 字段实际指向哪一份 RFC 的哪一节？
3. 空白标题的 `detail` 是哪一句？
4. 为什么 401 不是同一份 JSON？
5. gRPC 怎样表达同一条标题规则？

<details>
<summary>答案</summary>

1. `application/problem+json`。
2. `https://tools.ietf.org/html/rfc9110#section-15.5.1`，400 的状态码说明。
3. `Title is required.`
4. 授权中间件的挑战要带 `WWW-Authenticate: Bearer`，正文是空的。
5. `RpcException`，状态 `InvalidArgument`，detail 仍是那句原因。

</details>
