# 枚举和标志

枚举是一组命名的整数。
它不是一组只能取这些名字的封闭类型。
`(AccessRight)8` 能通过编译。
8 不是任何一个命名成员，也不是 `Read | Write | Execute`（那是 7）。
把枚举当成「只可能是这几个成员」来 switch，仍然要准备一个默认臂，或者改用真正的封闭联合。

## 普通枚举

每个成员是一个值。
没有 `[Flags]` 时，把它当成互斥选项：一次只有一个。
存储是底层整数，默认 `int`。
未赋值的字段是 `0`，即使 `0` 没有名字。
所以 `0` 应该有一个明确的成员，例如 `None`，不要让默认值变成「没有名字的合法状态」。

## 标志

```csharp
[Flags]
public enum AccessRight
{
    None = 0,
    Read = 1,
    Write = 2,
    Execute = 4,
}
```

成员必须是 2 的幂，组合才不会撞车。
`Read | Write` 的数值是 3。
检查用按位与：`(value & flag) == flag`。
[`AccessRights.Has`](../../../exercises/ch02/Permissions.cs) 对 `None` 直接返回 false。
任何值与 0 都等于 0，如果按公式写，`Has` 会对所有值报告「含有 None」。
那不是调用者想问的问题。
`Grant` 用 `|`。
`Revoke` 用 `& ~flag`。
撤销 `Write` 之后只剩下 `Read`。

不要用 `Enum.HasFlag`。
它的参数类型是 `Enum`，实参会被装箱。
上一课的分配测量说明了这类装箱不是理论上的。

## 序列化时的名字

`ToString()` 在有 `[Flags]` 且值是组合时，会打印成员名的组合。
没有匹配的组合时打印数字。
把枚举存进日志时，优先存数值或稳定的名字，不要依赖 `ToString` 的语言环境。
枚举的名字是标识符，比较用默认的整数相等即可。

## 这一组位

| 成员 | 值 |
| --- | --- |
| `None` | 0 |
| `Read` | 1 |
| `Write` | 2 |
| `Execute` | 4 |

`Grant(Read, Write)` 是 3。
`Has(3, Read)` 为真，`Has(3, Read | Write)` 为真，`Has(3, Execute)` 为假。
`Revoke(3, Write)` 剩下 `Read`。
再 `Grant` 一次已经有的位，值不变。
`| ` 是幂等的。

`Has` 对 `None` 返回 false，即使 `value` 自己也是 `None`。
调用者如果想知道「是不是什么权限都没有」，比较 `value == AccessRight.None`。
不要用 `Has` 问这个问题。

把 `Read = 3` 写进枚举会和 `Read | Write` 撞车。
`Has` 无法区分「只有读」和「读加写」。
2 的幂是标志能组合的前提，不是风格。

`[Flags]` 改变的是 `ToString` 和一些解析习惯，不改变按位运算的含义。
没有这个属性，`Read | Write` 的数值仍是 3。
有这个属性，`ToString` 会尝试打印成员名的组合。
没有刚好对应的成员时，打印数字。
日志如果依赖这段文本，换一个运行时或改一个成员名就会变。
存数值，或者存你自己拼出来的稳定记号。
`(AccessRight)8` 能通过编译。
8 不是 `Read`、`Write`、`Execute` 的任何一个，也不是它们的组合。
1|2|4 是 7。
8 没有任何成员能解释。
枚举不是封闭集合。
需要「只可能是这几种结果」时，用第 12 课的 `union`，不要用枚举假装穷尽。

## 检查点

1. 为什么 `(AccessRight)8` 说明枚举不是封闭集合？
2. 标志成员为什么要用 2 的幂？
3. `Has(..., None)` 为什么必须是 false？
4. `HasFlag` 的代价是什么？

<details>
<summary>答案</summary>

1. 任何底层整数都能转换成枚举。编译器不保证值是某个成员。
2. 每个位独立。`3` 已经是 `1 | 2`，再拿 `3` 当成员会和组合值分不清。
3. `value & 0 == 0` 对所有值成立。None 不是一项被授予的能力。
4. 参数装箱。用按位与可以避开。

</details>

练习：[AccessRights](../../../exercises/ch02/Permissions.cs)。
