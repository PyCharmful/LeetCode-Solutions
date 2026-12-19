using static System.Console;

int[] arr = new int[] { 73,74,75,71,69,72,76,73 };
var sol = new Solution();
foreach(int c in sol.DailyTemperatures(arr))
{
    Write(c + " ");
}

public class Solution {
    public int[] DailyTemperatures(int[] temperatures) {
        // Стек для индексов ожидающих дней
        var stack = new Stack<int>();
        // Массив для записи интервалов между днями
        var total = new int[temperatures.Length];
        for(int c = 0; c < temperatures.Length; c++)
        {
            while(stack.Count > 0 && temperatures[stack.Peek()] < temperatures[c])
            {
                var index = stack.Peek();
                total[index] = c - index;
                stack.Pop();
            }
            stack.Push(c);
        }
        return total.ToArray();
    }
}