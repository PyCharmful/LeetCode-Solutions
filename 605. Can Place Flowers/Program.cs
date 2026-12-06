using System.Security.AccessControl;
using static System.Console;
int[] flowerbed = new int[] { 1,0,0,0,1 };
var sol = new Solution();
WriteLine(sol.CanPlaceFlowers(flowerbed, 1));
public class Solution {
    public bool CanPlaceFlowers(int[] flowerbed, int n) {
        int[] totalArr = new int[] { 0 };
        flowerbed = flowerbed.Concat([0]).ToArray();
        totalArr = totalArr.Concat(flowerbed).ToArray();

        for (int i = 1; i < totalArr.Length - 1; i++)
        {
            if (totalArr[i - 1] == 0 && totalArr[i + 1] == 0 && totalArr[i] == 0)
            {
                totalArr[i] = 1;
                n--;
            }
        }
        return n <= 0;
    }
}