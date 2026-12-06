using System.Globalization;

int[] containers = new[] { 1, 8, 6, 2, 5, 4, 8, 3, 7 };
var sol = new Solution();
Console.WriteLine(sol.MaxArea(containers));
public class Solution {
    public int MaxArea(int[] height)
    {
        int maxArea = 0;
        int left = 0;
        int right = height.Length - 1;
        while (left < right)
        {
            if (Math.Min(height[left], height[right]) * (right - left) > maxArea)
            {
                maxArea = Math.Min(height[left], height[right]) * (right - left);
            }
            if (height[left] < height[right])
            {
                left++;
            }
            else right--;
        }
        return maxArea;
    }
}
//  | (right - i) >= lengthMax