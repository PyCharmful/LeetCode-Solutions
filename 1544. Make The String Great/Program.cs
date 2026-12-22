using static System.Console;

string s = "leEeetcode";
var h = new Solution();
WriteLine(h.MakeGood(s));
public class Solution {
    public string MakeGood(string s) {
        var stack = new Stack<char>();
        foreach(char c in s)
        {
            if(stack.Count > 0 && Math.Abs((int)stack.Peek() - (int)c) == 32)
            {
                stack.Pop();
            }
            else stack.Push(c);
        }
        return new string(stack.ToArray().Reverse().ToArray());
    }
}