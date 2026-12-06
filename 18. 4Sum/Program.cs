using static System.Console;
int[] nums = new[] { 1000000000,1000000000,1000000000,1000000000 };
var sol = new Solution();
WriteLine(sol.FourSum(nums, 0));
public class Solution {
    public IList<IList<int>> FourSum(int[] nums, int target) {
        Array.Sort(nums);
        List<IList<int>> totalList = new List<IList<int>>();
        for (int i = 0; i < nums.Length - 3; i++)
        {
            if (i > 0 && nums[i] == nums[i - 1])
            {
                continue;
            }
            for(int j = i + 1; j < nums.Length - 2; j++)
            {
                if (j > i + 1 && nums[j] == nums[j - 1])
                {
                    continue;
                }
                int left = j + 1;
                int right = nums.Length - 1;
                while (left < right)
                {
                    if ((long)nums[i] + (long)nums[j] + (long)nums[left] +(long) nums[right] > target)
                    {
                        right--;
                    }
                    else if ((long)nums[i] + (long)nums[j] + (long)nums[left] + (long)nums[right] < target)
                    {
                        left++;
                    }
                    else
                    {
                        totalList.Add(new int[] { nums[i], nums[j], nums[left], nums[right] });
                        left++;
                        while (left < right && nums[left] == nums[left - 1])
                        {
                            left++;
                        }
                    }
                }
            }
        }
        return totalList;
    }
}