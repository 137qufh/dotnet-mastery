# 可收集的 AssemblyLoadContext

插件要能卸掉。
默认上下文里的程序集跟着进程走，卸不掉。
`AssemblyLoadContext` 在 `isCollectible: true` 时可以 `Unload`。
卸载不是立刻把对象收回。
它只是声明这个上下文不再被运行时根着。
还要没有你自己的引用，然后收集，`WeakReference.IsAlive` 才会变成 false。

## 这次的卸载

[`PluginHost.ExecuteAndUnload`](../../../exercises/ch07/PluginHost.cs) 做五件事：

1. 新建可收集上下文。
2. 立刻用 `WeakReference` 指着它。弱引用不是根。
3. `LoadFromStream` 读字节，不走 `LoadFrom`。文件加载器会把路径留在上下文上。
4. 按名字找类型和方法，调用返回 `int` 的那一个。
5. 在 `finally` 里 `Unload`，然后返回值以及那个弱引用。

持有程序集、类型和实例的局部变量在一个标了 `NoInlining` 的方法里。
方法返回之后，那些局部不再活着。
调用方只剩下 `UnloadedPlugin`。
它保存的是弱引用，不是上下文。

每次加载用一个新的上下文名字。
`Unload` 会立刻把这个名字从 `AssemblyLoadContext.All` 里拿掉。
弱引用在这一刻仍是活的，对象还没被收集。
不调用 `Unload` 时，名字还在 `All` 里。
测试先断言 `All` 里没有这次的名字，再收集，再断言 `IsAlive` 为 false。
只做收集、不看 `All`，删掉 `Unload` 也能变绿：没有别的根时，收集器自己会收掉可收集上下文。

示例对 `Run(4)` 的输出是：

```text
plugin=5 alive=False
```

`Run` 是 `value + 1`。
然后最多十次 `GC.Collect` 加 `WaitForPendingFinalizers`。
十次之前 `IsAlive` 已经是 false。
同一形状的测试连做两次，两个弱引用都死。
实例方法的插件也一样：`Run` 返回 `value + 2`，`3` 得到 `5`，上下文仍然卸掉。
这是在这个 SDK 上、Linux 上连续跑出来的。
测试在 Windows CI 上跑同一段，因为根的规则不看操作系统，看你有没有把 `Assembly` 留在字段里。

## 失败也要卸，但不要假装成功

类型名找不到，抛 `InvalidOperationException`，消息里带那个名字。
方法名找不到，同样。
方法的参数列表不是一个 `int`，`GetMethod` 返回 null，还是这条异常。
返回值不是 `int`，例如返回 `string`，调用已经发生，然后抛 `InvalidOperationException`。
空数组、空白类型名、空白方法名在加载之前就拒绝。
`finally` 仍会 `Unload`。
这些路径不返回 `UnloadedPlugin`，测试不断言弱引用。
成功路径才把弱引用交出来。

实例插件和静态插件走同一入口。
方法是静态的就不 `CreateInstance`。
是实例的就在这个可收集上下文里构造。
`Run(3)` 返回 `value + 2` 时，结果是 5，上下文一样能卸。
构造函数如果留在默认上下文里 new 出来再传进去，你卸的就不是那份对象。
本章的实例是在已加载的 `Type` 上 `CreateInstance`。

收集循环有上限，十次。
上限是为了测试失败时能结束，不是为了「多等一会儿就卸得掉」。
根还在的时候，第一百次收集仍然是活的。
不要把上限改成 `Thread.Sleep`。

## 什么会让它卸不掉

返回 `Type` 或 `Assembly`。
把插件实例放进静态字段。
订阅一个静态事件，处理函数在插件程序集里。
用 `Assembly.LoadFrom` 再在默认上下文里装一份，然后还拿着那份的对象。
`Unload` 之后不收集就读 `IsAlive`。
卸载是允许收集，不是同步释放。

类型或方法找不到时抛 `InvalidOperationException`，不返回一个假的 0。
方法找到了但返回值不是 `int`，同样抛。
空字节数组抛 `ArgumentException`。
这些失败发生在 `Unload` 的 `finally` 之后，异常仍会冒出来。
成功路径才把弱引用交给调用方。

可收集上下文和裁剪互相不喜欢。
`LoadFromStream` 标了 `RequiresUnreferencedCode`。
宿主程序集因此出现在反射成员列表里，并且没有标 `IsAotCompatible`。
要进 AOT 的是旁边的裁剪库，不是这个宿主。

## 常见错误

- `Unload` 之后立刻断言 `IsAlive == false`。收集还没跑。
- 用 `Thread.Sleep` 等卸载。收集器不看墙钟。
- `LoadFrom` 一个路径。文件句柄和路径会把上下文留住。
- 把 `AssemblyLoadContext` 存在返回值里又包一层 `WeakReference` 指着别的对象。你测的不是上下文。
- 在可收集上下文里反射默认上下文已经加载的类型，以为它们是同一份 `Type`。名字相同，身份不同。

## 可运行的例子

`RuntimeDemo` 在内存里编译插件，打印 `plugin=5 alive=False`。
[`PluginTests`](../tests/PluginTests.cs) 覆盖静态方法、实例方法、缺类型、缺方法和非 `int` 返回值。

## 检查点

1. 为什么弱引用要在加载之前就创建？
2. `LoadFromStream` 比 `LoadFrom` 适合卸载的原因是什么？
3. `NoInlining` 在这里保护什么？
4. `IsAlive` 仍为 true 时，先怀疑哪一类根？
5. 为什么插件宿主不放进标了 `IsAotCompatible` 的库？

<details>
<summary>答案</summary>

1. 返回值只能带弱引用。强引用如果离开这个方法，收集就看不到上下文死掉。
2. 字节流不会把文件路径留在加载器上。
3. 局部变量不要被内联合并到调用方，否则调用方的帧会继续根着程序集。
4. 静态字段、事件、或者返回出去的 `Assembly` / `Type` / 实例。
5. `LoadFromStream` 是未标注的动态加载，裁剪分析会报警。AOT 探针走另一份没有动态加载的库。

</details>
