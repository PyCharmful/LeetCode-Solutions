using static System.Console;

int[] nums = new int[] { 0,1,0,3,12 }; 
var sol = new Solution();
foreach (var num in sol.MoveZeroes(nums))
{
    WriteLine(num);
}
public class Solution {
    public int[] MoveZeroes(int[] nums)
    {
        if (nums.Length == 1) return nums;
        int left = 0;
        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[i] != 0 && nums[left] == 0)
            {
                int temp = nums[left];
                nums[left] = nums[i];
                nums[i] = temp;
            }
            if (nums[left] != 0)
            {
                left++;
            }
        }
        return nums;
    }
}
