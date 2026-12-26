---
title: Logarithms for Big O
summary: How many times can you halve it before you reach 1? That count is the log in O(log n).
image: /images/covers/concepts-bigo-bigo-logarithms.webp
imageLight: /images/covers/concepts-bigo-bigo-logarithms.light.webp
published: false
---

Previous: [space complexity](./bigo_notation_spacecomplexity.md)

Real complexities aren't always as simple as O(1), O(n) and O(n²). Logarithms show up more often than we might want to accept.

## What is a logarithm?

A logarithm answers one question. To what power do I raise the base to get this number?

`log₂(8) = 3` because `2³ = 8`.

| Expression       | Because      | In words                    |
| ---------------- | ------------ | --------------------------- |
| `log₂(8) = 3`     | `2³ = 8`     | 2 raised to 3 is 8          |
| `log₁₀(1000) = 3` | `10³ = 1000` | 10 raised to 3 is 1000      |
| `log₁₀(1) = 0`    | `10⁰ = 1`    | 10 raised to 0 is 1         |

For code, I find it easier to think in divisions. The logarithm of a number is roughly how many times you can divide it by the base before you get to 1 or less.

Take 8 and keep halving. 8, 4, 2, 1. Three divisions, so `log₂(8)` is 3.

## In code

```js
console.log(Math.log2(8)); // 3
console.log(Math.log10(1000)); // 3
console.log(Math.log(1)); // 0, the natural log
```

<!-- run -->

```cs
Console.WriteLine(Math.Log2(8)); // 3
Console.WriteLine(Math.Log10(1000)); // 3
Console.WriteLine(Math.Log(1)); // 0, the natural log
```

<!-- run -->

<!-- output
3
3
0
-->

Watch the last one. It uses base _e_, about 2.718, not base 10.

In Big O you'll see a bare `log n` with no base. Changing the base only multiplies the result by a constant, and we drop constants.

## Who cares?

O(log n) time is great. Go from a thousand items to a million and the halvings only go from about 10 to about 20.

It turns up in a few places:

- Binary search on a sorted array is O(log n), because every step throws half of it away.
- Efficient sorting, like merge sort, is O(n log n).
- Some recursion uses O(log n) space. A recursive binary search is one, with one stack frame per halving.

Not all recursion does. If each call only takes one off `n`, you get `n` frames.
