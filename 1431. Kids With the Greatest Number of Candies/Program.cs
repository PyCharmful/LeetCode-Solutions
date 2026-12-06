using static System.Console;
int[] candies = new int[] { 4,2,1,1,2 };
var sol = new Solution();
WriteLine(sol.KidsWithCandies(candies, 1));
public class Solution {
    public IList<bool> KidsWithCandies(int[] candies, int extraCandies) {
        IList<bool> boolList = new List<bool>();
        for (int i = 0; i < candies.Length; i++)
        {
            if (candies[i] + extraCandies >= candies.Max())
            {
                boolList.Add(true);
            }
            else boolList.Add(false);
        }
        return boolList;
    }
}