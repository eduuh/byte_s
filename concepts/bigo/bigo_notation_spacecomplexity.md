---
title: Space complexity
summary: The same Big O notation, counting memory instead of steps.
image: /images/covers/concepts-bigo-bigo-notation-spacecomplexity.webp
imageLight: /images/covers/concepts-bigo-bigo-notation-spacecomplexity.light.webp
published: false
---

Previous: [time complexity](./bigo_notation_timecomplexity.md)

Big O works for memory too. Here it says how the space an algorithm uses changes with the input `n`.

I ignore the space the input itself takes. The array was there before my function ran. What I'm counting is what the function adds, and the full name for that is auxiliary space.

## Rules of thumb

- Most primitives (booleans, numbers, `undefined`, `null`) take constant space.
- A string takes O(n) space, where `n` is its length.
- Reference types are O(n) too, where `n` is the length of the array or the number of keys in the object.

## Example

```js
function addUpTo(n) {
  let total = 0; // first variable
  for (let i = 1; i <= n; i++) { // second variable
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
  long total = 0; // first variable
  for (long i = 1; i <= n; i++) { // second variable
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

Make `n` as big as you like. We still only have two variables, `total` and `i`, so this is O(1) space.

It's O(n) time, though. The two are counted separately, and one doesn't predict the other.

This one does grow:

```js
function double(numbers) {
  const result = [];
  for (const number of numbers) {
    result.push(number * 2);
  }
  return result;
}
```

<!-- run
console.log('double([1, 2, 3]) =', double([1, 2, 3]));
-->

```cs
List<int> doubleAll(int[] numbers) {
  var result = new List<int>();
  foreach (int number in numbers) {
    result.Add(number * 2);
  }
  return result;
}
```

<!-- run
Console.WriteLine($"doubleAll([1, 2, 3]) = [{string.Join(", ", doubleAll([1, 2, 3]))}]");
-->

<!-- output
doubleAll([1, 2, 3]) = [2, 4, 6]
-->

Every number that goes in puts one more in `result`. That's O(n) space.

Next: [logarithms](./bigo_logarithms.md)
