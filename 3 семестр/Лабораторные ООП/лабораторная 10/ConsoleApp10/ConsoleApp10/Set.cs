using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp10
{
    internal class Set
    {
        public HashSet<int> set;
        private int a;
        private int b;
        private int c;
        private static int count = 0;

        public const string SetType = "Integer Set";

        public int ID { get; private set; }

        public int A
        {
            get { return a; }
            set { a = value; }
        }

        public int B { get; set; }
        public int C { get; set; }

        static Set()
        {
            count = 0;
            Console.WriteLine("Статический конструктор был вызван.");
        }

        public Set()
        {
            set = new HashSet<int>();
            ID = GenerateUniqueID();
            count++;
        }

        public void Add(int value)
        {
            if (set.Add(value))
            {
                Console.WriteLine($"Элемент {value} был добавлен в {count} множество.");
            }
        }

        public void Remove(int value)
        {
            if (set.Remove(value))
            {
                Console.WriteLine($"Элемент {value} был удалён из множества.");
            }
            else
            {
                Console.WriteLine($"Элемента {value} нет в множестве.");
            }
        }

        public void GetSizeOfSet(out int size)
        {
            size = set.Count;
            Console.WriteLine($"Количество элементов в множестве = {size}");
        }


        public static void GetInfo()
        {
            Console.WriteLine($"Количество созданных объектов = {count}");
        }

        public override bool Equals(object obj)
        {
            if (obj is Set otherSet)
            {
                return ID == otherSet.ID && set.SetEquals(otherSet.set);
            }
            return false;
        }


        public override int GetHashCode()
        {
            return ID.GetHashCode();
        }

        public override string ToString()
        {
            return $"Set ID: {ID}, Размер множества: {set.Count}, Тип множества: {SetType}";
        }

        private int GenerateUniqueID()
        {
            return Guid.NewGuid().GetHashCode();
        }
        public int GetSum() => set.Sum();
        public bool IsNegativeElements() => set.Any(x => x < 0);
    }
}
