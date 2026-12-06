using static System.Console;

string word1 = "abc", word2 = "pqr";
var sol = new Solution();
WriteLine(sol.MergeAlternately(word1, word2));

public class Solution {
    public string MergeAlternately(string word1, string word2) {
        string total = "";
        int j = 0;
        for (int i = 0; i < Math.Max(word1.Length, word2.Length); i++)
        {
            if (i < word1.Length)
            {
                total = string.Concat(total, word1[i]);
            }
            while (j < word2.Length)
            {
                total = string.Concat(total, word2[j]);
                j++;
                break;
            }
        }
        return total.Trim();
    }
}