# 安全和供应链

安全在这一章收成几条能测的规则。
它不是一份完整的威胁模型。

依赖审计用：

```bash
dotnet package list --vulnerable --include-transitive
```

`AuditNotes.VulnerableCommand` 返回这句。
`--include-transitive` 把传递依赖也算进去。
只看直接引用，会漏掉被拉进来的旧包。
第 9 章曾经因为传递包的公告而钉住 `Microsoft.Bcl.Cryptography`。
审计要包含传递依赖，就是为了这种事。

HTTPS 和 HSTS 让浏览器只走加密连接。
这一章的测试宿主用 `http://127.0.0.1`，因为测试不配证书。
生产在反向代理后面终止 TLS 时，应用仍要知道原始请求是不是 HTTPS。
否则重定向和 cookie 的安全标记会错。

转发头只能信已知代理。
`ForwardedClient.Resolve` 在远程地址属于信任集合、并且 `X-Forwarded-For` 有值时，取第一个地址。
`10.0.0.2` 是信任的代理，头是 `203.0.113.9, 10.0.0.2`，结果是 `203.0.113.9`。
远程地址不在信任集合里时，忽略这个头，结果仍是远程地址。
否则任何客户端都可以自称是别人。
头缺失或空白时，结果也是远程地址。

供应链的底线是：还原来源固定，审计打开，镜像基础标签写全。
中央包管理让版本只出现一次。
NuGetAudit 在还原时查公告。
Dockerfile 写明 `11.0-resolute-chiseled`，不写 `latest`。
`latest` 会在两次构建之间换成另一份基础镜像。

机密不进日志，也不进镜像。
第 1 课的 `Mask` 和第 7 课的 `SecretGuard` 是同一条规则的两端。
日志里出现令牌，和 Dockerfile 里出现 `TOKEN=`，都是泄漏。

非 root 用户减少容器被攻破之后的权限。
chiseled 镜像减少可执行的工具。
这两件事在容器那一课。
安全课把它们和审计、转发头放在一起，是因为发布时要一起检查。

## 转发头的具体结果

信任 `10.0.0.2`，头 `203.0.113.9, 10.0.0.2`，客户端是 `203.0.113.9`。
不信任的远程地址 `198.51.100.4`，即使头里写了别人，结果仍是 `198.51.100.4`。
信任的代理没有头，结果是代理自己的地址。
空白远程地址抛 `ArgumentException`。
null 信任集合抛 `ArgumentNullException`。

不要把 `X-Forwarded-For` 的整串都当成客户端。
第一个地址才是原始客户端，后面是经过的代理。
这一章取第一个，并去掉两端空白。

测试宿主没有打开 HTTPS。
不要把测试里的 `http` 理解成生产也可以只用明文。
生产的 TLS 可以在代理上终止。
应用要信任代理传来的方案和客户端地址，而且只信任已知代理。

## 发布前的三句命令

```bash
dotnet package list --vulnerable --include-transitive
dotnet build -c Release -getProperty:NuGetAudit
```

这次 `NuGetAudit` 是 true。
漏洞列表对 `ArchitectureDemo` 是空的。
空列表不是永久保证。
公告更新之后要再跑。
镜像标签和转发头的信任集合也要在发布前看一眼。
`latest` 和「信任所有代理」都会让昨天的检查失效。

审计命令的文本由 `AuditNotes.VulnerableCommand` 返回。
测试锁住这句，避免命令被改成不包含传递依赖。
空白远程地址不能解析。

信任集合用序号比较器。
地址字符串不做 DNS 解析。
测试里的地址是字面量。

## 常见错误

- 审计时不加 `--include-transitive`。
- 信任所有来源的转发头。
- 基础镜像用 `latest`。
- 把测试里的 HTTP 当成生产配置。
- 日志或镜像层里留下令牌。

## 练习

`ForwardedClient.Resolve` 实现信任判断。
`AuditNotes.VulnerableCommand` 返回审计命令。
练习里这两个方法只抛出。

## 可运行的例子

审计命令在上一课对 `ArchitectureDemo` 跑过，结果是没有易受攻击的包。
转发头的结果在 `SecurityTests`。

## 检查点

1. 审计命令为什么要带 `--include-transitive`？
2. 不信任的客户端伪造转发头时，结果是什么？
3. 信任的代理送来两个地址时，取哪一个？
4. 为什么基础镜像不写 `latest`？
5. 测试宿主用 HTTP，生产能不能照做？

<details>
<summary>答案</summary>

1. 漏洞可能在传递依赖里。
2. 仍是它自己的远程地址。
3. 第一个。
4. `latest` 会漂到另一份基础镜像。
5. 不能。生产要 HTTPS，或在可信代理上终止 TLS。

</details>
