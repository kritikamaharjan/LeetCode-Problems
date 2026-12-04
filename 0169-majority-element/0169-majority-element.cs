public class Solution {
    public int MajorityElement(int[] nums) {
        int n = nums.Length;
        for (int i = 0; i < nums.Length; i++){
            int count = 0;
            for (int j = 0; j < nums.Length; j++){
                if (nums[i] == nums[j]){
                    count++;
                }
            }
            if(count > n/2){
                return nums[i];
            }
        }
        return -1;
    }
}