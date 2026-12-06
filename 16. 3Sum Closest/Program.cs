using static System.Console;

int[] nums = new[] { 1, 1, 1, 0 };
var sol = new Solution();
WriteLine(sol.ThreeSumClosest(nums, -100));
public class Solution {
    public int ThreeSumClosest(int[] nums, int target) {
        int totalSum = (int)Math.Pow(10, 6);
        int difference = (int)Math.Pow(10, 6);
        Array.Sort(nums);
        for (int i = 0; i < nums.Length - 2; i++)
        {
            int left = i + 1;
            int right = nums.Length - 1;
            while (left < right)
            {
                int curSum = nums[left] + nums[right] + nums[i];
                if (Math.Abs(curSum - target) < difference)
                {
                    totalSum = curSum;
                    difference = Math.Abs(curSum - target);
                }
                if (curSum > target)
                {
                    right--;
                }
                else if (curSum < target)
                {
                    left++;
                }
                else
                {
                    return totalSum;
                }
            }
        }
        return totalSum;
    }
}