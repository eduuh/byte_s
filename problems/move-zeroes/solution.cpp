class Solution {
public:
    void moveZeroes(vector<int>& nums) {
        // Everything before `write` is non-zero and in its original order.
        int write = 0;
        for (int read = 0; read < nums.size(); read++) {
            if (nums[read] != 0) {
                swap(nums[write], nums[read]);
                write++;
            }
        }
    }
};
