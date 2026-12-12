# 程序集和强名称

程序集是加载和版本的单位。
强名称是公钥令牌，不是「这份代码更快」或「这份代码已经本机化」。
[`AssemblyFacts.PublicKeyToken`](../../../exercises/ch07/AssemblyFacts.cs) 把 `GetPublicKeyToken()` 打成十六进制。
没有令牌就是空字符串，不是 null。

## 这次读到的令牌

```text
corelib-token=7CEC85D7BEA7798E
```

`System.Private.CoreLib` 的令牌是 `7CEC85D7BEA7798E`。
`System.Linq` 和 `System.Private.Uri` 都是 `B03F5F7F11D50A3A`。
它们共享微软的公钥，不是同一个程序集。
本章的 `DotNetMastery.Chapter07` 和裁剪库令牌都是空的。
测试把这三个值锁住。
空令牌的程序集仍然可以加载、仍然可以有 ReadyToRun 头。
CoreLib 两样都有：强名称，以及上一课的 `RTR` 签名。
本章程序集两样都没有。

`AssemblyName.Flags` 里的 `PublicKey` 表示清单里放了完整公钥。
令牌是公钥的缩写，用来在绑定时比较。
课程程序集不签名。
给练习签名不会让测试更稳，只会把密钥管理带进一个和 JIT 无关的问题。

## 身份有四段，这次只锁令牌

程序集身份是名字、版本、文化和公钥令牌。
版本跟着补丁走。
11.0.0 的 CoreLib 下一次安全补丁会改版本，不会改 `7CEC85D7BEA7798E`。
测试因此锁令牌，不锁 `AssemblyName.Version`。
文化在这些框架程序集上是空的，课程也不制造卫星程序集。
`Flags` 里的 `PublicKey` 表示清单放了完整公钥。
CoreLib 的标志是 `ILLibrary, StrongNameSigned`。
本章普通构建是 `ILOnly`，没有 `StrongNameSigned`。
`StrongNameSigned` 仍然不表示有 ReadyToRun 头。
两份数据在文件的不同位置。
报告把它们分成 `token=` 和 `readytorun=` 两行，避免合成一个「已签名所以已本机化」的布尔值。

## 名字和加载

`AssemblyName.GetAssemblyName(path)` 只读清单，不把程序集装进当前上下文。
[`ProbeReport`](../../../exercises/ch07/ProbeReport.cs) 用它取显示名。
本章报告的第一行是 `name=DotNetMastery.Chapter07`。
CoreLib 是 `name=System.Private.CoreLib`。
裁剪库是 `name=DotNetMastery.Chapter07.Trim`。
加载进 `AssemblyLoadContext` 是另一件事，见 [可收集上下文](07-load-context.md)。
读令牌不需要把插件装进默认上下文。
装进去之后，类型就和默认上下文里的同名类型是两份，卸载也更难。

绑定按名字、版本、文化和令牌。
本章没有版本重定向的配置文件。
测试用的程序集就是刚刚编译的那一份，`Assembly.Location` 指向它。
单文件发布之后 `Location` 可能不再是一个可以打开的路径。
报告函数要求路径上有一个 PE 文件。

## 常见错误

- 把空令牌当成加载失败。未签名是合法的。
- 看到两个程序集令牌相同就说它们是同一个文件。Linq 和 Uri 只是同一把公钥。
- 用强名称代替 ReadyToRun 或 AOT 的判断。签名不产生本机码。
- 为了读清单而 `Assembly.LoadFrom`。那会进入默认上下文，文件也可能被锁住。
- 把文化相关的显示名写进测试。合同是 `GetPublicKeyToken` 的十六进制，或者 `Name`。

## 可运行的例子

`RuntimeDemo` 打印 `corelib-token=7CEC85D7BEA7798E`。
[`MetadataTests`](../tests/MetadataTests.cs) 同时检查 Linq、Uri 和未签名的本章程序集。

## 检查点

1. CoreLib 的公钥令牌是什么？
2. 为什么 Linq 和 Uri 的令牌一样，却不是同一个程序集？
3. 空字符串令牌表示什么？
4. `GetAssemblyName` 和 `LoadFrom` 差在哪？
5. 强名称会让 `HasReadyToRun` 变成 true 吗？

<details>
<summary>答案</summary>

1. `7CEC85D7BEA7798E`。
2. 它们用同一把公钥签名。程序集身份还包括名字。
3. 这个程序集没有强名称。
4. 前者只读清单。后者把程序集装进上下文。
5. 不会。本机头是另一份数据。本章程序集两样都没有，CoreLib 两样都有。

</details>
