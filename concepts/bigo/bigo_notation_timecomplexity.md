---
title: Big O and time complexity
summary: Big O is fuzzy counting made formal. What the common curves look like, and the rules I use to simplify them.
image: /images/covers/concepts-bigo-bigo-notation-timecomplexity.webp
imageLight: /images/covers/concepts-bigo-bigo-notation-timecomplexity.light.webp
published: false
---

Previous: [Big O, the idea](./bigO_introduction.md)

Counting every operation in a function is slow, and nobody needs the exact number. Big O is a way of formalizing fuzzy counting. It lets us say how the runtime of an algorithm grows as the input grows.

In these notes I use it for the worst case.

## How the curves compare

This is roughly how much work each one does as `n` goes from 1 to 5:

| n        | 1   | 2   | 3   | 4   | 5   |
| -------- | --- | --- | --- | --- | --- |
| O(1)     | 1   | 1   | 1   | 1   | 1   |
| O(log n) | 0   | 1   | 1.6 | 2   | 2.3 |
| O(n)     | 1   | 2   | 3   | 4   | 5   |
| O(n²)    | 1   | 4   | 9   | 16  | 25  |
| O(2ⁿ)    | 2   | 4   | 8   | 16  | 32  |

O(1) stays flat. O(log n) grows very slowly. O(n) grows in step with the input. O(n²) and O(2ⁿ) blow up. At `n = 20`, O(n²) is 400 and O(2ⁿ) is over a million.

## O(1)

```js
function addUpTo(n) {
  return (n * (n + 1)) / 2; // 1 multiplication, 1 addition, 1 division
}
```

<!-- run
console.log('addUpTo(100) =', addUpTo(100));
-->

```cs
long addUpTo(long n) {
  return n * (n + 1) / 2; // 1 multiplication, 1 addition, 1 division
}
```

<!-- run
Console.WriteLine($"addUpTo(100) = {addUpTo(100)}");
-->

<!-- output
addUpTo(100) = 5050
-->

Three operations, whatever `n` is.

## O(n)

```js
function addUpTo(n) {
  let total = 0;
  for (let i = 1; i <= n; i++) {
    total += i;
  }
  return total;
}
```

<!-- run
console.log('addUpTo(100) =', addUpTo(100));
-->

```cs
long addUpTo(long n) {
  long total = 0;
  for (long i = 1; i <= n; i++) {
    total += i;
  }
  return total;
}
```

<!-- run
Console.WriteLine($"addUpTo(100) = {addUpTo(100)}");
-->

<!-- output
addUpTo(100) = 5050
-->

Two loops, one after the other, are also O(n):

```js
function countUpAndDown(n) {
  // Count up from 1 to n
  for (let i = 1; i <= n; i++) {
    console.log(i);
  }

  // Count down from n - 1 to 1
  for (let i = n - 1; i >= 1; i--) {
    console.log(i);
  }
}
```

<!-- run
countUpAndDown(5);
-->

```cs
void countUpAndDown(int n) {
  // Count up from 1 to n
  for (int i = 1; i <= n; i++) {
    Console.WriteLine(i);
  }

  // Count down from n - 1 to 1
  for (int i = n - 1; i >= 1; i--) {
    Console.WriteLine(i);
  }
}
```

<!-- run
countUpAndDown(5);
-->

<!-- output
1
2
3
4
5
4
3
2
1
-->

That's about 2n steps, and the 2 gets dropped.

## O(n²)

Put one loop inside the other and it changes. For every `i`, the inner loop runs all the way through again.

```js
function printAllPairs(n) {
  for (let i = 0; i < n; i++) {
    for (let j = 0; j < n; j++) {
      console.log(`(${i}, ${j})`);
    }
  }
}
```

<!-- run
printAllPairs(3);
-->

```cs
void printAllPairs(int n) {
  for (int i = 0; i < n; i++) {
    for (int j = 0; j < n; j++) {
      Console.WriteLine($"({i}, {j})");
    }
  }
}
```

<!-- run
printAllPairs(3);
-->

<!-- output
(0, 0)
(0, 1)
(0, 2)
(1, 0)
(1, 1)
(1, 2)
(2, 0)
(2, 1)
(2, 2)
-->

## Simplifying

Constants don't matter:

- O(2n) becomes O(n)
- O(500) becomes O(1)
- O(13n²) becomes O(n²)

Smaller terms don't matter either:

- O(1000n + 50) becomes O(n)
- O(n² + 5n + 1000) becomes O(n²)

## Shorthands

Working it out line by line gets complicated. Four shorthands cover most of it:

1. Arithmetic is constant.
2. Assigning a variable is constant.
3. Reading an array element by index, or an object property by key, is constant.
4. A loop costs its length times whatever happens inside it.

## The one that catches people

There's a loop here, so it looks like O(n):

```js
function logAtMost5(n) {
  const limit = Math.min(n, 5);
  for (let i = 1; i <= limit; i++) {
    console.log(i);
  }
}
```

<!-- run
console.log('n = 3');
logAtMost5(3);
console.log('n = 1000');
logAtMost5(1000);
-->

```cs
void logAtMost5(int n) {
  int limit = Math.Min(n, 5);
  for (int i = 1; i <= limit; i++) {
    Console.WriteLine(i);
  }
}
```

<!-- run
Console.WriteLine("n = 3");
logAtMost5(3);
Console.WriteLine("n = 1000");
logAtMost5(1000);
-->

<!-- output
n = 3
1
2
3
n = 1000
1
2
3
4
5
-->

It's O(1). The loop never runs more than five times. Always ask what happens when `n` gets bigger, and here the answer is nothing.

## What it won't tell you

Dropping constants hides them. Two O(n) functions can be far apart on a real machine, and for a small input an O(n²) one can win. When two solutions have the same Big O, go back to the timer.

Next: [space complexity](./bigo_notation_spacecomplexity.md)
