# 工作站、服务器和 DATAS

代数回答「对象活了多久」。
GC 模式回答「用几个堆、回收时停谁、预算怎么变」。
这两件事独立。
同一段分配代码，在工作站 GC 和服务器 GC 上的暂停和吞吐量不同。
测试如果把某一种模式写死，就会在另一种 CI 主机上失败。

## 这次进程实际开着什么

`GC.GetConfigurationVariables()` 返回运行时真正采用的配置，比猜 `runtimeconfig.json` 可靠。
[`MemoryDemo`](../examples/MemoryDemo/Program.cs) 在 SDK 11.0.100 的这次 Linux 进程里打印了：

```text
server=False
latency=Interactive
ServerGC=False
ConcurrentGC=True
LOHThreshold=85000
GCDynamicAdaptationMode=1
MemoryDemo: ok
```

`ServerGC=False` 是工作站 GC：一个小堆，回收时尽量把暂停留在分配线程附近。
服务器 GC 是每个堆一个线程，吞吐更好，提交的内存更多。
`ConcurrentGC=True` 表示 2 代回收的大部分标记可以和用户线程一起进行。
并发回收不是「没有暂停」。
它把长暂停拆开，短的暂停仍然存在。
`LatencyMode=Interactive` 是默认的交互延迟模式。
`LowLatency` 和 `SustainedLowLatency` 会暂时压制 2 代回收，用来包住一小段不能停的代码。
用完必须改回去。
把进程一直留在低延迟模式，2 代和分配预算会失控。

`GCSettings.IsServerGC` 和 `GCSettings.LatencyMode` 是托管侧能读到的同一组事实。
[`GcModes`](../../../exercises/ch04/GcModes.cs) 只是把它们交出来。
`IsServerGC` 在这台机器上是 `false`。
Windows 上的 CI 主机可以是别的值。
测试不断言它。
`GenerationSlotCount()` 断言 `GC.GetGCMemoryInfo().GenerationInfo.Length == 5`，这在两种 GC 上都成立。

## DATAS 和 runtimeconfig 旋钮

`GCDynamicAdaptationMode=1` 表示动态适应（DATAS，Dynamic Adaptation To Application Sizes）开着。
它按应用实际的分配和存活来缩放堆的数量和预算，而不是按机器的 CPU 数把堆固定死。
这次只观察到值是 1。
不要凭记忆给 0、2 或其他数字编一套含义。
配置字典里还有 `HeapCount`、`GCHighMemPercent`、`GCGen0MaxBudget`、`GCConserveMem` 等键。
它们描述这一次进程，不是你应该在库代码里修改的参数。

应用可以在运行前用项目的 `runtimeconfig` 模板或环境变量选择模式。
名字和这次字典里的键对应：

| 配置 | 作用 |
| --- | --- |
| `System.GC.Server` | `true` 使用服务器 GC |
| `System.GC.Concurrent` | `false` 关掉并发回收 |
| `System.GC.DynamicAdaptationMode` | DATAS 的开关，对应观察到的 `GCDynamicAdaptationMode` |
| `System.GC.HeapCount` | 服务器 GC 的堆数上限 |
| `System.GC.RetainVM` | 回收后是否把虚拟内存留着 |
| `System.GC.LOHThreshold` | 大对象阈值，默认 85000 |

这些旋钮属于宿主，不属于类库。
库在 `static` 构造函数里改 GC，会改变宿主进程里每一个组件的暂停。
读 `GCSettings` 来适应是可以的。
为了自己的基准把进程切到服务器 GC，应写在基准项目的配置里，而不是写在被测类型里。

`GCSettings.LatencyMode` 是少数可以在运行中改的旋钮之一，而且作用域应该是一小段。
模式是进程级的。
一个请求把延迟模式改成 `LowLatency` 又忘了恢复，后面的请求都承担这个选择。
`try/finally` 里保存旧值再改回去。

## 固定对象堆

`GC.AllocateArray<T>(length, pinned: true)` 从固定对象堆分配。
`GetGeneration` 仍然是 2，因为固定对象堆不参与 0 代、1 代的搬迁。
`GenerationInfo` 的第 5 个槽（下标 4）才是它的大小。
普通小数组走 0 代，可以被搬走。
需要把指针交给本机代码、并且调用会持续一段时间时，用固定数组，比在托管数组上 `fixed` 一整段业务更明确。
调用一结束就不再需要的短缓冲区，优先 `stackalloc`，见 [栈分配](06-stackalloc.md)。

## 常见错误

- 在单元测试里断言 `GCSettings.IsServerGC == false`。工作站是这次开发机的事实，不是合同。Windows CI 可以不同。
- 用 `GenerationInfo[3].SizeAfterBytes` 的增量证明「我分配了一个大数组」。段可能已经存在，增量可以远小于数组。这个断言在 Windows CI 上失败过，方法已经从 [`GcModes`](../../../exercises/ch04/GcModes.cs) 删除。
- 把 DATAS 的观察值 1 写成公开 API 的魔法数，或者在文档里发明其他值的含义。
- 在库的静态构造函数里打开服务器 GC 或低延迟模式。
- 把并发 GC 理解成「2 代回收没有暂停」。暂停还在，只是更短、更分散。

## 可运行的例子

运行示例，读它打印的四行配置。
上面那份输出就是一次真实运行。
`GcModes.IsServerGc()`、`LatencyMode()` 和 `GenerationSlotCount()` 应分别对应 `ServerGC`、延迟模式的名字，以及 5。
延迟模式的 `ToString()` 在这次是 `Interactive`。

想看回收速率而不是配置，用计数器对着一个还在分配的进程。
一次两秒的采集里，分配 64 字符字符串的进程报告过：

```text
dotnet.gc.collections ({collection} / 1 sec)[gc.heap.generation=gen0],Rate,25
dotnet.gc.heap.total_allocated (By / 1 sec),Rate,4174704472
```

那是每秒大约 25 次 0 代回收、每秒大约 4.17 GB 分配。
数字属于那个故意分配的进程，不是 `MemoryDemo` 的数字。
怎么读这一行，在 [测量](10-measuring.md)。

## 检查点

1. `ServerGC=False` 和 `ConcurrentGC=True` 各表示什么？
2. 为什么测试不断言 `IsServerGC`？
3. `GCDynamicAdaptationMode=1` 能支持哪些额外的数值解释？
4. 谁应该设置 `System.GC.Server`：类库，还是宿主？
5. 固定数组的 `GetGeneration` 为什么是 2，又为什么这不够用来识别它？

<details>
<summary>答案</summary>

1. 工作站 GC，并且 2 代回收可以并发进行。并发不等于没有暂停。
2. 它是进程配置。CI 的 Windows 主机不必和这台 Linux 开发机相同。
3. 不能。这次只观察到 1，表示动态适应开着。其他数字的含义没有在这次测量里出现。
4. 宿主。库改它，就是改整个进程。
5. 固定对象堆不进 0 代和 1 代，所以代数报告 2。大对象堆也报告 2。区分它们要看 `GenerationInfo` 的第 5 个槽，或者看你是不是用 `pinned: true` 分配的。

</details>
