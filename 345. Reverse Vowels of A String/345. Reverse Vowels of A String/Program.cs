using static System.Console;
using System.Text;

string s = "IceCreAm";
var sol = new Solution();
WriteLine(sol.ReverseVowels(s));
public class Solution
{
    public string ReverseVowels(string s)
    {
        //string copyS = s.ToLower();
        var copyT = new StringBuilder(s);

        int left = 0;
        int right = s.Length - 1;
        while (left < right)
        {
            if (s.ToLower()[left] == 'a' || s.ToLower()[left] == 'e' || s.ToLower()[left] == 'i' || s.ToLower()[left] == 'o' || s.ToLower()[left] == 'u')
            {
                if (s.ToLower()[right] == 'a' || s.ToLower()[right] == 'e' || s.ToLower()[right] == 'i' || s.ToLower()[right] == 'o' || s.ToLower()[right] == 'u')
                {
                    char temp;
                    temp = s[left];
                    copyT[left] = copyT[right];
                    copyT[right] = temp;
                    right--;
                }
                else
                {
                    right--;
                    continue;
                }
            }
            left++;
        }
        return copyT.ToString();
    }
}