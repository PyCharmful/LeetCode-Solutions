using static System.Console;

int[] nums = new int[] { 3,1,3,4,3 };
var sol = new Solution();
WriteLine(sol.MaxOperations(nums, 6));
public class Solution {
    public int MaxOperations(int[] nums, int k) {
        Array.Sort(nums);
        int counter = 0;
        int left = 0;
        int right = nums.Length - 1;
        while (left < right)
        {
            
            if (nums[left] + nums[right] == k)
            {
                counter++;
                left++;
                right--;
                continue;
            }
            if (nums[left] + nums[right] > k)
            {
                right--;
            }
            else left++;
        }
        return counter;
    }
}

// public class Solution {
//     public int MaxOperations(int[] nums, int k) {
//         Array.Sort(nums);
//         var nums = nums.ToList();
//         int counter = 0;
//         int left = 0;
//         int right = nums.Count - 1;
//         while (left < right)
//         {
            
//             if (nums[left] + nums[right] == k)
//             {
//                 counter++;
//                 nums.RemoveAt(left);
//                 nums.RemoveAt(right - 1);
//                 left = 0; right = nums.Count - 1;
//                 continue;
//             }
//             if (nums[left] + nums[right] > k)
//             {
//                 right--;
//             }
//             else left++;
//         }
//         return counter;
//     }
// }