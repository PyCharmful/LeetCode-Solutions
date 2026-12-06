int[] nums = new int[] { -1, 0, 1, 2, -1, -4 };
var sol = new Solution();
sol.ThreeSum(nums);
public class Solution
{
    public IList<IList<int>> ThreeSum(int[] nums)
    {
        var result = new List<IList<int>>();

        // 1. Сортируем массив. Без этого метод двух указателей не сработает.
        Array.Sort(nums);

        // 2. Идем по массиву. Останавливаемся за 2 элемента до конца,
        // так как нужны еще left и right.
        for (int i = 0; i < nums.Length - 2; i++)
        {

            // Оптимизация: если текущее число больше 0, то и все остальные больше.
            // Сумма трех положительных чисел не может быть 0.
            if (nums[i] > 0) break;

            // Пропускаем дубликаты для первого числа, чтобы не было повторов в ответе
            if (i > 0 && nums[i] == nums[i - 1]) continue;

            int left = i + 1;
            int right = nums.Length - 1;

            while (left < right)
            {
                int sum = nums[i] + nums[left] + nums[right];

                if (sum == 0)
                {
                    // Нашли нужную тройку!
                    result.Add(new List<int> { nums[i], nums[left], nums[right] });

                    // Пропускаем дубликаты для left и right
                    while (left < right && nums[left] == nums[left + 1]) left++;
                    while (left < right && nums[right] == nums[right - 1]) right--;

                    // Сдвигаем оба указателя дальше
                    left++;
                    right--;
                }
                else if (sum < 0)
                {
                    // Сумма слишком маленькая, нужно увеличить -> двигаем left вправо
                    left++;
                }
                else
                {
                    // Сумма слишком большая, нужно уменьшить -> двигаем right влево
                    right--;
                }
            }
        }

        return result;
    }
}












//public class Solution
//{
//    public IList<IList<int>> ThreeSum(int[] nums)
//    {
//        int first = 0;
//        int second = nums.Length - 1;
//        var total = new Dictionary<int, IList<int>>();
//        while (first < second)
//        {
//            for (int i = first + 1; i < second; i++)
//            {
//                if (nums[first] + nums[second] + nums[i] == 0 && ((first != second) && (second != i) && (first != i)))
//                {
//                    if (!total.ContainsKey(i))
//                    {
//                        total.Add(i, new List<int>());
//                        int[] toAdd = new int[] { nums[first], nums[second], nums[i] };
//                        Array.Sort(toAdd);
//                        if (!total.Values.Contains(toAdd.ToList()))
//                        {
//                            total[i].Add(toAdd[0]);
//                            total[i].Add(toAdd[1]);
//                            total[i].Add(toAdd[2]);
//                        }
//                    }
//                }
//            }
//            second--;
//        }
//        return total.Values.ToList();
//    }
//}