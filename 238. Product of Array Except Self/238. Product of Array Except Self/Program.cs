using static System.Console;
int[] array = new int[] { 1, 2, 3, 4 };
var sol = new Solution();
WriteLine(sol.ProductExceptSelf(array));
public class Solution
{
    public int[] ProductExceptSelf(int[] nums)
    {
        int[] result = Enumerable.Repeat(1, nums.Length).ToArray();
        int prefix = 1;
        for (int i = 0; i < nums.Length; i++)
        {
            result[i] *= prefix;
            prefix *= nums[i];
        }
        int postfix = 1;
        for (int i = nums.Length - 1; i >= -0; i--)
        {
            result[i] *= postfix;
            postfix *= nums[i];
        }
        return result;
    }
}