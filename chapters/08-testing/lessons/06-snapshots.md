# 快照和清洗

快照把一大段文本存成文件，下次运行再比。
它适合报表这种「人要看整页」的输出。
它不适合会随时钟或文化变化的片段，除非那些片段先被换成固定记号。

## 两份已经接受的文本

`JournalText.Render(2026-12-05, ["alpha", "beta"])` 的验证文件是：

```text
day=2026-12-05
- alpha
- beta
```

文件名是 `SnapshotTests.A_journal_day_matches_the_verified_text.verified.txt`，放在测试目录旁边。
第一次运行没有这份文件时，Verify 33.9.0 写出 `.received.txt` 并失败，说明这是新的输出。
把 received 改名为 verified，就是接受这一次的合同。
不要把 received 留在仓库里。它是失败的草稿。

带时钟的那一版调用 `RenderStamp`。
`FakeTimeProvider` 停在 `2026-12-05T08:30:00Z`。
清洗把以 `generated=` 开头的行换成 `generated=<clock>`：

```text
day=2026-12-05
- note
generated=<clock>
```

清洗发生在比较之前。
文件里没有那一次的具体时刻，所以换一个测试时钟不会把快照打红。
日子和标题仍在，那些才是合同。

Verify 33.9.0 在构建时要求声明维护许可。
这个公开课程不售卖它，测试项目因此写了 `Verify_SponsorshipExemption` 为 `OpenSource`，截止 `2027-11`。
这是包的构建检查，不是测试断言。

`DisableDiff()` 关掉本机的差异查看器。
CI 上没有图形界面，打开查看器只会多一次失败。

## 比较发生在哪

测试方法的返回类型是 `Task`。
`Verify` 自己异步完成，所以方法直接 `return Verify(text).DisableDiff()`，不必再包一层 `async`。
带时钟的那条在后面接 `ScrubLinesWithReplace`。
委托用序数比较：行以 `generated=` 开头就换成 `generated=<clock>`，否则原样返回。
和文件比的是替换之后的文本。

Verify 从测试目录向上只找两层来定位解决方案。
`chapters/08-testing/tests` 再上两层不是仓库根，构建会警告找不到解决方案文件。
测试项目因此设置 `SolutionDir` 为仓库根，`SolutionName` 为 `DotNetMastery`。
赞助检查是另一条：没有 `Verify_SponsorshipExemption` 时构建失败，错误号 SC021。
这个公开课程不售卖它，豁免是 `OpenSource`，截止 `2027-11`，只写在测试项目上。

## 什么不该进快照

整份对象图、包含临时路径的异常、没有清洗的当前时间。
`DateOnly` 的默认格式随文化变，快照里的日期是我们自己拼的 `yyyy-MM-dd`。
报表如果以后加上「生成于本地时区」，要先清洗，再决定要不要把时区留在合同里。

快照失败时，先读 received 和 verified 的差别。
差别是你改了合同，就更新 verified。
差别是意外的空格或顺序，就改产品。
不要为了让测试绿而把清洗写成「整文件替换成空」。

## Windows 上的回车

Ubuntu 的同一次提交，两份快照是绿的。
`windows-latest` 上两条都是 `VerifiedLineEndingException`：

```text
Verified file must use \n line endings, but it contains a \r (carriage return).
Path: ...\SnapshotTests.A_journal_day_matches_the_verified_text.verified.txt
The usual cause is git checking the file out with \r\n. Add to .gitattributes:
  *.verified.txt text eol=lf working-tree-encoding=UTF-8
```

带时钟的那份是同一句，路径换成 `SnapshotTests.A_stamp_scrubs_the_clock.verified.txt`。
仓库里的 `*.txt text` 会跟着 Windows 的 `core.autocrlf` 把验证文件检出成 CRLF。
正文没有变，比较在看到 `\r` 时就停了。

`.gitattributes` 在 `*.txt` 之后加上：

```text
*.verified.txt text eol=lf working-tree-encoding=UTF-8
*.received.* text eol=lf working-tree-encoding=UTF-8
```

后写的规则盖过前面的 `*.txt`。
`eol=lf` 让检出保持 LF。
`working-tree-encoding=UTF-8` 避免工作区再被按另一种编码转一次。
`*.received.*` 是同一次失败写出来的草稿，不让它在 Windows 上带着 CR 再被拿去对比。

异常文本里还写了另一条路：让 Verify 容忍换行。
那会把 CRLF 和 LF 当成同一份合同。
这次不打开它。
行尾是检出规则，不是报表里该被洗掉的噪声。

## 常见错误

- 把 `.received.txt` 提交进仓库，和 verified 一起比。
- 清洗掉标题或日子。那是合同，不是噪声。
- 在 CI 上依赖图形差异工具。用 `DisableDiff`。
- 快照一份会变的 GUID 或临时目录。每次都是新文件。
- 用快照代替一个本来就该是 `Equal` 的数字。`Band(90)` 就是 `"A"`。
- 打开换行容忍，把 Windows 检出的 `\r` 藏起来。行尾写进 `.gitattributes`。

## 可运行的例子

```bash
dotnet test --project chapters/08-testing/tests/Ch08.Tests.csproj -c Release -p:CourseMode=Solution --filter FullyQualifiedName~Snapshot
```

两份 verified 文件都在 `chapters/08-testing/tests/`。

## 检查点

1. 第一次没有 verified 文件时，Verify 会怎样？
2. `generated=<clock>` 是从哪来的？
3. 为什么日子没有被清洗掉？
4. `DisableDiff` 解决什么？
5. 什么输出仍然应该用普通断言？

<details>
<summary>答案</summary>

1. 写出 `.received.txt` 并失败。接受后把 received 改名为 verified。
2. 清洗器把 `generated=` 那一行替换成固定记号。
3. 日子和标题是报表合同。时钟才是噪声。
4. CI 没有图形界面，不应启动差异查看器。
5. 一个数、一个枚举、一条短字符串。快照留给整段文本。

</details>
