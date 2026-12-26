---
title: Big O of JavaScript objects
summary: What insertion, removal, searching and access cost on an object, and which methods visit every key.
image: /images/covers/concepts-bigo-bigo-js-array-object-analysis.webp
imageLight: /images/covers/concepts-bigo-bigo-js-array-object-analysis.light.webp
published: false
---

Objects and arrays both hold a pile of values. The order is what you pay for.

## Objects

I use an object when I don't need ordering, and I do need fast access, insertion and removal.

```js
let instructor = {
  firstName: "Kelly",
  isInstructor: true,
  favoriteNumbers: [1, 2, 3, 4],
};
```

<!-- run
console.log(instructor.firstName);
console.log(Object.keys(instructor));
-->

| Operation | Big O |
| --------- | ----- |
| Insertion | O(1)  |
| Removal   | O(1)  |
| Access    | O(1)  |
| Searching | O(n)  |

Searching means you know the value but not its key, so there's nothing to look up and you have to check them one by one until you find it. Slow.

The methods follow from that:

| Method           | Big O |
| ---------------- | ----- |
| `Object.keys`    | O(n)  |
| `Object.values`  | O(n)  |
| `Object.entries` | O(n)  |
| `hasOwnProperty` | O(1)  |

The first three visit every key. `hasOwnProperty` looks up one.

## Arrays

Arrays keep their elements in order, and you pay for that at the front. What each operation costs is in [Arrays](../../datastructures/array/array.md), next to the same code in C++ and C#.
