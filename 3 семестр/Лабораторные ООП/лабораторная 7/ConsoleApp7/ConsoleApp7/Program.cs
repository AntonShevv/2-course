using System;
using ConsoleApp7;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Numerics;

namespace ConsoleApp7
{
    class Program
    {
        static void Main(string[] args)
        {
            Vector<int> vector = new Vector<int>();
            vector.Add(1);
            vector.Add(2);
            vector.Add(3);
            vector.Remove(1);
            vector.View();

            Vector<double> vector2 = new Vector<double>();
            vector2.Add(2.51);
            vector2.Add(3.14);
            vector2.Remove(2.51);
            vector2.View();
            var result = vector2.Find(x => x > 2.6);
            Console.WriteLine($"Поиск {result}");

            Vector<Captain> vector1 = new Vector<Captain>();
            Captain captain1 = new Captain(name: "Anton", age: 18);
            Captain captain2 = new Captain(name: "Dima", age: 19);
            vector1.Add(captain1);
            vector1.Add(captain2);
            vector1.View();
            vector1.WriteToJSON();

            Vector<Captain> collectionType = new Vector<Captain>();
            collectionType.ReadFromJSON();
            collectionType.View();
        }
    }
}
