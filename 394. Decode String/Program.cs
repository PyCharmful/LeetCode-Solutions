using System.Text;
using static System.Console;

string s = "3[a]2[bc]";
var sol = new Solution();
WriteLine(sol.DecodeString(s));

public class Solution {
    public string DecodeString(string s) {
        var stack = new Stack<(string prev, int repeat)>();
        var current = new StringBuilder();
        int num = 0;
        foreach(char c in s)
        {
            if (char.IsDigit(c))
            {
                num = int.Parse(string.Concat(Convert.ToString(num), c));
            }
            else if (c == '[')
            {
                stack.Push((current.ToString(), num));
                current.Clear();
                num = 0;
            }
            else if(c == ']')
            {
                var (prev, repeat) = stack.Pop();
                var decoded = new StringBuilder(prev);
                for (int i = 0; i < repeat; i++)
                {
                    decoded.Append(current);
                }
                current = decoded;
            }
            else
            {
                current.Append(c);
            }
        }
        return current.ToString();
    }
}