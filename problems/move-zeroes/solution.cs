public class Solution {
    public void MoveZeroes(int[] nums) {
        // Everything before `write` is non-zero and in its original order.
        int write = 0;
        for (int read = 0; read < nums.Length; read++) {
            if (nums[read] != 0) {
                (nums[write], nums[read]) = (nums[read], nums[write]);
                write++;
            }
        }
    }
}
