# 章节模板

新的一章复制这个结构。没有内容的标题删掉，不要留「待补充」。

```text
chapters/NN-name/
  README.md                 状态、阅读顺序、这一章交给锻坊的哪一层
  lessons/01-....md         课文
  lessons/NN-checkpoint.md  检查点，答案放在 <details> 里
  lessons/NN-project.md     本章项目的契约
  examples/Something/       可 dotnet run、退出码 0 的示例
  tests/ChNN.Tests.csproj   默认 CourseMode=Exercise
exercises/chNN/             与解答同路径的桩
solutions/chNN/             同路径的解答，程序集名与练习相同
```

把两个项目加进 `DotNetMastery.slnx`。测试项目引用练习时加上 `--include-references false`，否则解决方案文件夹会因为已经存在的练习项目而加失败。

## 课文

每一节按这个顺序写，没有的部分不写空话：

1. **判断**：这一节结束时读者能做对哪一个决定。
2. **机制**：它为什么是这样。能用本仓库示例或测试观察到的，写出命令和实际输出。
3. **坑**：哪一种写法能编译但结果错，或者只在一种文化、一种配置、一种发布模式下错。
4. **练习**：指向 `exercises/` 里的类型。契约与测试冲突时，先改到一致再合并。

标识符和代码注释用英文。课文用中文。第一次出现的术语保留英文原词。

## 练习和解答

- 练习的每个方法和构造函数，方法体只有 `throw new NotImplementedException();`。属性用自动属性。
- 解答实现行为。注释写为什么，不写「把 x 赋给 y」。
- 公开签名必须一致。自检用语法树比较。
- 第 0 章和第 1 章的解答不调用 LINQ。后面的章节在自己的课文里声明能否使用。
- 警告是错误。不要用 `#pragma` 压掉分析器，除非课文正在演示那条诊断（第 1 章对 CA2200 的处理是例子），并且注释说明演示结束之后应当怎样写。

## 测试

- 同一套测试，`CourseMode` 切换练习和解答。
- 名称可以含下划线（测试目录里关闭了 CA1707）。
- 断言锁契约：精确的异常类型、边界、文化、副本是否隔离。桩抛出的 `NotImplementedException` 不够当作覆盖。
- 不把落单的 UTF-16 代理项放进 `[InlineData]`。测试主机会重新编码理论参数。

## 示例

放在 `chapters/NN-name/examples/`，`dotnet run --configuration Release` 必须以退出码 0 结束。需要断言的事实写在程序里，让自检的一次运行成为回归。不要在示例里 `Console.ReadLine()`。

## 合并前

```bash
./scripts/test-solutions.sh
./scripts/expect-exercise-failure.sh
```

第一条必须成功。第二条必须报告练习模式失败。两条都绿，才说明解答是对的、桩仍是桩。
