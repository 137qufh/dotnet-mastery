# 特性和 AttributeUsage

特性是挂在声明上的数据。
它自己不运行。
反射或源生成器读它，然后决定做什么。
读的时候有两个开关经常被看反：特性类上的 `Inherited`，和查找时的 `inherit` 参数。
两个都要为真，派生声明才看得到基类上的那一份。

## 这一次量到的继承

[`AuditDescribeAttribute`](../../../exercises/ch06/AuditDescribeAttribute.cs) 的目标是类和属性，`AllowMultiple` 是 false，`Inherited` 是 true。
同一份设置下，一次小程序对「基类有标记、派生类重写了方法和属性」打印：

```text
type-inherit=base
type-no=none
override-method=method
override-prop=title
allow-multiple=False inherited=True targets=Class, Method, Property
```

派生类自己没有标记。
`GetCustomAttribute(inherit: true)` 得到基类的 `"base"`。
`inherit: false` 得到 none。
重写的方法和属性在 `inherit: true` 时看得到基成员上的特性。
这不是「特性的实例被复制到了派生类的元数据里」。
查找沿着重写链往上走，找到基成员上的那一个。
[`AttributeReader.InheritedName`](../../../exercises/ch06/AttributeReader.cs) 使用 `inherit: true`。
`DeclaredName` 使用 `inherit: false`。
测试里的 `DerivedEntry` 因此一个是 `"base"`，一个是 null。
`DescribedProperties` 对声明在派生类上的重写属性使用 `inherit: true`，所以 `Title=title` 仍在列表里。

`AllowMultiple` 为 false 时，同一个声明上写两次特性是编译错误。
这不必做成运行时测试。
编译器已经拒绝了。
运行时要检查的是 `AttributeUsageAttribute` 自己：测试读 `AllowMultiple`、`Inherited` 和 `ValidOn`。
名字是空字符串或 null，构造函数抛 `ArgumentException` 或 `ArgumentNullException`。
空名字生成出来的审计文本没有意义，所以在特性构造时就拒绝。

## 特性和行为要分开

特性里放的是名字、顺序、是否忽略。
不要在特性构造函数里打开文件或注册服务。
构造函数在反射第一次取特性时运行，时机由调用方决定，而且可能运行多次。
`AuditDescribe` 只保存 `Name`。
真正写出 `ToString` 的是 [生成器](09-generators.md)，它在编译期读这个名字。
运行时的 [`AttributeReader`](../../../exercises/ch06/AttributeReader.cs) 用来理解和测试继承规则。
锻坊的热路径不应该为了显示一行审计文字而去 `GetCustomAttribute`。

属性上的特性不会自动出现在没有重写的派生属性上，如果派生类根本没有声明那个属性。
继承的属性仍然是基类的那个成员。
你在派生类型上 `GetProperties(DeclaredOnly)` 看不到它。
`DescribedProperties` 使用 `DeclaredOnly`，所以只报告这个类型自己声明的属性。
重写算自己声明的，于是继承查找能看见基类特性。
完全不重写的属性不在这份列表里。
生成器也只看类型自己的成员。
基类属性要出现在派生类的审计文本里，就在派生类上再声明，或者让生成器走路基类。
这一章的生成器不走路基类。
合同写在类型自己的属性上。

## 查找返回的是特性的实例

`GetCustomAttribute` 会构造一个特性对象。
构造函数和属性赋值在这一刻运行。
你改返回对象的状态，不会写回元数据。
下一次查找可能给你另一个实例。
所以 `AuditDescribeAttribute` 的 `Name` 只有 getter。
没有 setter，调用方就不能误以为自己改的是声明。

`Attribute.GetCustomAttribute` 和 `MemberInfo.GetCustomAttribute` 扩展方法是同一套规则。
测试读 `AttributeUsageAttribute` 时用的是 `GetCustomAttributes` 加上类型过滤，并且 `inherit` 为 false。
用法特性标在特性类自己身上，不需要继承查找。
把它和业务特性的继承测试混在同一个 `inherit: true` 里，会让人以为用法特性也沿派生类流动。
用法特性回答「允许怎么标」，业务特性回答「标了什么名字」。

一个程序集可以有多个特性类同名，位于不同命名空间。
查找时用的是你写的那个类型，不是名字字符串。
生成器相反，它只有元数据全名。
两条路径必须指向同一个类：`DotNetMastery.Chapter06.AuditDescribeAttribute`。
测试在运行时用类型查找，生成器测试在编译里用这个全名。
改其中一处而不改另一处，运行时测试仍绿，生成器却找不到特性。

## 常见错误

- 只看 `AttributeUsage.Inherited`，查找时却用默认的 `inherit: false`。派生类上就是 none。示例的 `type-declared=none` 就是这样。
- 以为 `Inherited = false` 时，`GetCustomAttribute(inherit: true)` 仍会找到。查找愿意继承，特性自己不允许，结果仍是找不到。两个条件都要满足。
- 在特性构造函数里做有副作用的工作。取一次特性和取两次不是你能控制的。
- 用特性代替接口。行为放在方法里。特性只描述数据。
- `AllowMultiple` 为 false 还在运行时写合并逻辑。编译器不会让两份同时存在。

## 可运行的例子

`MetaDemo` 打印：

```text
type-inherit=base
type-declared=none
```

方法和属性那两行来自同一次 SDK 上的探测，类型是带 `virtual`/`override` 的一对类。
[`AttributeTests`](../tests/AttributeTests.cs) 锁住 `AuditDescribe` 的用法和 `Title=title`。

特性参数必须是常量：基本类型、字符串、`Type`、枚举，以及这些的一维数组。
不能把一个新的 `StringBuilder` 写进特性参数。
`AuditDescribe` 只用一个字符串，就是为了满足这条限制，也让生成器只读一个构造参数。
可变的 `Detail` 属性如果加上去，生成器必须同时读命名参数。
本章不设命名参数，避免两套读取路径。

## 检查点

1. 为什么派生类上 `inherit: false` 是 none，而 `inherit: true` 是 `base`？
2. 重写的属性为什么还能看见基类上的特性？
3. `AllowMultiple` 为 false 时，谁负责拒绝重复标记？
4. 为什么特性构造函数里不能注册服务？
5. `DeclaredOnly` 对「没在派生类里重写的属性」有什么影响？

<details>
<summary>答案</summary>

1. 特性标在基类上。只有要求继承的查找才会顺着基类找到它。
2. `Inherited` 为 true，并且查找的 `inherit` 也是 true。查找会看被重写的那个成员。
3. 编译器。同一声明上写两次就无法通过编译。
4. 它运行的次数和时机由反射决定。特性应只保存数据。
5. 那个属性不算派生类声明的成员，列表里不会有它。要纳入审计，就在派生类上声明或重写。

</details>
