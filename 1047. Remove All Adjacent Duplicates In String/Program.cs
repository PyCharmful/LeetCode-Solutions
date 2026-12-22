using System.Text;
using static System.Console;

string s = "abbaca";
var sol = new Solution();
WriteLine(sol.RemoveDuplicates(s));

public class Solution {
    public string RemoveDuplicates(string s) {
        var stack = new Stack<char>();
        foreach(char c in s)
        {
            if(stack.Count > 0 && c == stack.Peek())
            {
                stack.Pop();
                continue;
            }
            stack.Push(c);
        }
        return new string(stack.ToArray().Reverse().ToArray());
    }
}