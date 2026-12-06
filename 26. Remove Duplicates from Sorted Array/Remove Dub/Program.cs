using static System.Console;

int[] nums = new int[] { 0,0,1,1,1,2,2,3,3,4 };
var sol = new Solution();
WriteLine(sol.RemoveDuplicates(nums));

public class Solution {
    public int RemoveDuplicates(int[] nums) {
        int dublicate = 0;
        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[dublicate] != nums[i])
            {
                nums[++dublicate] = nums[i];
            }
        }
        return dublicate + 1;
    }
}
