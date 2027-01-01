using static System.Console;

int[] asteroids = new int[] { 10,2,-5 };
var sol = new Solution();
foreach(var c in sol.AsteroidCollision(asteroids))
{
    Write(c + " ");
}

public class Solution {
    public int[] AsteroidCollision(int[] asteroids) {
        var stack = new Stack<int>();
        foreach(var c in asteroids)
        {
            int current = c;
            while (stack.Count > 0 && ( stack.Peek() > 0 && current < 0 ) )
            {
                if (stack.Peek() > Math.Abs(current))
                {
                    current = 0;
                }
                else if (stack.Peek() < Math.Abs(current))
                {
                    stack.Pop();
                }
                else
                {
                    stack.Pop();
                    current = 0;
                } 
            }
            if (current != 0)
            {
                stack.Push(c);
            }
        }
        return stack.Reverse().ToArray();
    }
}

// public class Solution {
//     public int[] AsteroidCollision(int[] asteroids) {
//         var stack = new Stack<int>();
//         foreach(var c in asteroids)
//         {
//             if (stack.Count == 0 || ( (stack.Peek() > 0 && c > 0) || (stack.Peek() < 0 && c < 0) ) )
//             {
//                 stack.Push(c);
//             }
//             else
//             {
//                 bool alive = true;
//                 while (stack.Count > 0 && ( stack.Peek() > 0 && ( (stack.Peek() < 0 && c > 0) || (stack.Peek() > 0 && c < 0) ) ) )
//                 {
//                     int last = stack.Peek();
//                     if (last > Math.Abs(c))
//                     {
//                         alive = false;
//                         break;
//                     }
//                     else if (last < Math.Abs(c))
//                     {
//                         stack.Pop();
//                     }
//                     else
//                     {
//                         stack.Pop();
//                         alive = false;
//                         break;
//                     } 
//                 }
//                 if (alive) stack.Push(c); 
//             }
//         }
//         return stack.Reverse().ToArray();
//     }
// }