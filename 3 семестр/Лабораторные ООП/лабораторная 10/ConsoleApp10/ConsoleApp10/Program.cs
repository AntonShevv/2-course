using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;


namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] strings = { "January", "February", "March", "April", "May", "June",
                              "July", "August", "September", "October", "November", "December" };

            int n = 4;

            IEnumerable<string> stringSize = strings
                .Where(month => month.Length == n)
                .Select(month => month);

            Console.WriteLine("Последовательность месяцов с длиной строки равной " + n);

            foreach (string s in stringSize)
            {
                Console.Write(s + ' ');
            }

            IEnumerable<string> autumnAndWinter = strings
                 .Where(month => month == "June" || month == "July" || month == "August" ||
                 month == "December" || month == "January" || month == "February")
                 .Select(month => month);

            Console.WriteLine();
            Console.WriteLine("Только летние и зимние месяцы ");

            foreach (string s in autumnAndWinter)
            {
                Console.Write(s + ' ');
            }

            IEnumerable<string> alphabetMonth =
                from month in strings
                orderby month
                select month;

            Console.WriteLine();
            Console.WriteLine("Месяцы в алфавитном порядке ");

            foreach (string s in alphabetMonth)
            {
                Console.Write(s + ' ');
            }


            IEnumerable<string> letter = strings
                .Where(month => month.Contains('u') && month.Length >= 4)
                .Select(month => month);

            Console.WriteLine();
            Console.WriteLine("Месяцы с заданной буквой 'u' и длиной не менее 4 символов ");

            foreach (string s in letter)
            {
                Console.Write(s + ' ');
            }

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            Set set1 = new Set();
            for (int i = -10; i < 0; i++)
            {
                set1.Add(i);
            }

            Set set2 = new Set();
            for (int i = 10; i < 20; i++)
            {
                set2.Add(i);
            }

            List<Set> list = new List<Set>();
            list.Add(set1);
            list.Add(set2);

            Console.WriteLine("Список всех множеств");
            foreach (Set set in list)
            {
                Console.WriteLine(set);
            }

            Console.WriteLine();

            var minSumSet = list
                .OrderBy(num => num.set.Sum())
                .First();

            Console.WriteLine($"Множество с наименьшей суммой элементов = {minSumSet}");

            var maxSumSet = list
                .OrderByDescending(num => num.set.Sum())
                .First();

            Console.WriteLine($"Множество с наибольшей суммой элементов = {maxSumSet}");


            var negativeSets = list
                .Where(set => set.IsNegativeElements()).ToList();

            Console.WriteLine("Список множеств содержащих отрицательное значение");

            foreach (Set set in negativeSets)
            {
                Console.WriteLine(set);
            }

            int elem = -2;
            var countOfSets = list
                .Count(set => set.set.Contains(elem));

            Console.WriteLine($"Количество множеств, содержащих заданное значение {countOfSets}");
            Console.WriteLine($"Максимальное множество {maxSumSet}");

            int element = 12;
            var firstSetWithElem = list
                .FirstOrDefault(set => set.set.Contains(element));

            Console.WriteLine($"Первое множество с заданным элементом {firstSetWithElem}");


            var sortedSets = list
                .OrderBy(set => set.set.FirstOrDefault()).ToList();

            Console.WriteLine($"Упорядоченные множества по первым элементам ");

            foreach (Set set in sortedSets)
            {
                Console.WriteLine(set);
            }

            IEnumerable<string> strMethod = strings
              .Where(month => month.First() == 'J' || month.First() == 'M')
              .OrderBy(month => month.Length)
              .ThenBy(month => month)
              .Take(3)
              .Select(month => month + $", длина = {month.Length}");

            Console.WriteLine("Собственный запрос");

            foreach (string set in strMethod)
            {
                Console.WriteLine(set);
            }
            

            var numbersAndMonth = new Dictionary<int, string>()
            {
                {1,"Январь" },
                {2,"Февраль"  },
                {3,"Март"  },
                {4,"Апрель"  },
                {5,"Май" },
                {6,"Июнь"  },
                {7,"Июль"  },
                {8,"Август"  },
                {9,"Сентябрь" },
                {10,"Октябрь"  },
                {11,"Ноябрь"  },
                {12,"Декабрь"  },
            };


            var numberss = new Dictionary<int, int>()
            {
                {1,31 },
                {2,28  },
                {3,31  },
                {4,30  },
                {5,31 },
                {6,30  },
                {7,31  },
                {8,31  },
                {9,30 },
                {10,31  },
                {11,30  },
                {12,31  },
            };
            var monthsWithNumbers = numbersAndMonth
              .Join(
                  numberss,                      
                  month => month.Key,            
                  day => day.Key,                
                  (month, day) => $"{month.Value} - {day.Value}"
              );

            Console.WriteLine("Месяцы с их количеством дней:");
            foreach (var item in monthsWithNumbers)
            {
                Console.WriteLine(item);
            }

        }
    }

}
