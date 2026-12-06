using ConsoleApp8;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Xml.Linq;

namespace ConsoleApp8
{
    class Program
    {
        static void Main(string[] args)
        {
            User user = new User("Дима");
            Circle circle = new Circle("Круг", 0, 5);
            Rectangle rectangle = new Rectangle("Прямоугольник", 10, 4, 6);

            user.Compress += circle.HandleCompress;

            user.Move += rectangle.HandleMove;
            user.Compress += rectangle.HandleCompress;

            user.OnMove(5); 
            user.OnCompress(0.5);
            user.OnCompress(0.5);

            Console.WriteLine("\nСостояния объектов после событий:");
            Console.WriteLine($"Круг: Центр = {circle.Center}, Радиус = {circle.Radius}");
            Console.WriteLine($"Прямоугольник: Позиция = {rectangle.Position}, Размеры = {rectangle.Width}x{rectangle.Height}");

            Func<string, string> str = RemovePunctuation;
            str += AddSymbol;
            str += RemoveExtraSpaces;
            str += ToUpperCase;
            str += ToLowerCase;

            string text = "Строка,, тест";
            foreach (Func<string, string> func in str.GetInvocationList())
            {
                text = func(text);
            }

            Action<string> result = message => Console.WriteLine($"Результирующая строка: {message}");
            result.Invoke(text);
        }

        static string ToUpperCase(string str) => str.ToUpper();
        static string ToLowerCase(string str) => str.ToLower();

        static string AddSymbol(string str) => str + "!!!";

        static string RemoveExtraSpaces(string str) => str.Trim();
        static string RemovePunctuation(string str) =>
            new string(Array.FindAll(str.ToCharArray(), c => !char.IsPunctuation(c)));
    }
}