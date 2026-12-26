---
title: Recursion
summary: A function that calls itself, the condition that stops it, and what it costs on the stack.
image: /images/covers/algorithms-recursion-recursion.webp
imageLight: /images/covers/algorithms-recursion-recursion.light.webp
id: recursion
aliases: []
tags: []
area: ""
project: ""
published: false
---

A recursive function is a function that calls itself. The part that's easy to get wrong is making it stop.

Every recursion needs a base condition. That's the check that ends it. Leave it out and the function keeps calling itself until the stack runs out of room and the program crashes.

```js
function fun(n) {
  if (n > 0) {
    console.log(n);
    fun(n - 1);
  }
}
```

<!-- run
fun(3);
-->

```c
void fun(int n) {
  if (n > 0) {
    printf("%d ", n);
    fun(n - 1);
  }
}
```

<!-- run
#include <stdio.h>
{{code}}
int main() {
  fun(3);
}
-->

<!-- output
3 2 1
-->

```cs
void fun(int n) {
  if (n > 0) {
    Console.Write($"{n} ");
    fun(n - 1);
  }
}
```

<!-- run
fun(3);
-->

<!-- output
3 2 1
-->

`fun(3)` prints 3, then 2, then 1. The base condition is `n > 0`. When `n` gets to 0 the `if` fails, nothing else is called, and it all unwinds.

The `n - 1` matters as much as the `if`. Each call has to move closer to the base condition.

## How do you trace a recursive function?

As a tree. Each call goes under the one that made it:

```
fun(3)
├── prints 3
└── fun(2)
    ├── prints 2
    └── fun(1)
        ├── prints 1
        └── fun(0)
            └── stops
```

Read it top to bottom and you get the output in order.

Now move the line that prints below `fun(n - 1)`. Each call has to wait for the one under it before it prints, so the same tree gives you 1, then 2, then 3. Try that one on paper, then press Edit and check.

## What it does to the stack

Every call gets its own stack frame with its own `n`. No frame can leave until the call it made returns, so at the deepest point `fun(3)`, `fun(2)`, `fun(1)` and `fun(0)` are all on the stack together.

That's `n + 1` frames, which is O(n) space. A loop that prints the same numbers uses O(1). For this function I'd write the loop.

## Time complexity and the recurrence relation

Call the time for `n` T(n). One call does a constant amount of work and then makes a call with `n - 1`:

```
T(n) = T(n - 1) + 1
T(0) = 1
```

That's the recurrence relation. Unroll it and you add 1 for every step down to 0:

```
T(n) = T(n - 1) + 1
     = T(n - 2) + 2
     = T(0) + n
     = n + 1
```

O(n) time as well.
