using ConsoleApp2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Set set1 = new Set();
            Set set2 = new Set(5, 10, 15);
            Set set3 = new Set(1, 2);
            int size;
            set1.Add(3);
            set1.Add(1);
            set1.Add(12);
            set1.Add(5);
            set1.Remove(3);
            set1.Remove(1);
            set1.GetSizeOfSet(out size);

            Console.Write('\n');
            set2.Add(10);
            set2.Add(20);
            set2.GetSizeOfSet(out size);

            set3.Add(20);
            set3.Add(1234);
            set3.Remove(20);
            set3.GetSizeOfSet(out size);

            Set.GetInfo();

            Console.WriteLine("Сравнение set1 и set2: " + set1.Equals(set2));

            Console.WriteLine($"Тип объекта set1: {set1.GetType()}");

            Set[] sets = new Set[]
            {
                new Set(1, 2, 3),
                new Set(10, 20, 30),
                new Set(-1, -2, -3),
                new Set(0, -10, 5),
                new Set(100, 200, 300)
            };

          

            Set minSumSet = sets.OrderBy(s => s.GetSum()).First();
            Set maxSumSet = sets.OrderByDescending(s => s.GetSum()).First();

            Console.WriteLine($"Множество с наименьшей суммой элементов: {minSumSet}, Сумма = {minSumSet.GetSum()}");
            Console.WriteLine($"Множество с наибольшей суммой элементов: {maxSumSet}, Сумма = {maxSumSet.GetSum()}");

            var setsWithNegative = sets.Where(s => s.HasNegativeElements()).ToList();

            Console.WriteLine("Множества, содержащие отрицательные элементы:");
            foreach (var set in setsWithNegative)
            {
                Console.WriteLine(set);
            }

            var anonymousSet = new { ID = set1.ID, Size = set1.GetSum(), SetType = Set.SetType };
            Console.WriteLine($"Анонимный тип: ID = {anonymousSet.ID}, Сумма элементов = {anonymousSet.Size}, Тип множества = {anonymousSet.SetType}");

        }
    }

}
