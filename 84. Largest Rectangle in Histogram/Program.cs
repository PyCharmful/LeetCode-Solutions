using static System.Console;

int[] heights = new int[] { 2, 1, 5, 6, 2, 3 };
WriteLine(new Solution().LargestRectangleArea(heights));

public class Solution {
    public int LargestRectangleArea(int[] heights) {
        var stack = new Stack<int>();
        int maxArea = 0;

        for (int i = 0; i <= heights.Length; i++)
        {
            int currentHeight = i == heights.Length ? 0 : heights[i];

            while (stack.Count > 0 && heights[stack.Peek()] > currentHeight)
            {
                int height = heights[stack.Pop()];
                int width = stack.Count == 0 ? i : i - stack.Peek() - 1;
                maxArea = Math.Max(maxArea, height * width);
            }

            if (i < heights.Length)
            {
                stack.Push(i);
            }
        }

        return maxArea;
    }
}
