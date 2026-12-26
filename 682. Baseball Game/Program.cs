using static System.Console;

string[] ops = new string[] { "5","-2","4","C","D","9","+","+" };
var sol = new Solution();
WriteLine(sol.CalPoints(ops));

public class Solution {
    public int CalPoints(string[] operations) {
        var stack = new Stack<int>();
        foreach(string c in operations)
        {
            if (stack.Count > 0 &&  ( c == "+" || c == "C" || c == "D") )
            {
                if (c == "+")
                {
                    int curVal = stack.Peek();
                    int secVal = stack.FirstOrDefault(x => x != curVal);
                    stack.Push(curVal + secVal);
                }
                else if (c == "D")
                {
                    stack.Push(stack.Peek() * 2);
                }
                else
                {
                    stack.Pop();
                }
            }
            else stack.Push(Convert.ToInt32(c));
        }
        return stack.Sum();
    }
}