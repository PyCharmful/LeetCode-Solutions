using static System.Console;

string[] tokens = new string[] { "4","13","5","/","+" };
var sol = new Solution();
WriteLine(sol.EvalRPN(tokens));

public class Solution {
    public int EvalRPN(string[] tokens) {
        var stack = new Stack<int>();
        var operators = new List<string>() { "+", "-", "*", "/" };
        foreach(string c in tokens)
        {
            if (stack.Count > 0 && operators.Contains(c))
            {
                switch(c)
                {
                    case "+":
                        {
                            int num1 = stack.Pop();
                            int num2 = stack.Pop();
                            stack.Push(num2 + num1);
                            break;
                        }
                    case "-":
                        {
                            int num1 = stack.Pop();
                            int num2 = stack.Pop();
                            stack.Push(num2 - num1);
                            break;
                        }
                    case "*":
                        {
                            int num1 = stack.Pop();
                            int num2 = stack.Pop();
                            stack.Push(num2 * num1);
                            break;
                        }
                    case "/":
                        {
                            int num1 = stack.Pop();
                            int num2 = stack.Pop();
                            stack.Push(num2 / num1);
                            break;
                        }
                }
            }
            else stack.Push(int.Parse(c));
        }
        return stack.Peek();
    }
}