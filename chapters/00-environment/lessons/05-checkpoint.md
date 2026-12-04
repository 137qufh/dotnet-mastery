# 检查点

先盖住答案。每题应当能指回前面某一节，而不是靠背名词。

1. `dotnet --version` 打印的是 SDK、运行时，还是 TFM？
2. 为什么本仓库用 `rollForward: latestPatch`，而不是 `latestFeature` 或 `disable`？
3. 项目文件写 `net11.0`，运行时打印的目标框架名字为什么不是这四个字符？
4. `CourseMode` 不传的时候，章节测试引用哪一边？CI 为什么仍然是绿的？
5. Release 配置下调试器「看不到局部变量」，第一反应应该查什么？
6. 只重编译库、不重编译调用方，可选参数的默认值会不会变？

<details>
<summary>答案</summary>

1. SDK。运行时看 `dotnet --info` 的 Host，或程序里的 `Environment.Version`。TFM 写在项目文件里。
2. `latestPatch` 接受 11.0.1xx 的安全补丁，拒绝 11.0.2xx 这种会带来新编译器的功能带。`disable` 会在补丁发布的当天把仓库卡死。`latestFeature` 会跨进下一带。
3. `net11.0` 是项目系统的记号。`AppContext.TargetFrameworkName` 的值是 `.NETCoreApp,Version=v11.0`。示例里断言的是后者。
4. 默认引用 `exercises/`。那些测试会失败。CI 先以 `CourseMode=Solution` 跑通解答，再单独确认练习模式确实失败。绿的是解答和自检，不是「练习已经做完」。
5. 先看是不是 `Optimize=true`。Release 允许内联和删掉它认为观察不到的写入。要单步，用 Debug 配置。
6. 不会。默认值编在调用方。核对结果是：库的默认值改成 42 之后，旧的调用方仍输出 1。

</details>
