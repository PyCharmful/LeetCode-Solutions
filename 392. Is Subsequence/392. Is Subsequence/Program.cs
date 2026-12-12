using static System.Console;

string s = "aaaaaa";
string t = "bbaaaa";
var sol = new Solution();
WriteLine(sol.IsSubsequence(s, t));
public class Solution {
    public bool IsSubsequence(string s, string t)
    {
        if (string.IsNullOrEmpty(s) || string.IsNullOrEmpty(t)) return false;
        int p1 = 0, p2 = 0;
        while (p2 < t.Length)
        {
            if (s[p1] == t[p2])
            {
                p1++;
                p2++;
            }
            else p2++;
            if (p1 >= s.Length) return true;
        }
        return false;
    }
}