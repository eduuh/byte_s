---
title: Big O of JavaScript objects and arrays
summary: What insertion, removal, searching and access cost on each, and why the front of an array is the expensive end.
image: /images/covers/concepts-bigo-bigo-js-array-object-analysis.webp
imageLight: /images/covers/concepts-bigo-bigo-js-array-object-analysis.light.webp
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

Arrays are ordered, and the order comes at a cost for some of the operations.

| Operation                         | Big O |
| --------------------------------- | ----- |
| Access by index                   | O(1)  |
| Insertion or removal at the end   | O(1)  |
| Insertion or removal at the start | O(n)  |
| Searching                         | O(n)  |

The start is the expensive end. Put something at index 0 and every other element needs a new index, whether the array holds ten things or ten million.

That's the whole difference between `push` and `unshift`:

| Method                                | Big O      |
| ------------------------------------- | ---------- |
| `push`, `pop`                         | O(1)       |
| `shift`, `unshift`                    | O(n)       |
| `concat`, `slice`, `splice`           | O(n)       |
| `forEach`, `map`, `filter`, `reduce`  | O(n)       |
| `sort`                                | O(n log n) |

`sort` is the one to remember. It costs more than anything else in the table. The O(n) for `forEach` and friends also assumes the callback does constant work. Put an O(n) search inside a `map` and you've written O(n²).

These are the textbook costs. A JavaScript engine can do better in some cases, and I wouldn't design around that.
