public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        // Each number seen so far, with its index.
        var seen = new Dictionary<int, int>();
        for (int i = 0; i < nums.Length; i++) {
            int need = target - nums[i];
            if (seen.ContainsKey(need)) return new[] { seen[need], i };
            seen[nums[i]] = i;
        }
        return new int[0];
    }
}
