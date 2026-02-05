using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Program
    {
        //1
        static int find_max(int[] numbers)
        {
            int max_number = numbers[0];
            for (int i = 1; i < numbers.Count(); i++)
            {
                if (numbers[i] > max_number)
                {
                    max_number = numbers[i];
                }
            }
            return max_number;
        }

        //2
        static int sum_range(int start, int end)
        {
            int sum = 0;
            for (int i = start; i <= end; i++)
            {
                sum += i;
            }
            return sum;
        }

        static List<int> MergeSortedLists(List<int> list1, List<int> list2)
        {
            List<int> List1 = new List<int>(list1);
            List<int> List2 = new List<int>(list2);

            for (int i = 0; i < List1.Count; i++)
            {
                List2.Add(List1[i]);
            }

            for (int i = 0; i < List2.Count - 1; i++)
            {
                for (int j = 0; j < List2.Count - 1 - i; j++)
                {
                    if (List2[j] > List2[j + 1])
                    {
                        (List2[j], List2[j + 1]) = (List2[j + 1], List2[j]);
                    }
                }
            }

            return List2;
        }

        public static List<int> FindUniqueElements(List<int> nums)
        {
            Dictionary<int, int> count = new Dictionary<int, int>();
            List<int> result = new List<int>();

            foreach (int num in nums)
            {
                if (count.ContainsKey(num))
                    count[num]++;
                else
                    count[num] = 1;
            }

            foreach (var pair in count)
            {
                if (pair.Value == 1)
                    result.Add(pair.Key);
            }

            return result;
        }

        static void Main(string[] args)
        {
            //1
            int[] numbers = new int[4] { 1, 3, 4, 5 };
            Console.WriteLine(find_max(numbers));
            //2
            Console.WriteLine($"2. Сумма от 1 до 5: {sum_range(1, 5)}");
            //3
            List<int> list1 = new List<int> { 1, 3, 5 };
            List<int> list2 = new List<int> { 2, 4, 6 };
            List<int> list = MergeSortedLists(list1, list2);
            Console.WriteLine($"3. Объединенный список: [{string.Join(", ", list)}]");

            var nums = new List<int> { 1, 2, 2, 3, 4, 4, 5 };
            var uniqueElements = FindUniqueElements(nums);

            Console.WriteLine("Уникальные элементы: " + string.Join(", ", uniqueElements));
        }
    }
}
