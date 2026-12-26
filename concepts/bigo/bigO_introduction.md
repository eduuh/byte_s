---
title: Big O, the idea
summary: Two functions give the same answer. Counting their operations tells you which one to keep, and a stopwatch doesn't.
image: /images/covers/concepts-bigo-bigo-introduction.webp
imageLight: /images/covers/concepts-bigo-bigo-introduction.light.webp
published: false
---

Say we have more than one implementation of the same function. How do we know which one is best? That's what Big O is about.

Take this one:

> Write a function that accepts a string and returns a reversed copy.

You can write that ten different ways. I want a number I can put next to each one, so I can compare them.

## Who cares?

Sometimes nobody. If the input is tiny and the code runs once, pick the readable one and move on. It starts to matter in an interview, or when you're optimizing something real.

It helps in three places:

1. You get exact words for how your code performs.
2. You can talk about the trade-offs between two approaches.
3. When your code slows down or crashes, you can find the part that's inefficient.

## Two ways to add up to n

Suppose we want a function that adds every number from 1 up to and including `n`.

Solution 1 loops:

```js
function addUpTo(n) {
  let total = 0; // accumulator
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
  long total = 0; // accumulator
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

Solution 2 uses the formula:

```js
function addUpTo(n) {
  return (n * (n + 1)) / 2;
}
```

<!-- run
console.log('addUpTo(100) =', addUpTo(100));
-->

```cs
long addUpTo(long n) {
  return n * (n + 1) / 2;
}
```

<!-- run
Console.WriteLine($"addUpTo(100) = {addUpTo(100)}");
-->

<!-- output
addUpTo(100) = 5050
-->

Which is better? First you have to say what better means. Faster? Less memory? More readable?

## Timing it

The simplest test for faster is a timer. My notes have 1.25s for solution 1 and 0.002s for solution 2.

That looks settled, but the numbers move:

- A different machine records a different time.
- The same machine records a different time on the next run.
- For a fast algorithm, the timer may not be precise enough to tell two solutions apart.

So a timer tells you which one won that run, on that laptop. I want something that holds on any laptop.

## Counting operations

Seconds vary too much. The number of simple operations the computer performs doesn't, so count those.

The formula does three:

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

It's three when `n` is 10. It's still three when `n` is a million.

The loop is different:

```js
function addUpTo(n) {
  let total = 0; // 1 assignment
  for (let i = 1; i <= n; i++) { // 1 assignment, n + 1 comparisons, n increments
    total += i; // n additions, n assignments
  }
  return total;
}
```

<!-- run
console.log('addUpTo(100) =', addUpTo(100));
-->

```cs
long addUpTo(long n) {
  long total = 0; // 1 assignment
  for (long i = 1; i <= n; i++) { // 1 assignment, n + 1 comparisons, n increments
    total += i; // n additions, n assignments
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

Counting every operation gets hard, and people will argue about whether `i++` is one or two. It doesn't matter. We're looking at the trend: when `n` grows, the work in the loop grows with it, and the work in the formula doesn't.

I'd ship the formula.

Next: [time complexity](./bigo_notation_timecomplexity.md)
