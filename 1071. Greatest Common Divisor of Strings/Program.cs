using static System.Console;

string str1 = "ABABAB", str2 = "ABAB";
var sol = new Solution();
WriteLine(sol.GcdOfStrings(str1, str2));
public class Solution {
    public string GcdOfStrings(string str1, string str2) {
        string shortest = ( str1.Length < str2.Length ) ? str1 : str2;
        for (int i = shortest.Length; i > 0; i--)
        {
            string prefix = shortest.Substring(0, i);
            if (isDividor(prefix, str1) && isDividor(prefix, str2))
            {
                return prefix;
            }
        }
        return "";
    }
    public bool isDividor(string str, string target)
    {
        int krat = target.Length % str.Length;
        string total = null;
        int howmuch  = 0;
        if (krat == 0)
        {
            howmuch = target.Length / str.Length;
        }
        else return false;
        for(int i = 0; i < howmuch; i++)
        {
            total = string.Concat(total, str);
        }
        return total == target;
    }
}


// string divider = null;
//         List<string> splittedString = new List<string>();
//         if (str2.Length % 2 == 0)
//         {
//             divider = str2.Substring(0, str2.Length / 2);
//         }
//         else
//         {
//             divider = str2;
//         }
//         for (int i = 0; i < str1.Length;)
//         {
//             splittedString.Add(str1.Substring(i, divider.Length));
//             i += divider.Length;
//         }
//         foreach(string c in splittedString)
//         {
//             if (c != divider)
//             {
//                 return "";
//             }
//         }
//         return divider;




// for (int k = 1; k < c1.Length; k++)
//         {
//             if (c1[0] != c1[k])
//             {
//                 continue;
//             }
//             else return c1.Substring(0, k);
//         }
//         return c1;


// for (int k = 1; k < c1.Length; k++)
//         {
//             if (c1[left] != c1[k])
//             {
//                 continue;
//             }
//             else
//             {
//                 splittedString.Add(c1[left..k]);
//                 left = k;
//             } 
//         }
//         if (left == 0) splittedString.Add(c1);
//         if (splittedString.Distinct().ToArray().Length != 1)
//         {
//             return "";
//         }
//         return splittedString.Distinct().ToArray()[0];