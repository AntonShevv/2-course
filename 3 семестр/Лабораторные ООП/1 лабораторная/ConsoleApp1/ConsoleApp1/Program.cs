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
            // 1 задание
            // Определите переменные всех возможных примитивных типов С#  и проинициализируйте их
            Console.WriteLine("1 задание\n");
            bool a1 = false;
            byte a2 = 131;
            sbyte a3 = -65;
            char a4 = 'a';
            decimal a5 = 1.2m;
            double a6 = 1.2d;
            float a7 = 1.2f;
            int a8 = -1000000;
            uint a9 = uint.MaxValue;
            nint a10 = nint.MaxValue;
            nuint a11 = 145;
            long a12 = long.MaxValue;
            ulong a13 = 123456789;
            short a14 = short.MinValue;
            ushort a15 = ushort.MaxValue;

            // Осуществите ввод и вывод их значений используя консоль.

            Console.WriteLine($"bool = {a1}, byte = {a2}, sbyte = {a3}, char = {a4}, decimal = {a5} " +
                              "\n" + $"double = {a6}, float = {a7}, int = {a8}, uint = {a9}, nint = {a10}, " +
                              "\n" + $"nuint = {a11}, long = {a12}, ulong = {a13}, short = {a14}, ushort = {a15}");

            Console.Write("Введите значение для bool: ");
            bool b1 = bool.Parse(Console.ReadLine());

            Console.Write("Введите значение для byte: ");
            byte b2 = byte.Parse(Console.ReadLine());

            Console.Write("Введите значение для sbyte: ");
            sbyte b3 = sbyte.Parse(Console.ReadLine());

            Console.Write("Введите символ для char: ");
            char b4 = char.Parse(Console.ReadLine());

            Console.Write("Введите значение для decimal: ");
            decimal b5 = decimal.Parse(Console.ReadLine());

            Console.Write("Введите значение для double: ");
            double b6 = double.Parse(Console.ReadLine());

            Console.Write("Введите значение для float: ");
            float b7 = float.Parse(Console.ReadLine());

            Console.Write("Введите значение для int: ");
            int b8 = int.Parse(Console.ReadLine());

            Console.Write("Введите значение для uint: ");
            uint b9 = uint.Parse(Console.ReadLine());

            Console.Write("Введите значение для nint: ");
            nint b10 = nint.Parse(Console.ReadLine());

            Console.Write("Введите значение для nuint: ");
            nuint b11 = nuint.Parse(Console.ReadLine());

            Console.Write("Введите значение для long: ");
            long b12 = long.Parse(Console.ReadLine());

            Console.Write("Введите значение для ulong: ");
            ulong b13 = ulong.Parse(Console.ReadLine());

            Console.Write("Введите значение для short: ");
            short b14 = short.Parse(Console.ReadLine());

            Console.Write("Введите значение для ushort: ");
            ushort b15 = ushort.Parse(Console.ReadLine());

            Console.WriteLine($"bool = {b1}, byte = {b2}, sbyte = {b3}, char = {b4}, decimal = {b5}, " +
                              "\n" + $"double = {b6}, float = {b7}, int = {b8}, uint = {b9}, nint = {b10}, " +
                              "\n" + $"nuint = {b11}, long = {b12}, ulong = {b13}, short = {b14}, ushort = {b15}");
            

            // Выполните 5 операций явного и 5 неявного приведения

            long l = 1421;
            short s = (short)l;
            Console.WriteLine($"Явное приведение long в short: {s}");

            double d = 2.5;
            int i = (int)d;
            Console.WriteLine($"Явное приведение double в int: {i}");

            float f = 1.23f;
            int i2 = (int)f;
            Console.WriteLine($"Явное приведение float в int: {i2}");

            decimal dec = 522.12m;
            double dbl = (double)dec;
            Console.WriteLine($"Явное приведение decimal в double: {dbl}");

            object obj = "Hello";
            string str = (string)obj;
            Console.WriteLine($"Явное приведение object в string: {str}");

            int x = 1000;
            long y = x;
            Console.WriteLine($"Неявное приведение int в long: {y}");

            float f2 = 1.23f;
            double d2 = f2;
            Console.WriteLine($"Неявное приведение float в double: {d2}");

            char c = 'A';
            int i3 = c;
            Console.WriteLine($"Неявное приведение char в int: {i3}");

            byte b = 255;
            int i4 = b;
            Console.WriteLine($"Неявное приведение byte в int: {i4}");

            short s2 = 22333;
            int i5 = s2;
            Console.WriteLine($"Неявное приведение short в int: {i5}");

            int numToConvert = 233;
            string strFromInt = Convert.ToString(numToConvert);
            Console.WriteLine($"int в string с помощью Convert: {strFromInt}");

            double doubleToConvert = 12.34;
            int intFromDouble = Convert.ToInt32(doubleToConvert);
            Console.WriteLine($"double в int с помощью Convert: {intFromDouble}");

            // Выполните упаковку и распаковку значимых типов

            int num_ = 312;
            object boxed = num_;
            Console.WriteLine($"Упаковка int в object: {boxed}");

            int unboxed = (int)boxed;
            Console.WriteLine($"Распаковка object в int: {unboxed}");



            // Продемонстрируйте работу с неявно типизированной переменно
            var myVar = 101;
            Console.WriteLine($"Тип myVar: {myVar.GetType()}");

            var number = 101;
            Console.WriteLine($"Тип переменной number: {number.GetType()}");



            // Продемонстрируйте пример работы с Nullable переменной

            int? nullable = null;

            if (nullable.HasValue)
            {
                Console.WriteLine($"Значение nullable: {nullable.Value}");
            }
            else
            {
                Console.WriteLine("nullable имеет значение null");
            }
            nullable = 42;
            Console.WriteLine($"nullable значение: {nullable}");



            // Определите переменную  типа  var и присвойте ей любое значение

            var variable = 10;
            //variable = "Hello"; 


            // 2 задание строки
            // Объявите строковые литералы. Сравните их
            Console.WriteLine("\nЗадание 2: Строки\n");

            string firstStr = "Hello";
            string secondStr = "World";
            string thirdStr = "Hello";

            Console.WriteLine($"firstStr == secondStr: {firstStr == secondStr}");  // false
            Console.WriteLine($"firstStr == thirdStr: {firstStr == thirdStr}");  // true

            // Строковые операции: сцепление, копирование, выделение подстроки и т.д.
            string concatenatedStr = firstStr + " " + secondStr;
            Console.WriteLine($"Сцепление: {concatenatedStr}");

            string copiedStr = string.Copy(thirdStr);
            Console.WriteLine($"Копия строки: {copiedStr}");

            string substringStr = thirdStr.Substring(3, 2);
            Console.WriteLine($"Подстрока: {substringStr}");

            string insertedStr = thirdStr.Insert(5, " everyone");
            Console.WriteLine($"Вставка подстроки: {insertedStr}");

            string removedStr = thirdStr.Remove(2, 2);
            Console.WriteLine($"Удаление подстроки: {removedStr}");

            string interpolatedStr = $"{firstStr}, {secondStr}! Welcome to C#.";
            Console.WriteLine($"Интерполированная строка: {interpolatedStr}");

            // Создайте пустую и null строку.
            // Продемонстрируйте использование метода string.IsNullOrEmpty.
            // Продемонстрируйте что еще можно выполнить с такими строками

            string emptyStr = "";
            string nullStr = null;

            Console.WriteLine($"Метод IsNullOrEmpty {string.IsNullOrEmpty(emptyStr)}");  // true
            Console.WriteLine($"Метод IsNullOrEmpty {string.IsNullOrEmpty(nullStr)}");  // true

            Console.WriteLine($"emptyStr.Length: {emptyStr.Length}");
            //Console.WriteLine($"nullStr.Length: {nullStr.Length}");


            // Создайте строку на основе StringBuilder.
            // Удалите определенные позиции и добавьте новые символы в начало и конец строки
            StringBuilder builder = new StringBuilder("Hello World");

            builder.Remove(5, 6);
            Console.WriteLine($"После удаления: {builder}");
            builder.Insert(0, "Start: ");
            builder.Append(" :End");
            Console.WriteLine($"После вставки: {builder}");



            // 3 задание массивы
            // Создайте целый двумерный массив и выведите его на консоль в отформатированном виде (матрица)

            Console.WriteLine("\n3 задание\n");
            int[,] arr = new int[5, 5];
            Random random = new Random();

            Console.WriteLine("Двумерный массив:");
            for (int rows = 0; rows < 5; rows++)
            {
                for (int cols = 0; cols < 5; cols++)
                {
                    arr[rows, cols] = random.Next(1, 15);
                    Console.Write($"{arr[rows, cols],3} ");  // Форматирование для вывода в виде матрицы
                }
                Console.WriteLine();
            }

            // Создайте одномерный массив строк.
            // Выведите на консоль его содержимое, длину массива.
            // Поменяйте произвольный элемент (пользователь определяет позицию и значение)
            string[] stringArray = { "строка1", "строка2", "строка3" };

            // Вывод содержимого массива
            Console.WriteLine("Содержимое массива строк:");
            foreach (string item in stringArray)
            {
                Console.WriteLine(item);
            }

            // Вывод длины массива
            Console.WriteLine("Длина массива строк: " + stringArray.Length);

            // Изменение элемента массива
            Console.WriteLine("Введите позицию элемента для изменения (от 0 до " + (stringArray.Length - 1) + "):");
            int position = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите новое значение элемента:");
            string newValue = Console.ReadLine();

            if (position >= 0 && position < stringArray.Length)
            {
                stringArray[position] = newValue;
                Console.WriteLine("Изменен элемент массива");
            }
            else
            {
                Console.WriteLine("Некорректная позиция элемента.");
            }

            // Создайте ступечатый(не выровненный) массив вещественных чисел с 3 - мя строками,
            // в каждой из которых 2, 3 и 4 столбцов соответственно.
            // Значения массива введите с консоли

            double[][] array = new double[3][] {
                new double[2],
                new double[3],
                new double[4]
               };

            // Ввод значений с консоли
            Console.WriteLine("Введите значения для ступенчатого массива:");
            for (int n = 0; n < array.Length; n++)  // Используйте переменную n для внешнего цикла
            {
                for (int j = 0; j < array[n].Length; j++)  // j для внутреннего цикла
                {
                    Console.Write($"[{n},{j}]: ");
                    array[n][j] = double.Parse(Console.ReadLine());
                }
            }

            // Вывод значений ступенчатого массива
            Console.WriteLine("Содержимое ступенчатого массива:");
            for (int n = 0; n < array.Length; n++)  // Используйте переменную n для внешнего цикла
            {
                for (int j = 0; j < array[n].Length; j++)  // j для внутреннего цикла
                {
                    Console.Write(array[n][j] + " ");
                }
                Console.WriteLine();
            }

            // Создайте неявно типизированные переменные для хранения массива и строки
            var array_ = new[] { 1, 2, 3 };
            var stroka = "строка";

            Console.WriteLine("Массив: " + string.Join(", ", array_));
            Console.WriteLine("Строка: " + stroka);





            // 4 задание кортежи
            Console.WriteLine("\n4 задание\n");
            // Задайте кортеж из 5 элементов с типами int, string, char, string, ulong
            var tuple = (42, "Hello", 'A', "World", 123456789UL);

            // Выведите кортеж на консоль целиком и выборочно ( например 1, 3, 4  элементы)
            Console.WriteLine("Кортеж целиком: " + tuple);
            Console.WriteLine($"Выборочно:" +
                $" {tuple.Item1}" +
                $", {tuple.Item3}" +
                $", {tuple.Item4}");

            // Выполните распаковку кортежа в переменные. 
            // Продемонстрируйте различные способы распаковки кортежа.
            // Продемонстрируйте использование переменной(_).

            // Полная распаковка
            (int num, string str1, char ch, string str2, ulong bigNum) = tuple;
            Console.WriteLine($"Распакованный кортеж: {num}, {str1}, {ch}, {str2}, {bigNum}");

            // Частичная распаковка с использованием переменной "_"
            (_, _, char ch2, _, ulong bigNum2) = tuple;
            Console.WriteLine($"Распакованные элементы: {ch2}, {bigNum2}");

            // Сравните два кортежа.
            var tuple2 = (42, "Hello", 'A', "World", 123456789UL);
            bool areEqual = tuple == tuple2;
            Console.WriteLine($"Сравнение кортежей: {areEqual}");

            // Создайте локальную функцию в main и вызовите ее
            (int max, int min, int sum, char firstLetter) = ProcessArray(new int[] { 1, 2, 3, 4, 5 }, "Hello");
            Console.WriteLine($"Максимальное значение: {max}, Минимальное значение: {min}" +
                $", Сумма: {sum}, Первая буква строки: {firstLetter}");

            // Работа с checked/unchecked
            CheckedFunction();
            UncheckedFunction();
        }

        // Локальная функция
        static (int, int, int, char) ProcessArray(int[] array, string str)
        {
            int max = int.MinValue;
            int min = int.MaxValue;
            int sum = 0;

            foreach (var num in array)
            {
                if (num > max)
                {
                    max = num; 
                }

                if (num < min) 
                {
                    min = num;
                } 
                sum += num;
            }

            char firstLetter = str[0];

            return (max, min, sum, firstLetter);
        }

        // Локальная функция с checked
        static void CheckedFunction()
        {
            checked
            {
                try
                {
                    int max = int.MaxValue;
                    Console.WriteLine($"Checked: {max + 1}");
                }
                catch (OverflowException ex)
                {
                    Console.WriteLine("Checked Overflow: " + ex.Message);
                }
            }
        }

        // Локальная функция с unchecked
        static void UncheckedFunction()
        {
            unchecked
            {
                int max = int.MaxValue;
                Console.WriteLine($"Unchecked: {max + 1}");
            }
        }

    }

}



