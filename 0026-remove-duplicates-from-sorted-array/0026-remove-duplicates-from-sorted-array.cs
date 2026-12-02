public class Solution {
    public int RemoveDuplicates(int[] nums) {
        if (nums.Length == 0) return 0;

        int i = 0;

        for (int j = 1; j < nums.Length; j++) {
            if (nums[j] != nums[i]) {
                i++;
                nums[i] = nums[j];
            }
        }

        // int[] result = new int[i + 1];
        // Array.Copy(nums, result, i + 1);

        // return (i + 1, result);
        return i + 1;
    }
}
