---
title: Maximum Sum Subarray of Size K
difficulty: Easy
tags: [array, sliding-window]
leetcode: https://leetcode.com/problems/maximum-average-subarray-i/
---

Given an integer array `nums` and an integer `k`, return the largest sum of any `k` elements that sit next to each other.

`k` is at least 1 and never larger than the array.

**Example:** for `nums = [2, 1, 5, 1, 3, 2]` and `k = 3`, the answer is `9`, from `[5, 1, 3]`.

Neighbouring windows share all but two elements, so there is no need to add each one up from scratch. The linked LeetCode problem asks for the average instead of the sum.
