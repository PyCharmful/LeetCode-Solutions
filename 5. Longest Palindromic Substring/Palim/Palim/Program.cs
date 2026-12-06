using System.Collections.Generic;
using System;

namespace Palim
{
    class Program
    {
        static void Main()
        {
            string palim = Console.ReadLine();
            var sol = new Solution();
            string total = sol.LongestPalindrome(palim);
            Console.WriteLine(total);
        }
    }
    public class Solution
    {
        public string LongestPalindrome(string s)
        {
            if (s.Length < 2)
            {
                return s;
            }
            int startIn = 0;
            int maxi = 1;
            for (int i = 0; i < s.Length; i++)
            {
                int len1 = Center(s, i, i);
                int len2 = Center(s, i, i + 1);
                int totalLen = Math.Max(len1, len2);
                if (totalLen >= maxi)
                {
                    maxi = totalLen;
                    startIn = i - (totalLen - 1) / 2;
                }
            }
            return s.Substring(startIn, maxi);
        }
        public int Center(string s, int left, int right)
        {
            while (left >= 0 && right < s.Length && s[left] == s[right])
            {
                left--;
                right++;
            }
            int ls = left + 1;
            int rs = right - 1;
            return rs - ls + 1;
        }
    }
}
