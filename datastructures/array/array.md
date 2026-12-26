---
title: Arrays
summary: Side by side in memory, counted from 0. Reading any element is cheap, and the front is the expensive end.
image: /images/covers/datastructures-array-array.webp
imageLight: /images/covers/datastructures-array-array.light.webp
id: array
aliases: []
tags: []
area: ""
project: ""
---

An array is a linear collection of elements in contiguous memory. Every element has the same type, and the index starts at 0.

That's what makes it fast. If every element is the same size and they all sit side by side, then finding the address of any one of them is a small sum:

```
address of a[i] = address of a[0] + i * sizeof(element)
```

So `a[5]` costs the same as `a[5000]`. No walking.

```js
const a = [2, 4, 6, 8];

console.log(a[2]);     // 6
console.log(a.length); // 4
```

<!-- run -->

```cpp
int a[4] = {2, 4, 6, 8};

std::cout << a[2] << "\n";                     // 6
std::cout << sizeof(a) / sizeof(a[0]) << "\n"; // 4
```

<!-- run
#include <iostream>
int main() {
{{code}}
}
-->

<!-- output
6
4
-->

```cs
int[] a = { 2, 4, 6, 8 };

Console.WriteLine(a[2]);     // 6
Console.WriteLine(a.Length); // 4
```

<!-- run -->

<!-- output
6
4
-->

<!-- only js -->

JavaScript bends the definition. One array can hold a number, a string and an object, and the engine decides how to store them. I still think of it as one block with numbered slots.

<!-- /only -->

## Can it grow?

<!-- only js -->

Yes. A JavaScript array grows when you push to it, and you never say how big it is.

<!-- /only -->

<!-- only cpp -->

Not a plain one. The size is fixed when you declare it. You can change the elements, but you can't add a fifth one to `a`. For that I'd use `std::vector`.

<!-- /only -->

<!-- only cs -->

Not a plain one. The size is fixed when you create it. You can change the elements, but you can't add a fifth one to `a`. For that I'd use `List<T>`.

<!-- /only -->

```js
const list = [2, 4, 6, 8];

list.push(10);   // at the end
list.unshift(0); // at the start
```

<!-- run
console.log(list.join(' '));
-->

```cpp
std::vector<int> list = {2, 4, 6, 8};

list.push_back(10);           // at the end
list.insert(list.begin(), 0); // at the start
```

<!-- run
#include <iostream>
#include <vector>
int main() {
{{code}}
for (int x : list) std::cout << x << " ";
std::cout << "\n";
}
-->

<!-- output
0 2 4 6 8 10
-->

```cs
var list = new List<int> { 2, 4, 6, 8 };

list.Add(10);      // at the end
list.Insert(0, 0); // at the start
```

<!-- run
Console.WriteLine(string.Join(" ", list));
-->

<!-- output
0 2 4 6 8 10
-->

You get `0 2 4 6 8 10`. The two lines don't cost the same.

## What each operation costs

Arrays are ordered, and the order comes at a cost for some of the operations.

| Operation           | JavaScript         | C++ `std::vector`  | C# `List<T>`         | Big O      |
| ------------------- | ------------------ | ------------------ | -------------------- | ---------- |
| Access by index     | `a[i]`             | `a[i]`             | `a[i]`               | O(1)       |
| Insert at the end   | `push`             | `push_back`        | `Add`                | O(1)       |
| Remove at the end   | `pop`              | `pop_back`         | `RemoveAt(Count - 1)` | O(1)       |
| Insert at the start | `unshift`          | `insert(begin(), x)` | `Insert(0, x)`     | O(n)       |
| Remove at the start | `shift`            | `erase(begin())`   | `RemoveAt(0)`        | O(n)       |
| Search              | `indexOf`          | `std::find`        | `IndexOf`            | O(n)       |
| Sort                | `sort`             | `std::sort`        | `Sort`               | O(n log n) |

The start is the expensive end. Put something at index 0 and every other element needs a new index, whether the array holds ten things or ten million.

`sort` is the one to remember. It costs more than anything else in the table.

<!-- only cpp cs -->

The O(1) at the end is an average. When the spare room runs out, the list moves to a bigger block and copies everything across, so that one insert is O(n).

<!-- /only -->

<!-- only js -->

The other methods visit the elements one by one, so they're O(n) too: `concat`, `slice`, `splice`, `forEach`, `map`, `filter` and `reduce`. For `forEach` and friends that also assumes the callback does constant work. Put an O(n) search inside a `map` and you've written O(n²).

These are the textbook costs. A JavaScript engine can do better in some cases, and I wouldn't design around that.

<!-- /only -->

## Things to watch

<!-- only js -->

`a[4]` is one past the end, and JavaScript gives you `undefined`. No error. The bug shows up later, somewhere else.

`sort` compares numbers as text unless you tell it not to. `[10, 9, 1].sort()` gives you `1, 10, 9`. Pass `(x, y) => x - y`.

<!-- /only -->

<!-- only cpp -->

C++ doesn't check the index. `a[4]` compiles, and it reads memory that isn't yours.

A string literal carries one extra character. `char name[] = "Edwin"` has 6 elements, not 5, because C++ adds a null terminator, `'\0'`, at the end. Build the array one character at a time and you have to add it yourself.

<!-- /only -->

<!-- only cs -->

C# checks the index every time. `a[4]` compiles, then throws an `IndexOutOfRangeException` when it runs. I'd take that over reading the wrong memory.

<!-- /only -->
