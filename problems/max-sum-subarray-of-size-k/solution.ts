function maxSum(nums: number[], k: number): number {
  let sum = 0;
  let best = -Infinity;
  for (let hi = 0; hi < nums.length; hi++) {
    const lo = Math.max(hi - k + 1, 0);
    trace.range('window', nums, lo, hi);
    sum += nums[hi];
    if (hi >= k) sum -= nums[hi - k];
    if (hi >= k - 1) best = Math.max(best, sum);
  }
  return best;
}
