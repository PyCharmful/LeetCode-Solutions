using System.Collections.Generic;
using System;
using System.ComponentModel.DataAnnotations;
namespace Top
{
    class Program
    {
        static void Main()
        {
            int[] nums = new int[] { 1, 1, 1, 2, 2, 3 };
            int k = 2;
            var sol = new Solution();
            int[] fds = sol.TopKFrequent(nums, k);
        }
    }
    public class Solution
    {
        public int[] TopKFrequent(int[] nums, int k)
        {
            int wi = 1;
            Array.Sort(nums);
            Dictionary<int, int> counter = new Dictionary<int, int>();
            for (int i = 0; i < nums.Length; i++)
            {
                if (!counter.ContainsKey(nums[i]))
                {
                    counter.Add(nums[i], wi);
                }
                else counter[nums[i]]++;
            }
            return counter.OrderByDescending(x => x.Value).Take(k).Select(x => x.Key).ToArray();
        }
    }
}