# ReadyToRun

ReadyToRun 是随程序集发布的本机码。
进程启动时可以先跑这份代码，热方法再交给 JIT 升层。
它不是 Native AOT。
IL 还在，JIT 也还在。
这一节要分清「这个文件有没有 R2R 头」和「这个进程会不会 JIT」。

## 头在托管原生目录里

[`AssemblyFacts.HasReadyToRun`](../../../exercises/ch07/AssemblyFacts.cs) 读 COR 头的 `ManagedNativeHeaderDirectory`。
相对虚拟地址是 0，就没有这份头。
不是 0 时，开头四个字节必须是 `52 54 52 00`，也就是 `RTR\0`。
这是运行时头文件里的 `READYTORUN_SIGNATURE`。
公开的 `DebugDirectoryEntryType` 枚举没有这个名字。
`System.Private.CoreLib` 的调试目录里还有类型值 21 的一条记录，那是同一份信息的另一种入口。
判断以托管原生目录的签名为准，因为本章自己发布的小程序集走的是这条目录，不一定再写一条类型 21。

这次 SDK 上：

```text
corelib-r2r=True
```

`typeof(object).Assembly` 的头通过了签名检查。
`IlSamples` 所在的普通 Release 构建没有这个头，`HasReadyToRun` 为 false。
裁剪库同样是 false。
测试把这三件事分开锁。

发布自己的程序集：

```bash
dotnet publish -c Release -r linux-x64 -p:PublishReadyToRun=true
```

一个带循环的小程序这样发布之后，托管原生目录的 RVA 不再是 0，签名同样是 `52 54 52 00`。
紧接着的两个 `ushort` 读出来是主版本 26、次版本 1。
未发布的 IL 文件 RVA 是 0。
`dotnet build` 不会跑 crossgen。
只有 publish 且打开 `PublishReadyToRun` 才会。
框架依赖的发布很快，这次不到两秒，因为 crossgen 只处理这一个小程序集。

## 发布目录里哪一份才是 R2R

`dotnet publish -r linux-x64 -p:PublishReadyToRun=true` 会跑 `_CreateR2RImages`。
`bin` 里先有一份普通 IL，大约 4096 字节，托管原生目录 RVA 是 0，标志是 `ILOnly`。
crossgen 的输出在 `obj/.../R2R/` 下，publish 目录拷贝的是这一份。
那份大约 5632 字节，标志变成 `ILLibrary`，因为真正启动的是旁边的 apphost，托管文件成了库。
签名字节是 `525452001A000100`。
`52545200` 是 `RTR\0`。
后面两个小端 `ushort` 是主版本 26、次版本 1。
本章的 `HasReadyToRun` 只检查签名，不把版本写进测试。
版本会随运行时走，签名这个常量是头文件里的合同。

CoreLib 更大，调试目录里还有一条类型值 21 的记录，数据同样以 `RTR` 开头。
公开枚举 `DebugDirectoryEntryType` 列到 `PdbChecksum` 就停了，没有 21 这个名字。
所以不要写 `entry.Type == ReadyToRun`。
读托管原生目录，比四个字节。

## 它不关掉 JIT

ReadyToRun 映像仍然带 IL。
COR 标志可以仍是 `ILLibrary`。
不能用「是不是 ILOnly」判断。
普通 exe 的 IL 构建是 `ILOnly`。
发布成 dll 加本机头之后标志变成 `ILLibrary`，那是因为托管部分成了库，由 apphost 去启动。
签名才是 R2R。

框架方法已经有本机码时，`DOTNET_JitDisasm=*` 默认看不到它们。
设 `DOTNET_ReadyToRun=0` 才会强迫 JIT 重编。
你自己的程序集如果发布了 R2R，热循环仍可能再被 Tier1 替换。
R2R 解决的是冷启动时不必从 IL 编每一份框架方法，不是最终代码质量。

## 常见错误

- 用 `CorFlags.ILOnly` 判断有没有本机码。R2R 文件可以不是 `ILOnly`，也可以仍带着 IL。
- 在 `dotnet build` 之后找 R2R 头。头是 publish 写的。
- 把 ReadyToRun 说成不能反射、不能再 JIT。那是 Native AOT。
- 只在 CoreLib 的调试目录里找类型 21，然后用同一条规则量自己的小程序集。小程序集的签名在托管原生目录。
- 为了让反汇编变短而在性能测试里留下 `DOTNET_ReadyToRun=0`。

## 可运行的例子

`RuntimeDemo` 打印 `corelib-r2r=True`。
[`MetadataTests`](../tests/MetadataTests.cs) 断言 CoreLib 为真，本章两个程序集为假。

## 检查点

1. ReadyToRun 签名的四个字节是什么？
2. 为什么普通 `dotnet build` 的本章程序集返回 false？
3. R2R 和 Native AOT 差在哪？
4. 为什么不能用 `ILOnly` 当判断？
5. `DOTNET_ReadyToRun=0` 会让反汇编多出什么？

<details>
<summary>答案</summary>

1. `52 54 52 00`，文本是 `RTR\0`。
2. 那次构建没有跑 crossgen，托管原生目录的 RVA 是 0。
3. R2R 仍保留 IL 和 JIT。AOT 把进程编成不能再 JIT 的本机文件。
4. 发布形态会改这个标志。签名才对应本机头。
5. 本来由 R2R 提供的框架方法也会被 JIT 打出来。

</details>
