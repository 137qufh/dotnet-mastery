# 配置和功能开关

开关是配置，不是 `if (true)`。
`FeatureGate.Enabled` 读 `Features:{name}`。
值等于 `true`，忽略大小写，才算开。
`TRUE` 是开。
`false`、空字符串、缺失的键，都是关。
`yes`、`1`、`on`、带空格的 `True ` 也是关。
测试把这些写死，避免「看起来像真」的词被当成开启。

缺失和显式的 `false` 对调用方是一样的：功能关闭。
日志可以区分「没配置」和「配了 false」，但行为不能分。
否则缺一行配置就会在生产打开一个没人测过的路径。

`Microsoft.FeatureManagement` 在你需要百分比、时间窗口和目标用户时才有意义。
一个布尔开关用 `IConfiguration` 就够。
引入那个包之前，先有这一条：默认关闭，只有精确的 `true` 才打开。

配置来自内存集合时，测试不读环境变量。
环境变量会让 CI 和本机不一致。
`AddInMemoryCollection` 把这一次的字典变成唯一来源。

开关关着时，缓存或追踪的注册可以不执行。
开关不改变领域规则。
空标题在开关两边都是 `Title is required.`。
不要用开关绕过 `EntryTitle`。

配置的键是 `Features:` 加上名字。
`FeatureGate.Enabled(configuration, "Cache")` 读的是 `Features:Cache`。
名字 `Imports` 读 `Features:Imports`。
给 `Cache` 配了 `true`，不会让 `Imports` 变成开。
每个开关只看自己的键。

比较用 `string.Equals(..., StringComparison.OrdinalIgnoreCase)`。
它不修剪空白。
它不把 `1` 解析成布尔。
`bool.TryParse` 会接受更多写法，这一课故意不用它。
开关的合同是「这个词是不是 true」，不是「这段文本能不能当成布尔」。

## 对照表

`Features:Cache` 为 `true` 或 `TRUE`，`Enabled` 是 true。
为 `false`、空字符串，是 false。
键不存在，是 false。
`yes`、`1`、`on`、`True ` 都是 false。
`Imports` 和 `Traces` 用各自的键。
给 `Cache` 配了 `true`，不会让 `Imports` 变成开。
示例因此同时打印 `flag-cache=true` 和 `flag-missing=false`。

| 值 | `Enabled` |
| --- | --- |
| `true` | 开 |
| `TRUE` | 开 |
| `false` | 关 |
| 空字符串 | 关 |
| 键缺失 | 关 |
| `yes` / `1` / `on` | 关 |
| `True `（末尾空格） | 关 |

比较是 `OrdinalIgnoreCase`。
文化相关的比较会让土耳其语的 `i` 变成另一回事。
开关不该看运行机器的文化。
空白也不折叠。
`True ` 保留空格，所以不匹配。

null 配置抛 `ArgumentNullException`。
空白名字抛 `ArgumentException`。
这些是调用错误。
配错值不是异常，是关闭。
调用方不必 try。
它只要跳过缓存注册。

内存配置不叠加环境变量。
`ConfigurationBuilder` 只 `AddInMemoryCollection`。
测试之间不会漏键。
生产的叠加顺序是宿主的事。
这一课只保证：给定这一份字典，结果是确定的。

第 9 章的选项绑定会把配置收成类型。
开关也可以做成选项。
这一课停在一个方法上，是为了把「默认关」写进测试。
以后若改成选项，缺失键仍必须是关。
不要在绑定失败时把开关打开。

开关打开之后，缓存路径才注册。
打开不等于缓存已经有值。
第一次读仍走工厂。
开关关掉之后，旧的缓存条目不会自动消失。
失效仍是 `Invalidate` 的事。
开关只管这条路径进不进来。

## 常见错误

- 把 `1` 或 `yes` 当成开启。
- 缺失键时默认开启。
- 测试读取本机环境变量，CI 上键不存在就翻转。
- 用开关关掉标题校验。
- 用 `bool.TryParse` 接受 `1` 和 `True `。

## 练习

`FeatureGate.Enabled` 在配置为 null 时抛出。
名字空白时抛出。
否则读 `Features:` 加名字，只有忽略大小写的 `true` 返回 true。
不要修剪配置值。
`True ` 必须是 false。

## 可运行的例子

`ArchitectureDemo` 打印：

```text
flag-cache=true
flag-missing=false
```

`Cache` 配了 `true`。
`Imports` 没有这个键。

## 检查点

1. 哪个字符串会打开开关？
2. 缺失的键是开还是关？
3. `True ` 为什么是关？
4. 什么时候才需要 FeatureManagement？
5. 开关能不能放行非法标题？
6. `Features:Cache=true` 会不会打开 `Imports`？

<details>
<summary>答案</summary>

1. `true`，大小写不敏感，且没有多余空白。
2. 关。
3. 末尾有空格，和 `true` 不相等。
4. 需要百分比、时间窗口或按用户过滤时。
5. 不能。标题规则不看开关。
6. 不会。每个开关只读自己的键。

</details>
