using static System.Console;

string s = "(]";
var sol = new Solution();
WriteLine(sol.IsValid(s));
public class Solution {
    public bool IsValid(string s) {
    var stack = new Stack<char>();
        var dict = new Dictionary<char, char>
        {
            [')'] = '(',
            [']'] = '[',
            ['}'] = '{',
        };
        foreach(char c in s)
        {
            if(stack.Count > 0 && dict.ContainsKey(c) && dict[c] == stack.Peek())
            {
                stack.Pop();
                continue;
            }
            stack.Push(c);
        }
        return stack.Count == 0;
    }
}