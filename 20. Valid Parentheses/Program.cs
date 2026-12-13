using static System.Console;

string s = "()";
var sol = new Solution();
WriteLine(sol.IsValid(s));
public class Solution {
    public bool IsValid(string s) {
        var stringToStack = new Stack<char>();
        var dict = new Dictionary<char, char>
        {
            [')'] = '(',
            ['}'] = '{',
            [']'] = '[',
        };
        foreach(char i in s)
        {
            if (dict.ContainsKey(i))
            {
                if ( stringToStack.Count == 0 || 
                    stringToStack.Peek() != dict[i] )
                {
                    return false;
                }
                stringToStack.Pop();
            }
            else
            {
                stringToStack.Push(i);
            }
        }
        return stringToStack.Count == 0;
    }
}