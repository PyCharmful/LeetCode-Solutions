using static System.Console;

string s = "a##c";
string t = "#a#c";
// a##c#a#c
// c
var sol = new Solution();
WriteLine(sol.BackspaceCompare(s, t));

public class Solution {
    public bool BackspaceCompare(string s, string t) {
        var stack = new Stack<char>();
        string combined = s + t;
        foreach(char c in combined)
        {
            while(stack.Count > 0 && c == '#')
            {
                stack.Pop();
            }
            if (c != '#') stack.Push(c);
        }
        string total1 = string.Concat(stack)[..(stack.Count / 2)];
        string total2 = string.Concat(stack)[(stack.Count / 2)..];
        return total1 == total2;
    }
}



// public class Solution {
//     public bool BackspaceCompare(string s, string t) {
//         var stack1 = new Stack<char>();
//         var stack2 = new Stack<char>();
//         foreach(char c in s)
//         {
//             if (stack1.Count > 0 && c == '#')
//             {
//                 stack1.Pop();
//                 continue;
//             }
//             if (c == '#') continue;
//             else stack1.Push(c);
//         }
//         foreach(char c in t)
//         {
//             if (stack2.Count > 0 && c == '#')
//             {
//                 stack2.Pop();
//                 continue;
//             }
//             if (c == '#') continue;
//             else stack2.Push(c);
//         }
//         return string.Concat(stack1) == string.Concat(stack2);
//     }
// }