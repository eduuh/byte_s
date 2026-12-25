public class Solution {
    public int MaxSum(int[] nums, int k) {
        int sum = 0;
        int best = int.MinValue;
        for (int hi = 0; hi < nums.Length; hi++) {
            int lo = Math.Max(hi - k + 1, 0);
            Trace.Range("window", nums, lo, hi);
            sum += nums[hi];
            if (hi >= k) sum -= nums[hi - k];
            if (hi >= k - 1) best = Math.Max(best, sum);
        }
        return best;
    }
}
