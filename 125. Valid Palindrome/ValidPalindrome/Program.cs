using System.Data.SqlTypes;
using System.Security.AccessControl;

Solution sol = new Solution();
string s = "`l;`` 1o1 ??;l`";
Console.WriteLine(sol.IsPalindrome(s));
public class Solution
{
    public bool IsPalindrome(string s)
    {
        if (String.IsNullOrWhiteSpace(s))
        {
            return true;
        }
        char[] chars = s.ToLower().ToArray();
        var newArr = chars.Where(x => x == IsValid(x)).Select(x => x);
        string compare1 = new string(newArr.ToArray());
        string compare2 = new string(newArr.Reverse().ToArray());
        if (compare1 == compare2)
        {
            return true;
        }
        return false;
    }
    public char IsValid(char h)
    {
        if (Char.IsPunctuation(h) || Char.IsWhiteSpace(h))
        {
            return '0';
        }
        return h;
    }
}