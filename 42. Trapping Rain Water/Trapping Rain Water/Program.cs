using static System.Console;
int[] height = new[] { 4, 2, 0, 3, 2, 5 };
Solution sol = new Solution();
WriteLine(sol.Trap(height));
public class Solution
{
    public int Trap(int[] height)
    {
        int left = 0;
        int right = height.Length - 1;
        int valueWater = 0;
        int curMax = 0;
        int indexMax = 0;
        for (int i = 0; i < height.Length; i++)
        {
            if (height[i] == height.Max())
            {
                indexMax = i;
                break;
            }
        }
        while (left < indexMax)
        {
            if (height[left] > curMax)
            {
                curMax = Math.Max(curMax, height[left]);
            }
            else
            {
                valueWater += Math.Max(0, curMax - height[left]);
            }
            left++;
        }
        curMax = height[^1];
        while (right > indexMax)
        {
            if (height[right] > curMax)
            {
                curMax = Math.Max(curMax, height[right]);
            }
            else
            {
                valueWater += Math.Max(0, curMax - height[right]);
            }
            right--;
        }
        return valueWater;
    }
}