using System;
using ConsoleApp3;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static ConsoleApp3.Vector;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            List<double> list1 = new List<double>() { -1.0, 2.0, 3.0 };
            List<double> list2 = new List<double>() { 1.0, 2.0, 3.0 };
            List<double> list3 = new List<double>();
            List<double> list4 = new List<double>() { -5.0, -4.0, 7.0 };
            List<double> list5 = new List<double>() { 23.23, 1.23, 3.41 };

            Vector vec1 = new Vector(list1);
            Vector vec2 = new Vector(list2);
            Vector vec3 = new Vector(list3, 14, "Google");
            Vector vec4 = new Vector(list4, 15, "Google");
            Vector vec5 = new Vector(list5);

            Console.WriteLine("vec1 == vec2 " + (vec1 == vec2));
            Console.WriteLine("vec1 != vec2 " + (vec1 != vec2));
            Console.WriteLine("vec1 < vec5 " + (vec1 < vec5));

            Vector vec6 = vec1 + vec2;
            Console.WriteLine("Сложение vec1 и vec2");
            Print(vec6);

            var count = StatisticOperation.CountElements(vec6);
            Console.WriteLine("Количество элементов в vec6 = " + count);

            var sum = StatisticOperation.Sum(vec1);
            Console.WriteLine("Сумма элементов vec1 = " + sum);

            var maxMin = StatisticOperation.Difference(vec1);
            Console.WriteLine("Разница между максимальным и минимальным значением vec1 = " + maxMin);

            vec4.RemovePositiveElements();
            Console.WriteLine("vec4 после удаления положительных элементов ");
            Print(vec4);

            var str = "Hello World!";
            var resultStr = str.ReverseString();
            Console.WriteLine("Строка в обратном порядке " + resultStr);

            var str2 = "Hello World!";
            var resultStr2 = str2.TruncateFromStart(6);
            Console.WriteLine("Усеченная строка " + resultStr2);
           
            Production production = new Production(1, "Google");
            Vector.Developer developer = new Developer("Ivan Ivanov", 2, "Development Department");

            Console.WriteLine("Производство Id = " + production.Id + ", Имя = " + production.Name);
            Console.WriteLine("Разработчик Имя = " + developer.FullName + ", Id = " + developer.Id + ", Отдел = " + developer.Department);
        }
    }
}
