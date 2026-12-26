---
title: How C programs use memory
summary: Where a C variable lives, who cleans it up, and how that leads to arrays, linked lists and Big O.
image: /images/covers/concepts-bigo-bigo.webp
imageLight: /images/covers/concepts-bigo-bigo.light.webp
id: datastructures
aliases: []
tags: []
area: ""
project: ""
published: false
---

Before any data structure, you need to know where a C program puts things. A variable can live in three places, and the difference is mostly about when it goes away.

## Three kinds of memory

**Static and global.** The memory is allocated when the program starts and stays until it terminates. Every function can reach a global. A static variable inside a function lives just as long, but only that function can see it.

**Automatic, on the stack.** These are the variables you declare inside a function. They're created when the function is called, and they're gone when it returns.

**Dynamic, on the heap.** You ask for this memory and you release it. A pointer holds its address. It exists until you free it, and if you forget, it stays.

|           | Scope                                      | Lifetime                    |
| --------- | ------------------------------------------ | --------------------------- |
| Global    | The entire file, or more with `extern`     | Lifetime of the application |
| Static    | The function it's declared in              | Lifetime of the application |
| Automatic | The block it's declared in                 | Until the function returns  |
| Dynamic   | Wherever there's a pointer to that memory  | Until the memory is freed   |

## Main memory

Memory is divided into bytes, and every byte has its own address. The addresses are linear. They start at 0 and count up.

To keep the numbers small I pretend main memory is one 64 KB segment, that an `int` takes 2 bytes, and that a `float` takes 4. Your laptop has gigabytes and its `int` is almost certainly 4 bytes. The picture is the same.

A program divides that segment into sections: code, stack and heap.

## What the stack does

<!-- tabs -->

```js
function fun2() {
    let x = 5;
    let y = 6;
}

function fun() {
    let x = 3;
    let y = 4;

    fun2();
}

function main() {
    let x = 1;
    let y = 2;

    fun();
}

main();
```

<!-- debug -->

```c
void fun2() {
    int x = 5;
    int y = 6;
}

void fun() {
    int x = 3;
    int y = 4;

    fun2();
}

int main() {
    int x = 1;   // 2 bytes
    float y = 2; // 4 bytes

    fun();
    return 0;
}
```

```cs
void fun2() {
    int x = 5;
    int y = 6;
}

void fun() {
    int x = 3;
    int y = 4;

    fun2();
}

void main() {
    int x = 1;
    float y = 2;

    fun();
}

main();
```

The code goes into the code section and the CPU starts executing it. Then the stack goes to work:

1. `main` gets a stack frame, with its `x` and `y` inside.
2. `main` calls `fun`. A frame for `fun` goes on top.
3. `fun` calls `fun2`. Another frame goes on top of that.
4. `fun2` returns and its frame is deleted. Control goes back to `fun`.
5. `fun` returns and its frame is deleted. Control goes back to `main`.

There are three variables called `x` here, and they never collide. Each one lives in its own frame. The compiler works out how big each frame is.

<!-- only js -->

JavaScript doesn't show you any of this. The engine decides where each `x` is kept. The calls still stack up in the same order.

<!-- /only -->

The heap doesn't clean up after itself like that.

<!-- only cpp -->

You get to it through a pointer, and nothing comes off until you say so.

<!-- /only -->

<!-- only js cs -->

You get to it through a reference. A garbage collector comes by later and frees what your program can't reach any more.

<!-- /only -->

## Physical and logical data structures

A physical data structure stores the data in memory. There are two:

1. An [array](../../datastructures/array/array.md) is one block. It can live on the stack or on the heap.
2. A linked list is a collection of nodes, usually on the heap. Each node stores a reference to the next one, or `NULL`.

A logical data structure is about the discipline you use to access the data. Stacks, queues, trees, graphs and hash tables are all logical, and you build each one out of arrays, linked lists or both.

## What is an abstract data type?

An abstract data type (ADT) is two things: how the data is represented, and which operations you can do on it.

