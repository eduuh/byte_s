---
title: Arrays in C++
summary: Same type, side by side in memory, counted from 0. The rest follows from that.
image: /images/covers/datastructures-array-array.webp
imageLight: /images/covers/datastructures-array-array.light.webp
id: array
aliases: []
tags: []
area: ""
project: ""
---

A C++ array is a linear collection of elements in contiguous memory. Every element has the same type, and the index starts at 0.

That's what makes it fast. If every element is the same size and they all sit side by side, then finding the address of any one of them is a small sum:

```
address of a[i] = address of a[0] + i * sizeof(element)
```

So `a[5]` costs the same as `a[5000]`. No walking.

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

## Things to watch

The size of a plain array is fixed when you declare it. You can change the elements, but you can't add a fifth one to `a`. For that I'd use `std::vector`.

C++ doesn't check the index either. `a[4]` compiles, and it reads memory that isn't yours.

A string literal carries one extra character. `char name[] = "Edwin"` has 6 elements, not 5, because C++ adds a null terminator, `'\0'`, at the end. Build the array one character at a time and you have to add it yourself.
