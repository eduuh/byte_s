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

```c
int a[4] = {2, 4, 6, 8};

printf("%d\n", a[2]);                      // 6
printf("%zu\n", sizeof(a) / sizeof(a[0])); // 4
```

<!-- run
#include <stdio.h>
int main() {
{{code}}
}
-->

<!-- output
6
4
-->

```js
const a = [2, 4, 6, 8];

console.log(a[2]);     // 6
console.log(a.length); // 4
```

<!-- run -->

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

<!-- only c -->

No. The size is fixed when you declare it. You can change the elements, but you can't add a fifth one to `a`.

What you can do is declare more room than you need and count how much of it you've used. That's the version below. The array has 6 slots, and `size` says how many are real.

When you can't guess the room up front, ask for the block with `malloc` and get a bigger one with `realloc`. It might move the whole block to a new address, and you have to `free` it when you're done.

<!-- /only -->

<!-- only cs -->

Not a plain one. The size is fixed when you create it. You can change the elements, but you can't add a fifth one to `a`. For that I'd use `List<T>`.

<!-- /only -->

```c
int list[6] = {2, 4, 6, 8};
int size = 4;

list[size] = 10; // at the end
size++;

for (int i = size; i > 0; i--) { // at the start
  list[i] = list[i - 1];
}
list[0] = 0;
size++;
```

<!-- run
#include <stdio.h>
int main() {
{{code}}
for (int i = 0; i < size; i++) printf("%d ", list[i]);
printf("\n");
}
-->

<!-- output
0 2 4 6 8 10
-->

```js
const list = [2, 4, 6, 8];

list.push(10);   // at the end
list.unshift(0); // at the start
```

<!-- run
console.log(list.join(' '));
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

You get `0 2 4 6 8 10`. The two inserts don't cost the same.

<!-- only c -->

C makes you write the difference out. The end is one assignment. The start is a loop that moves every element one slot over, last one first. Start from the front instead and you copy the 2 over everything.

<!-- /only -->

## What each operation costs

Arrays are ordered, and the order comes at a cost for some of the operations.

| Operation           | C                    | JavaScript | C# `List<T>`          | Big O      |
| ------------------- | -------------------- | ---------- | --------------------- | ---------- |
| Access by index     | `a[i]`               | `a[i]`     | `a[i]`                | O(1)       |
| Insert at the end   | `a[size++] = x`      | `push`     | `Add`                 | O(1)       |
| Remove at the end   | `size--`             | `pop`      | `RemoveAt(Count - 1)` | O(1)       |
| Insert at the start | a loop, or `memmove` | `unshift`  | `Insert(0, x)`        | O(n)       |
| Remove at the start | a loop, or `memmove` | `shift`    | `RemoveAt(0)`         | O(n)       |
| Search              | a loop               | `indexOf`  | `IndexOf`             | O(n)       |
| Sort                | `qsort`              | `sort`     | `Sort`                | O(n log n) |

The start is the expensive end. Put something at index 0 and every other element needs a new index, whether the array holds ten things or ten million.

`sort` is the one to remember. It costs more than anything else in the table.

<!-- only c -->

The O(1) at the end assumes there's a free slot. When there isn't, `realloc` may have to copy everything to a bigger block, so that one insert is O(n). Double the room each time and it averages out to O(1). Grow it by one slot each time and every insert can cost you a copy.

```c
int size = 4;
int room = 4;
int *list = (int *)malloc(room * sizeof(int));
for (int i = 0; i < size; i++) {
  list[i] = 2 * i + 2;
}
int *other = (int *)malloc(sizeof(int)); // right after list

if (size == room) { // full
  room = room * 2;
  list = (int *)realloc(list, room * sizeof(int));
}
list[size] = 10;
size++;
```

<!-- run
#include <stdio.h>
#include <stdlib.h>
int main() {
{{code}}
for (int i = 0; i < size; i++) printf("%d ", list[i]);
printf("\n");
free(list);
}
-->

<!-- output
2 4 6 8 10
-->

Step through it and watch the address of `list`. `other` sits right behind it, so there's no room to grow and `realloc` copies all four values to a new block. Delete the `other` line and run it again. Now `list` can stay where it is and nothing gets copied. You don't get to pick, so always keep the pointer that `realloc` returns.

The C standard doesn't say how fast `qsort` has to be. O(n log n) is what I'd expect from it, and nobody promised it.

<!-- /only -->

<!-- only cs -->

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

<!-- only c -->

C doesn't check the index. `a[4]` compiles, and it reads memory that isn't yours.

`sizeof(a) / sizeof(a[0])` only works where you declared `a`. Pass the array to a function and what arrives is a pointer to the first element. On a 64-bit machine the pointer is 8 bytes and an `int` is 4, so the same sum gives you 2. It doesn't matter how long the array is. Pass the length along with it.

A string literal carries one extra character. `char name[] = "Edwin"` has 6 elements, not 5, because C adds a null terminator, `'\0'`, at the end. Build the array one character at a time and you have to add it yourself.

<!-- /only -->

<!-- only cs -->

C# checks the index every time. `a[4]` compiles, then throws an `IndexOutOfRangeException` when it runs. I'd take that over reading the wrong memory.

<!-- /only -->
