// LeetCode 3. Longest Substring Without Repeating Characters
using System;
using System.Collections.Generic;
namespace stringer
{
    class Program
    {
        static void Main()
        {
            string s = Console.ReadLine();
            Solution n = new Solution();
            Console.WriteLine(n.LengthOfLongestSubstring(s));
        }
    }
    public class Solution
    {
        public int LengthOfLongestSubstring(string s)
        {
            int left = 0;
            int maxi = 0;
            List<char> chars = new List<char>();
            for (int right = 0; right < s.Length; right++)
            {
                while (chars.Contains(s[right]))
                {
                    chars.Remove(s[left]);
                    left++;
                }
                chars.Add(s[right]);
                maxi = Math.Max(maxi, right - left + 1);
            }
            return maxi;
        }
    }
}