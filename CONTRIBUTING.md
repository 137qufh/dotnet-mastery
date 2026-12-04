# 贡献

课文用中文，标识符和代码注释用英文。读者的第一语言是中文；代码要能被编译器和英文工具链直接阅读。

## 本地检查

在仓库根目录执行，这样 `global.json` 会选中 SDK 11.0.1xx，并且 `dotnet test` 走 Microsoft.Testing.Platform。

```bash
./scripts/test-solutions.sh
./scripts/expect-exercise-failure.sh
```

Windows 上如果没有 Bash，用 `scripts/test-solutions.ps1` 与 `scripts/test-exercises.ps1`。第二条脚本会让练习模式的测试失败并因此返回 0。失败是预期：提交上来的桩应当让测试变红。练习模式反而全绿，说明答案写进了 `exercises/`。

做某一章时只跑那一章的测试项目，不要把自检变红理解成业务断言失败。自检要求桩保持 `NotImplementedException`、公开签名与解答一致、Markdown 相对链接有效、示例退出码为 0。

## 警告

[`Directory.Build.props`](Directory.Build.props) 把警告当作错误，分析器是 `latest` / `Recommended`。CA1510–CA1513（把 `throw` 改写成 `ThrowIfNull`）在 [`.editorconfig`](.editorconfig) 里关掉了，因为前两章要看的是分支。不要为了少写一行而把它们再打开，除非那一章的课文改成教授这些帮助方法，并且练习和解答一起改。

测试项目里 CA1707 和 CA1861 是关的：xUnit 的名字习惯带下划线，断言里的数组不是热路径。

## 新的一章

按 [章节模板](docs/chapter-template.md)。每一章结束时有一个项目，并且这个项目往 [锻坊](capstone/README.md) 上加一层，而不是另起一个无关的小程序。

参考解答只使用该章和之前章节已经讲过的语言机制。第 0、1 章的解答另外禁止 LINQ 方法链，自检会扫描 `.Where(`、`.Select(` 等记号。

## 不要做的事

- 不要把解答复制进 `exercises/` 来让默认的 `dotnet test` 变绿。默认就应该红，直到学习者自己写完。
- 不要提交 `bin/`、`obj/`。
- 不要在课文里写没有在本仓库跑过的计时数字。机制可以说，倍数留给 BenchmarkDotNet 那一章。
- 不要新增第二套 TFM。课程钉 `net11.0` 和 C# 15。

贡献以仓库根目录的 MIT 许可证授权。
