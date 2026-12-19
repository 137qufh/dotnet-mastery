# 配置和机密

生产配置来自层，不来自一份改来改去的文件。

`ConfigLayers.Build` 先加文件字典，再加环境字典。
后加的赢。
文件里 `Journal:Title=file`，环境里 `Journal:Title=env`，读到的是 `env`。
环境没有这个键时，文件值留下。
两个字典都没有时，读到 null。

ASP.NET Core 把环境变量里的双下划线收成冒号。
`Journal__Title` 对应 `Journal:Title`。
这一课的测试直接用已经带冒号的键，锁的是「后一层覆盖前一层」。
宿主自己的环境变量映射是同一条规则的另一种写法。

机密不进仓库。
`SecretGuard.RejectCommittedSecret` 看见 `Password=` 或 `TOKEN=` 就抛 `InvalidOperationException`。
`password=` 也拒绝，比较忽略大小写。
普通文本 `Journal:Title=ship` 通过。
Dockerfile 校验把 `PASSWORD=` 和 `TOKEN=` 算成 secret 问题。
两处都拒绝把机密写进将要提交的文本。

Key Vault 和挂载的机密文件是另一层提供者。
它们在环境变量之后或按宿主配置的顺序加入。
这一章不连真实的 Key Vault。
CI 不依赖外部机密存储。
要记住的判断是：机密由运行环境提供，不由仓库提供。
本地开发可以用用户机密，那也不是提交进 git 的文件。

`appsettings.json` 适合非机密的默认值。
`appsettings.Production.json` 覆盖环境相关的非机密值。
环境变量再覆盖文件。
连接字符串里的密码不要出现在这些文件里。
文件可以写服务器名，密码从环境或挂载来。

缺失的键是 null，不是空字符串。
调用方要决定缺失是失败还是默认。
这一课的 `Read` 只返回配置值。
空白键抛 `ArgumentException`。
null 配置抛 `ArgumentNullException`。

## 覆盖的具体结果

文件 `file`，环境 `env`，结果 `env`。
文件 `file`，环境没有键，结果 `file`。
环境 `ada`，文件没有键，结果 `ada`。
三组都在 `ConfigTests`。

不要在测试里读机器上的真实环境变量。
真实环境会让 CI 和本机得到不同的值。
`Build` 只用传入的两个字典。

功能开关在第 11 章。
开关的值也可以来自这些层。
这一课不重写开关规则。
它只保证：后一层覆盖前一层，机密不能出现在提交文本里。

容器里常用环境变量注入。
编排器把机密做成环境变量或文件挂载。
进程读配置，不读镜像里的明文。
镜像层是可以解开的。
写进 Dockerfile 的 `ENV TOKEN=...` 会留在镜像历史里。

## 层的顺序要写下来

这一课的顺序是文件，然后环境。
环境覆盖文件。
如果再加一层挂载的机密，它应该能覆盖环境里的同名键，或者至少不要被文件盖回去。
顺序反了，生产改了环境变量，进程仍读旧文件。
`ConfigTests` 用两个字典模拟这两层，不读机器环境。

`Journal:Owner`、`Journal:Title`、`Journal:Tag` 都能从环境字典读回原值。
键名区分大小写的规则跟配置提供者走。
这一课的测试用完全相同的键。

`Build` 拒绝 null 的文件字典或环境字典。
`Read` 拒绝 null 配置。

普通配置文本可以通过机密检查。
只有出现密码或令牌赋值时才拒绝。

## 常见错误

- 把密码写进 `appsettings.json` 并提交。
- 以为环境变量不会覆盖文件。
- 测试读取本机环境，CI 上键不存在就失败或误绿。
- 缺失键时返回空字符串，调用方分不清「没配」和「配了空」。
- 把 Key Vault 的连接机密再写回仓库。

## 练习

`ConfigLayers.Build` 按文件、环境的顺序加内存集合。
`Read` 返回指定键。
`SecretGuard.RejectCommittedSecret` 拒绝带密码或令牌的文本。
练习里这些方法只抛出。

## 可运行的例子

示例不读机密。
配置覆盖在 `ConfigTests`。
Dockerfile 里的机密检查在 `ContainerTests`。

## 检查点

1. 文件和环境都有同一个键时，读到哪一个？
2. 环境没有这个键时呢？
3. `Password=hunter2` 会怎样？
4. 为什么测试不读真实环境变量？
5. 机密应该从哪里来？

<details>
<summary>答案</summary>

1. 环境里的值。
2. 文件里的值。
3. 抛 `InvalidOperationException`。
4. 本机和 CI 的环境不一样，结果会漂。
5. 运行环境：环境变量、挂载文件或机密存储。不从仓库来。

</details>
