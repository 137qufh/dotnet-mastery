# 检查点

这一章的题目都是「这份数据有几份，谁可以改，编译器能排除哪些状态」。
下面每题只写结论。
结论对不上时，回到对应的课，不要在这里补一套新规则。

## 复制

1. 结构体赋值复制字段。
   类赋值复制引用。
   只读字段上调用可变结构体的方法，改的是防御性副本。
2. `ref struct` 不能装箱，不能当类的字段，不能放进 `async`。
   它的生命周期必须停在栈上。
3. 赋给 `object` 或接口会装箱。
   IL 里的 `box` 是 `0x8C`。
   之后改原值，盒子不变。

## 分派和合同

4. 密封类上的非虚实例调用，在 SDK 11.0.100 的 IL 里仍是 `callvirt`（`0x6F`），不是 `call`。
   空检查和虚分派共用这条指令。
   去虚拟化留给 JIT。
5. `INumber<T>` 让一份循环服务 `int` 和 `double`。
   `int` 的平均是向零截断。
   `[1, 2, 4]` 的平均是 2。
6. `IEnumerable<out T>` 可以往更宽的元素类型读。
   `IComparer<in T>` 可以拿更宽的比较器来比较更窄的类型。
   方向写反，编译失败。
   数组协变是这条规则的例外，失败发生在写入时。

## 相等和封闭

7. 类记录的 `==` 比较内容。
   `ReferenceEquals` 仍可以是假。
   `with` 改的是副本。
   手写构造函数、只有 getter 的 `Money` 不能 `with` 改 `Cents`，那是 **CS0200**。
8. 相等的值必须有相同的哈希。
   `IEquatable<T>` 让比较器不必装箱。
   预热之后，比较器路径可以是 0 字节，装箱的 `Equals(object)` 会按次分配。
9. 标志用 2 的幂，检查用按位与。
   `HasFlag` 会装箱。
   `None` 不是一项被授予的能力。
10. `union` 和 `closed` 让漏掉的分支变成编译错误。
    switch 表达式在这份 SDK 上承认联合的穷尽。
    switch 语句只写两个成员时仍是 **CS0161**。
    非法输入里，null 仍抛 `ArgumentNullException`。
    空白、超长、重复标签返回拒绝结果。

## 还要能指出来的缝

11. `string?` 和 `string` 在运行时是同一种类型。
    `[NotNullWhen(true)]` 把「返回 true 时不是 null」交给调用者的流分析。
    `!` 只是关掉警告。
12. 列表模式按书写顺序尝试。
    `..` 可以是空的，所以「恰好两个」必须写在「头尾」之前。
    空数组和 null 不是同一种输入。
13. 位置记录能解构。
    手写构造函数的 `Money` 没有 `Deconstruct`，解构它是 **CS8129**。
14. `Meters` 的 `+` 在 `checked` 里。
    转换成 `int` 是显式的。
    货币不同不能藏进 `+`，所以 `Money` 用 `Add`。

练习从 [StructDrills](../../../exercises/ch02/StructDrills.cs) 到 [EntryRules](../../../exercises/ch02/EntryRules.cs)。
示例是 [`TypeSystemDemo`](../examples/TypeSystemDemo/Program.cs)。
