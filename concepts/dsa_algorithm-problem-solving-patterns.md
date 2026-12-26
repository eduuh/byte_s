---
title: Solving new problems
summary: Five steps for a problem I haven't seen before, worked on a character counter.
image: /images/covers/concepts-dsa-algorithm-problem-solving-patterns.webp
imageLight: /images/covers/concepts-dsa-algorithm-problem-solving-patterns.light.webp
published: false
---

An algorithm is a process, or a set of steps, to accomplish a certain task. Almost everything you do in programming involves one.

The hard part is a problem I haven't seen before. There are five steps, and three of them happen before I write any code:

1. Understand the problem.
2. Explore concrete examples.
3. Break it down.
4. Solve it, or solve a simpler one.
5. Look back and refactor.

## 1. Understand the problem

I ask myself five questions:

1. Can I restate the problem in my own words?
2. What are the inputs?
3. What should come out?
4. Can I work out the outputs from the inputs? Do I have enough information?
5. How should I label the important pieces of data?

It sounds like too much for a small problem. Try it on one anyway:

> Write a function that takes two numbers and returns their sum.

1. "Implement addition."
2. Two numbers. Are they integers, or floats too? Could they be too large for the number type?
3. A number. Or does somebody want a string back?
4. Usually. What happens if only one number is passed?
5. `num1`, `num2` and `sum`.

One line of code. It still had plenty to ask about.

## 2. Explore examples

Examples help you understand the problem. Later they're your sanity check that the solution works how it should.

Start simple. Then try something more complex, then empty input, and then the invalid input that somebody will pass in sooner or later whether you planned for it or not.

Here's the problem for the rest of this note:

> Write a function that takes a string and returns the count of each character in it.

- `"Edwin"` should give `{ e: 1, d: 1, w: 1, i: 1, n: 1 }`. So does case matter? I'll say no.
- `"My phone number is 18877"` raises two more. Do we count numbers? Do we count spaces?
- `""` needs an answer too. An empty object, or an error?

Three examples, four decisions. The question didn't mention any of them.

## 3. Break it down

Write the steps as comments before you write the code:

```js
function charCount(str) {
  // make an object to return at the end
  // loop over the string, for each character...
  //   if it's a letter or number and already a key, add one to its count
  //   if it's a letter or number and not a key, add it with a count of 1
  //   if it's something else (space, period, etc.) don't do anything
  // return the object
}
```

This forces you to think about the code before you write it, and it catches the misunderstandings while you don't have to worry about syntax as well.

## 4. Solve it, or simplify

If you can solve it, solve it. If you can't, solve a simpler one:

1. Find the core difficulty in what you're trying to do.
2. Ignore it for now.
3. Write the simplified solution.
4. Bring the difficulty back in.

For `charCount` I'd ignore case and punctuation first, and count everything:

```js
function charCount(str) {
  const result = {};
  for (const char of str) {
    result[char] = (result[char] || 0) + 1;
  }
  return result;
}
```

<!-- run
console.log(charCount('Edwin'));
-->

That works, and it's wrong. `"Edwin"` comes back with a capital `E`. Now the difficulty goes back in:

```js
function charCount(str) {
  const result = {};
  for (const char of str.toLowerCase()) {
    if (/[a-z0-9]/.test(char)) {
      result[char] = (result[char] || 0) + 1;
    }
  }
  return result;
}
```

<!-- run
console.log(charCount('Edwin'));
console.log(charCount('My phone number is 18877'));
-->

## 5. Look back and refactor

It's tempting to stop when it works. These are the questions I ask first:

- Can I check the result?
- Can I get to the result differently?
- Can I understand the solution at a glance?
- Can I use the result or the method for some other problem?
- Can I improve the performance?
- Can I think of other ways to refactor?
- How have other people solved it?

On `charCount`, the regex is the part I'd question. It only knows English letters, so the `é` in `"café"` is thrown away. Whether that's a bug goes back to step 1.

The steps come from George Polya's book, How to Solve It.
