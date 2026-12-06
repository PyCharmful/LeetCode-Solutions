using static System.Console;
using System.Text;
namespace Zigzag
{
    class Program
    {
        static void Main()
        {
            string s = ReadLine();
            int num = int.Parse(ReadLine());
            var total = new Solution();
            string st = total.Convert(s, num);
            WriteLine(st);
        }
    }
    public class Solution
    {
        public string Convert(string s, int numRows)
        {
            int krest = numRows - 2;
            int col = 0;
            int indexCur = 0;
            char[,] wordArr = new char[numRows, s.Length];
            int lineCurrent = 0;
            if (numRows == 1 || numRows >= s.Length) return s;
            while (indexCur < s.Length)
            {
                for (int i = 0; i < numRows; i++)
                {
                    if (indexCur >= s.Length) break;
                    wordArr[i, col] = s[indexCur];
                    lineCurrent = i;
                    indexCur++;
                }
                col++; 
                for (int n = 0; n < krest; n++)
                {
                    if (indexCur >= s.Length) break;
                    wordArr[lineCurrent - 1 - n, col] = s[indexCur];
                    indexCur++;
                    col++;
                }
            }
            StringBuilder total = new StringBuilder();
            for (int i = 0; i < wordArr.GetLength(0); i++)
            {
                for (int j = 0; j < wordArr.GetLength(1); j++)
                {
                    if (wordArr[i, j] == '\0')
                    {
                        continue;
                    }
                    total.Append(wordArr[i, j]);
                }
            }
            return total.ToString();
        }
    }
}