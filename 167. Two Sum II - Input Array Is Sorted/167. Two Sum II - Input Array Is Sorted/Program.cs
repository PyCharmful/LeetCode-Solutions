using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Console;
int[] numbers = new int[] { 5, 25, 75 };
Solution sol = new Solution();
int[] total = sol.TwoSum(numbers, 100);
foreach(int c in total)
{
    Write(c + " ");
}
public class Solution
{
    public int[] TwoSum(int[] numbers, int target)
    {
        int left = 0;
        int right = numbers.Length - 1;
        while (left < right)
        {
            if (numbers[left] + numbers[right] == target)
            {
                return new int[] { left + 1, right + 1 };
            }
            if (numbers[left] + numbers[right] > target)
            {
                right--;
            }
            else left++;
        }
        return new int[] { 0 };
    }
}
// return new int[] { left + 1, right + 1 };