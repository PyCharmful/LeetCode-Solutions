using static System.Console;
int[] arr = new int[] { 20,100,10,12,5,13 };
var sol = new Solution();
WriteLine(sol.IncreasingTriplet(arr));
public class Solution {
    public bool IncreasingTriplet(int[] nums) {
        int mi = int.MaxValue, mid = int.MaxValue;
        foreach(int num in nums) {
            if (num > mid) return true;
            if (num <= mi)
                mi = num;
            else
                mid = num;
        }
        return false;
    }
}