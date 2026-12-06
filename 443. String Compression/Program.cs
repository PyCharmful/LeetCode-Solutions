using static System.Console;
char[] chars = new char[] { 'a','a','b','b','c','c','c'};
var sol = new Solution();
WriteLine(sol.Compress(chars));
public class Solution {
    public int Compress(char[] chars) {
        // Если массив пустой, возвращаем 0
        if (chars.Length == 0) return 0;

        int write = 0; // Куда записываем результат
        int read = 0;  // Откуда читаем исходные данные

        while (read < chars.Length) {
            char currentChar = chars[read];
            int counter = 0;

            // Считаем, сколько раз подряд встречается текущий символ
            while (read < chars.Length && chars[read] == currentChar) {
                read++;
                counter++;
            }

            // 1. Записываем сам символ
            chars[write] = currentChar;
            write++;

            // 2. Если символ повторялся больше 1 раза, записываем его количество
            if (counter > 1) {
                // Превращаем число в строку (например, 12 в "12") 
                // и посимвольно записываем в массив
                foreach (char digit in counter.ToString()) {
                    chars[write] = digit;
                    write++;
                }
            }
        }

        // Возвращаем новую длину сжатой строки.
        // LeetCode сам отрежет массив до этого размера.
        return write; 
    }
}

// 'a','a','b','b','c','c','c'
// 'a'