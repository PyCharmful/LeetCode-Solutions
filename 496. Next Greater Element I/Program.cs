using static System.Console;
int[] nums1 = new int[] { 1,3,5,2,4 }; 
int[] nums2 = new int[] { 6,5,4,3,2,1,7 }; 
var sol = new Solution();
foreach(int c in sol.NextGreaterElement(nums1, nums2))
{
    WriteLine(c);
}
public class Solution {
    public int[] NextGreaterElement(int[] nums1, int[] nums2) {
        var dict = new Dictionary<int, int>();
        var stack = new Stack<int>();
        foreach(int c in nums2)
        {
            while(stack.Count > 0 && c > stack.Peek())
            {
                dict[stack.Pop()] = c;
            }
            stack.Push(c);
        }
        int[] total = new int[nums1.Length];
        for(int i = 0; i < nums1.Length; i++)
        {
            total[i] = dict.TryGetValue(nums1[i], out int value) ? value : -1;
        }
        return total;
    }
}

// public class Solution {
//     public int[] NextGreaterElement(int[] nums1, int[] nums2) {
//         var stacktotal = new Stack<int>();
//         for (int i = 0; i < nums1.Length; i++)
//         {
//             var index = nums2.IndexOf(nums1[i]);
//             int[] arr3 = nums2[index..].Where(x => x > nums2[index]).ToArray();
//             int totalNum = arr3.FirstOrDefault(x => arr3[index] != x);
//             if(index < nums2.Length && arr3.Length != 0)
//             {
//                 stacktotal.Push(totalNum);
//             }
//             else stacktotal.Push(-1);
//         }
//         return stacktotal.Reverse().ToArray();
//     }
// }
