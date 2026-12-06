using System;
namespace Anagram
{
    class Program
    {
        static void Main()
        {
            string[] strs = new string[] { "eat", "tea", "tan", "ate", "nat", "bat" };
            var sol = new Solution();
            var result = sol.GroupAnagrams(strs);
            Console.WriteLine(result);
        }
    }
    public class Solution
    {
        public IList<IList<string>> GroupAnagrams(string[] strs)
        {
            var dict = new Dictionary<string, IList<string>>();
            for (int i = 0; i < strs.Length; i++)
            {
                char[] arr = strs[i].ToCharArray();
                Array.Sort(arr);
                String sorted = new String(arr);
                if (!dict.ContainsKey(sorted))
                {
                    dict.Add(sorted, new List<String>() { strs[i] });
                }
                else
                {
                    dict[sorted].Add(strs[i]);
                }
            }
            return dict.Values.ToList();
        }
    }
}