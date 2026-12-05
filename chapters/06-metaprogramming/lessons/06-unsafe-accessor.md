# UnsafeAccessor

有时你必须调用同一个程序集里的私有方法，例如测试一个不该公开的计数器，或者运行时访问一个已知布局的字段。
`MethodInfo.Invoke` 能做到，但每次调用都走反射。
`UnsafeAccessor` 在编译期生成一次直接调用。
名字写错时，失败发生在第一次调用，而不是每次查找。

## 这一次的调用

[`Vault`](../../../exercises/ch06/Vault.cs) 的 `Add` 是私有的，它把金额加进 `_total` 并返回新的合计。
[`VaultAccess.Add`](../../../exercises/ch06/Vault.cs) 是公开的外壳。
外壳检查 null，然后调用一个带特性的 `extern` 方法：

```csharp
[UnsafeAccessor(UnsafeAccessorKind.Method, Name = "Add")]
private static extern int CallAdd(Vault vault, int amount);
```

第一个参数是实例。
后面的参数和返回值必须和私有方法一致。
示例对一个新的 `Vault` 加上 4：

```text
unsafe-accessor=4 total=4
```

测试再加 3，返回值和 `Total` 都是 5。
没有 `BindingFlags`，也没有 `object[]`。
null 的 `Vault` 在外壳里被拒绝，不会进到 extern 调用。

`UnsafeAccessorKind` 还可以是字段、静态方法、构造函数。
字段访问的签名是「实例进，值出」或「实例和值进」。
名字必须和元数据里的名字一致，包括显式接口实现那种古怪名字。
重构重命名了私有方法而忘了改 `Name`，调用时会失败。
把 `Name` 写成 `nameof` 只能在名字处于同一类里时跟着编译器走。
私有方法在另一个类里时，`nameof` 看不见它，字符串就是合同的一部分。

## 和反射的差别

反射在运行时按字符串搜索。
`UnsafeAccessor` 由运行时在第一次调用时绑定，之后就是一条调用。
它仍然绕过了可访问性。
私有方法可以改签名，编译器不会帮你更新这个 extern 方法，除非名字用了能看见的 `nameof`。
签名不一致是运行时错误，不是 C# 的类型检查。
所以外壳要窄：一个公开方法对应一个私有方法，测试锁住返回值和字段。
不要做一个通用的 `Call(string name, object[] args)` 再套上 `UnsafeAccessor`。
那就退回了反射，还丢了类型。

AOT 对 `UnsafeAccessor` 比对任意 `GetMethod` 友好，因为目标名字写在特性里，链接器有机会看见。
这不是「所有私有成员都会被保留」的保证。
你仍然要在裁剪构建里跑一次这个调用。
本章的测试在普通的 Release 里跑通了 `4` 然后 `5`。
裁剪构建是下一章的题目。

## 签名是调用约定的一部分

返回类型和参数类型必须和目标方法一致，包括 `ref` 和指针这类差别。
差一个 `int` 和 `long`，绑定会失败。
编译器这里帮不上忙，因为目标方法对它不可见。
把签名写在测试里：加 2 得到 2，再加 3 得到 5，并且 `Total` 与返回值相同。
如果有人把 extern 方法写成返回 `void` 而私有方法返回 `int`，测试在运行时失败，而不是静默丢掉合计。

`UnsafeAccessor` 可以是私有的。
公开的是 `VaultAccess.Add`。
调用方不需要知道 extern 方法存在。
这也让 null 检查有一个正常的 C# 方法可以放。
extern 方法上不能写普通的 C# 语句。
检查放在外壳，绑定放在 extern。

私有方法若是泛型方法，extern 方法也必须是泛型的，类型参数对齐。
本章的 `Add` 不是泛型，签名就是实例加一个 `int`。
静态私有方法使用 `UnsafeAccessorKind.StaticMethod`，并且没有实例参数。
用错种类，绑定失败，异常发生在第一次调用。
测试只覆盖实例方法这一条，因为金库的合计必须落在对象上。
静态方法没有地方保存 `Total`。

返回值是累加后的合计，不是本次加上的金额。调用方如果把返回值再加一次，就会把同一笔钱算两遍。

## 常见错误

- 把实例方法的 extern 写成没有 `Vault` 参数。第一个参数是实例，不是你要相加的那个 `int`。
- 公开的外壳和私有方法同名，`Name = nameof(Add)` 指到了外壳自己。字符串必须是目标方法的名字。这一章的目标也叫 `Add`，所以字符串是 `"Add"`，而 extern 方法叫 `CallAdd`，避免指错。
- 用 `UnsafeAccessor` 访问别的程序集里未文档化的私有成员，并当成稳定 API。它会在对方重构时断。
- 在循环里仍用 `Invoke` 调这个私有方法。你已经有了直接调用，就不要再装箱。
- 忘记 null 检查。extern 调用不会替你抛出清楚的 `ArgumentNullException`。

## 可运行的例子

`MetaDemo` 打印 `unsafe-accessor=4 total=4`。
[`UnsafeTests`](../tests/UnsafeTests.cs) 再加一次，确认状态留在对象上，而不是只返回了一个没写进去的数。

字段访问的 `UnsafeAccessorKind.Field` 不经过属性 getter。
如果 `Total` 以后加上校验，直接读 `_total` 会绕过校验。
本章的外壳调用的是方法 `Add`，校验和累加都在那个方法里。
不要为了少写一个方法去直接改字段，除非字段就是全部合同。

## 检查点

1. extern 方法的第一个参数是什么？
2. 为什么外壳叫 `Add`，extern 方法却叫 `CallAdd`？
3. 连续两次加 2 和 3，`Total` 为什么是 5？
4. 名字写错时，编译器一定会失败吗？
5. 它和 `GetMethod` + `Invoke` 相比，少了什么？

<details>
<summary>答案</summary>

1. 实例。静态方法才没有这个参数。
2. `Name` 必须是私有方法的名字 `Add`。extern 方法如果也叫 `Add`，`nameof` 会指到它自己。
3. 私有方法把金额累加进字段。2 之后再加 3 是 5，返回值和 `Total` 是同一个字段。
4. 不一定。目标在另一个类型里时，字符串不参加那个类型的重命名。失败在调用时。
5. 少了每次查找、参数数组和返回值装箱。绑定发生一次。

</details>
