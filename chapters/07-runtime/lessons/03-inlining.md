# 内联和去虚拟化

内联是把被调方法的机器码放进调用方。
去虚拟化是把 `callvirt` 变成已知目标，甚至再内联。
IL 里两者都还没发生。
`RepeatInlined` 的 IL 仍包含 `Call`。
`RepeatSealed` 的 IL 仍包含 `Callvirt`。
Tier1 的机器码才把它们拆开。

## 四份 Tier1-OSR

同一次 `DOTNET_JitDisasmDiffable=1` 运行，循环体变成了下面这样。

`RepeatInlined`，38 字节，没有 `call`：

```text
; 0 inlinees with PGO data; 1 single block inlinees; 0 inlinees without PGO data
G_M000_IG03:
       inc      edx
       inc      ecx
       cmp      ecx, eax
       jl       SHORT G_M000_IG03
```

`InlinedAdd(sum, 1)` 被收成 `inc`。
标题里的 `1 single block inlinees` 就是这次内联。

`RepeatNoInline`，70 字节，调用还在：

```text
G_M000_IG03:
       mov      edi, eax
       mov      esi, 1
       call     [DotNetMastery.Chapter07.IlSamples:NoInlineAdd(int,int):int]
       inc      r15d
       cmp      r15d, ebx
       jl       SHORT G_M000_IG03
```

`NoInlining` 挡住了内联。
两边的 C# 都是 `sum = ...(sum, 1)`，IL 都是 `Add`。
差别只在 JIT。

`RepeatSealed`，48 字节。先是空引用检查，然后同样的 `inc`，没有 `callvirt`：

```text
G_M000_IG03:
       cmp      byte  ptr [rcx], cl
       align    [4 bytes for IG04]
G_M000_IG04:
       inc      edi
       inc      edx
       cmp      edx, eax
       jl       SHORT G_M000_IG04
```

`cmp byte ptr [rcx], cl` 是在读对象的第一个字节。
空引用会在这里出错。
这就是 IL 里使用 `Callvirt` 的那个空检查，内联之后还留着。
`sealed` 让 JIT 知道 `Compute` 没有别的实现，于是虚调用消失。

`RepeatInterface` 对 `ICompute` 的 Tier1 是 143 字节。
热路径先比方法表：

```text
G_M000_IG04:
       mov      rdi, 0xD1FFAB1E
       cmp      qword ptr [r15], rdi
       jne      SHORT G_M000_IG07
G_M000_IG05:
       inc      eax
       inc      r14d
       cmp      r14d, ebx
       jl       SHORT G_M000_IG05
```

`0xD1FFAB1E` 是 diffable 模式的占位，不是真实地址。
类型对上就走 `inc`。
对不上就落到：

```text
call     [r11]DotNetMastery.Chapter07.ICompute:Compute(int):int:this
```

这是守卫式去虚拟化。
这次调用传入的是 `OpenOp`。
另一份 `SealedOp` 走同一方法时，如果方法表不同，就会掉进那条 `call`。
守卫是按看到的类型生成的，不是按接口的全部实现生成的。

## 特性怎么读

`MethodImplAttribute` 是伪特性。
`GetCustomAttribute<MethodImplAttribute>()` 返回 null。
标志在 `MethodInfo.MethodImplementationFlags` 里。
`AggressiveInlining` 和 `NoInlining` 各是其中一位。
测试读的是这个标志，不是特性对象。

`AggressiveInlining` 是请求，不是保证。
方法太大、有异常处理、或者调用约定对不上，JIT 仍可以不内联。
这次 `InlinedAdd` 被内联了，因为方法体就是一次加法。
`NoInlining` 这次被遵守了，清单里有 `call`。

示例把四个循环各跑 100000 次，结果都是 100000。
它不断言谁的微秒更少。
机器码体积已经说明了差别：38、70、48、143 字节。
时间会随机器动，字节和有没有 `call` 是这次清单的合同。

## 常见错误

- 用 IL 里有没有 `Call` 判断内联。IL 在 JIT 之前。
- 以为 `sealed` 会把 IL 改成 `Call`。`CallSealed` 仍是 `Callvirt`。
- 把接口调用的守卫当成「永远没有虚调用」。类型对不上时 `call` 还在。
- 用 `GetCustomAttribute` 找 `MethodImpl`。它不在特性表里。
- 为了让微基准变快给大方法加 `AggressiveInlining`。请求可以被拒绝，而且会把寄存器压力带进调用方。

## 可运行的例子

反汇编命令和四段循环体来自对 `IlSamples.Repeat*` 的一次 Release 运行。
[`RuntimeDemo`](../examples/RuntimeDemo/Program.cs) 打印：

```text
repeat inlined=100000 noinline=100000 sealed=100000 interface=100000
sealed-il=Ldarg_0 Ldc_i4_1 Callvirt Ret
```

[`InliningTests`](../tests/InliningTests.cs) 锁标志和返回值。
[`IlTests`](../tests/IlTests.cs) 锁「IL 里仍然有 Call / Callvirt」。

## 检查点

1. `RepeatInlined` 的 Tier1 循环里为什么没有 `call`？
2. `RepeatNoInline` 的 `call` 说明 `NoInlining` 这次生效了吗？
3. `cmp byte ptr [rcx], cl` 在防什么？
4. 接口热路径上的 `cmp qword ptr [r15], rdi` 在比什么？
5. 为什么不能用 `GetCustomAttribute` 读内联标志？

<details>
<summary>答案</summary>

1. `InlinedAdd` 被内联，加法收成了 `inc`。
2. 生效了。调用还在，指向 `NoInlineAdd`。
3. 空引用。这是 `Callvirt` 的空检查留在内联之后的形式。
4. 对象的方法表是不是这次看到的那个类型。不是就走真正的接口调用。
5. `MethodImpl` 是伪特性，存在方法实现标志里，不在特性表里。

</details>
