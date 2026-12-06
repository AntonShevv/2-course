using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp2
{
    public partial class Set
    {
        private HashSet<int> set;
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

        public Set(int a, int b, int c) : this()
        {
            this.a = a;
            this.b = b;
            this.c = c;

            set.Add(a);
            set.Add(b);
            set.Add(c);
        }

        public Set(int a = 0, int b = 0) : this(a, b, 0) { }

        private Set(int a) : this(a, 0, 0) { }

        public void Add(int elem)
        {
            if (set.Add(elem))
            {
                Console.WriteLine($"Элемент {elem} был добавлен в множество.");
            }
            else
            {
                Console.WriteLine($"Элемент {elem} уже существует в множестве.");
            }
        }

        public void Remove(int elem)
        {
            if (set.Remove(elem))
            {
                Console.WriteLine($"Элемент {elem} был удалён из множества.");
            }
            else
            {
                Console.WriteLine($"Элемента {elem} нет в множестве.");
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


        public int GetSum()
        {
            return set.Sum();
        }

        public bool HasNegativeElements()
        {
            return set.Any(elem => elem < 0);
        }
    }
}
