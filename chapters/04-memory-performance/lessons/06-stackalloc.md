# stackalloc

`stackalloc` 在当前线程的栈上留出一段字节，方法返回时这段字节就没了。
不需要 GC 来回收它。
[`StackAlloc.SumFirst`](../../../exercises/ch04/StackAlloc.cs) 在一个最多 128 个 `int` 的缓冲区里写下 `1..count`，再把它们加起来。
`SumFirst(3)` 是 6。
`SumFirst(10)` 是 55。
`SumFirst(0)` 是 0。
`SumFirst(128)` 是前 128 个正整数的和。

## 为什么有上限

栈是每个线程一块固定的区域。
这一章没有去测量操作系统给线程的栈有多大，所以课文不写一个字节数。
能确定的是：按不受信任的长度 `stackalloc`，长度一大就会把栈打穿，进程直接死，而不是抛一个可以接住的托管异常。
练习把长度限制在 0 到 128。
负数和 129 抛 `ArgumentOutOfRangeException`。
实现里分配的缓冲区是常量 128，只用前面 `count` 个槽。
这样栈的用量不跟着调用参数变。

缓冲区里的值是我们写进去的。
`stackalloc` 本身不保证清零，除非你用 `stackalloc int[n]` 的初始化形式，或自己写循环。
读未写入的槽是未定义的。
`SumFirst` 只读它刚刚写下的那些下标。

## 和数组的选择

长度在编译期就是个很小的常数，而且数据不能逃出方法，用 `stackalloc`。
长度来自文件或网络，用数组或池。
需要把结果交给别的方法保存，用数组。
`Span<T>` 可以同时指向这三种来源。
调用 `Sum(ReadOnlySpan<int>)` 的人不必知道内存是栈还是堆。
这是 span 比 `int[]` 更适合做参数的原因。

不要在循环里 `stackalloc`。
每次迭代都在栈上再占一块，循环次数一多就会溢出。
分析器 CA2014 会把「循环里的 `stackalloc`」当成错误。
[`ReportText`](../../../exercises/ch04/ReportText.cs) 把两个缓冲区放在循环外面，每一行复用它们。
复用是安全的，因为上一行的字符在解析下一行之前已经比较完了。

## 检查点

1. `SumFirst(129)` 为什么不能靠捕获 `StackOverflowException` 来处理？
2. 为什么缓冲区的长度是常量 128，而不是 `count`？
3. 循环里 `stackalloc` 会怎样？
4. 什么数据不该用 `stackalloc`？

<details>
<summary>答案</summary>

1. 栈溢出会杀掉进程，不是一条稳定的托管异常。练习在分配之前拒绝。
2. 栈用量不随调用参数增长。`count` 只决定写哪些槽。
3. 每次迭代再占一块栈。次数多了就会溢出。CA2014 禁止这种写法。
4. 长度不受信任，或者结果要活过当前方法。

</details>

练习：[StackAlloc](../../../exercises/ch04/StackAlloc.cs)。