An integer is one already. In my 2-byte world the representation is 16 bits, with one bit telling you the sign. The operations are `+`, `-`, `*`, `/`, `%`, `++` and `--`. You use them all day without thinking about the bits. That's the abstract part. The implementation is hidden.

With OOP we can create our own. Take a list:

```
list  -> 8, 3, 4, 6, 40, 20
index -> 0, 1, 2, 3, 4,  5
```

It needs space for the elements (an array or a linked list), a capacity and a size. Then it needs operations:

- `add(x)` puts `x` at the end.
- `add(index, x)` puts it in the middle. An array has to shift everything after it.
- `remove(index)` has to shift too, the other way.
- `search(key)` finds it.

Whoever uses the list never sees the shifting. They do pay for it, which is where Big O comes in.

## Big O, the short version

Good code is readable and it scales. Readable you can judge by looking. For scaling, a timer gives you an idea, but it depends on the laptop you ran it on. Big O asks how the number of operations grows as the number of inputs grows.

From best to worst:

| Big O      | Name        | Where you see it                                        |
| ---------- | ----------- | ------------------------------------------------------- |
| O(1)       | Constant    | No loop over the input                                  |
| O(log n)   | Logarithmic | Searching sorted data, like binary search               |
| O(n)       | Linear      | One loop through `n` items                              |
| O(n log n) | Log linear  | Efficient sorting                                       |
| O(n²)      | Quadratic   | Two nested loops, comparing every element to every other |
| O(2ⁿ)      | Exponential | Recursion that branches twice at every step             |
| O(n!)      | Factorial   | Every ordering of the elements                          |

Swapping two numbers is O(1):

```js
function swap(pair) {
  const temp = pair[0]; // 1
  pair[0] = pair[1];    // 1
  pair[1] = temp;       // 1
  // f(n) = 3, drop the constant, O(1)
}
```

<!-- run
const pair = [1, 2];
console.log('before:', pair);
swap(pair);
console.log('after: ', pair);
-->

```c
void swap(int *x, int *y) {
  int temp;
  temp = *x; // 1
  *x = *y;   // 1
  *y = temp; // 1
  // f(n) = 3, drop the constant, O(1)
}
```

<!-- run
#include <stdio.h>
{{code}}
int main() {
  int x = 1, y = 2;
  printf("before: x = %d, y = %d\n", x, y);
  swap(&x, &y);
  printf("after:  x = %d, y = %d\n", x, y);
}
-->

<!-- output
before: x = 1, y = 2
after:  x = 2, y = 1
-->

```cs
void swap(ref int x, ref int y) {
  int temp;
  temp = x; // 1
  x = y;    // 1
  y = temp; // 1
  // f(n) = 3, drop the constant, O(1)
}
```

<!-- run
int x = 1, y = 2;
Console.WriteLine($"before: x = {x}, y = {y}");
swap(ref x, ref y);
Console.WriteLine($"after:  x = {x}, y = {y}");
-->

<!-- output
before: x = 1, y = 2
after:  x = 2, y = 1
-->

<!-- only js -->

A JavaScript function gets copies of your numbers, so it can't swap two variables for you. This one swaps two slots of an array.

<!-- /only -->

Two nested loops are O(n²):

```c
void add(int n) {
  int i, j;

  for (i = 0; i < n; i++) {   // checked n + 1 times
    for (j = 0; j < n; j++) { // checked n(n + 1) times
      // do something
    }
  }
  // the inner check runs n(n + 1) = n² + n times, O(n²)
}
```

What costs time is operations, comparisons, looping and calls to other functions. What costs space is variables, data structures, function calls and allocations.

## Four rules

1. Take the worst case.
2. Remove the constants. Iterating through half a collection is still O(n).
3. Different inputs get different variables. Loop over `a` and then over `b`, and it's O(a + b). Nest them and it's O(a \* b).
4. Drop the non-dominant terms. O(n² + n) is O(n²).

The [Big O cheat sheet](https://www.bigocheatsheet.com/) has the costs for each data structure. The longer version of this section starts at [Big O, the idea](./bigO_introduction.md).

Next: [recursion](../../algorithms/recursion/recursion.md)
