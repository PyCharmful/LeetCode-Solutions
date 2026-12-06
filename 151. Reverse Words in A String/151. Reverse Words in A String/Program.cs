using System.Text;
using static System.Console;
string str = "a good   example";
var sol = new Solution();
WriteLine(sol.ReverseWords(str));
public class Solution {
    public string ReverseWords(string s) {
        string[] total = s.Trim().Split(' ');
        Array.Reverse(total);
        StringBuilder str2 = new StringBuilder();
        for (int c = 0; c < total.Length; c++)
        {
            if (total[c] == "")
                continue;
            str2.Append(total[c] + " ");
        }
        return str2.ToString().Trim();
    }
}