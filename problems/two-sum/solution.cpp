class Solution {
public:
    vector<int> twoSum(vector<int>& nums, int target) {
        // Each number seen so far, with its index.
        unordered_map<int, int> seen;
        for (int i = 0; i < nums.size(); i++) {
            int need = target - nums[i];
            if (seen.count(need)) return {seen[need], i};
            seen[nums[i]] = i;
        }
        return {};
    }
};
