class Solution {
public:
    int maxSum(vector<int>& nums, int k) {
        int sum = 0;
        int best = INT_MIN;
        for (int hi = 0; hi < nums.size(); hi++) {
            int lo = max(hi - k + 1, 0);
            trace.range("window", nums, lo, hi);
            sum += nums[hi];
            if (hi >= k) sum -= nums[hi - k];
            if (hi >= k - 1) best = max(best, sum);
        }
        return best;
    }
};
