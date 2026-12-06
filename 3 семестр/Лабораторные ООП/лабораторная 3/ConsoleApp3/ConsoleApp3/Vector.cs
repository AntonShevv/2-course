using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System.Text;
using System.Threading.Tasks;
using static ConsoleApp3.Vector;

namespace ConsoleApp3
{
    internal class Vector
    {
        public List<double> Data;
        public Production Production_;

        public Vector()
        {
            Data = new List<double>();
            Production_ = new Production(0, "По умолчанию");
        }

        public Vector(List<double> d) : this()
        {
            Data = d;
        }

        public Vector(List<double> d, int productionId, string productionName) : this()
        {
            Data = d;
            Production_ = new Production(productionId, productionName);
        }

        public static Vector operator +(Vector v1, Vector v2)
        {
            if (StatisticOperation.CountElements(v1) != StatisticOperation.CountElements(v2))
            {
                Console.WriteLine("Векторы должны быть одинаковой длины");
                return null;
            }
    
            List<double> result = new List<double>();

            for (int i = 0; i < StatisticOperation.CountElements(v1); i++)
            {
                result.Add(v1.Data[i] + v2.Data[i]);
            }

            return new Vector(result);

        }
        public static Vector operator -(Vector v1, Vector v2)
        {
            if (StatisticOperation.CountElements(v1) != StatisticOperation.CountElements(v2))
            {
                Console.WriteLine("Векторы должны быть одинаковой длины");
                return null;
            }

            List<double> result = new List<double>();

            for (int i = 0; i < StatisticOperation.CountElements(v1); i++)
            {
                result.Add(v1.Data[i] - v2.Data[i]);
            }

            return new Vector(result);

        }

        public static bool operator >(Vector v1, Vector v2)
        {
            if (StatisticOperation.CountElements(v1) != StatisticOperation.CountElements(v2))
            {
                Console.WriteLine("Векторы должны быть одинаковой длины");
                return false;
            }

            for (int i = 0; i < StatisticOperation.CountElements(v1); ++i)
            {
                if (v1.Data[i] <= v2.Data[i])
                {
                    return false;
                }
            }

            return true;
        }

        public static bool operator <(Vector v1, Vector v2)
        {
            if (StatisticOperation.CountElements(v1) != StatisticOperation.CountElements(v2))
            {
                Console.WriteLine("Векторы должны быть одинаковой длины");
                return false;
            }

            for (int i = 0; i < StatisticOperation.CountElements(v1); ++i)
            {
                if (v1.Data[i] >= v2.Data[i])
                {
                    return false;
                }
            }

            return true;
        }
        public static bool operator ==(Vector v1, Vector v2)
        {
            return v1.Equals(v2);
        }

        public static bool operator !=(Vector v1, Vector v2)
        {
            return !(v1 == v2);
        }

        public static bool operator true(Vector v1)
        {
            return StatisticOperation.CountElements(v1) > 0;
        }


        public static bool operator false(Vector v1)
        {
            return StatisticOperation.CountElements(v1) == 0;
        }

        public static void Print(Vector vector)
        {
            if (StatisticOperation.CountElements(vector) == 0)
            {
                Console.WriteLine("Вектор пуст");
                return;
            }

            for (int i = 0; i < StatisticOperation.CountElements(vector); i++)
            {
                Console.WriteLine(vector.Data[i]);
            }
        }
        public override bool Equals(object? obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            Vector other = (Vector)obj;
            if (Data.Count != StatisticOperation.CountElements(other))
            {
                return false;
            }
            for (int i = 0; i < Data.Count; i++)
            {
                if (Data[i] != other.Data[i])
                {
                    return false;
                }
            }
            return true;
        }

        public override int GetHashCode()
        {
            int hashCode = 0;
            foreach (double item in Data)
            {
                hashCode ^= item.GetHashCode();
            }
            return hashCode;
        }
    

        internal class Developer
        {
            internal string FullName { get; set; }
            internal int Id { get; set; }
            internal string Department { get; set; }
            internal Developer(string fullName, int id, string department) 
            {
                FullName = fullName;
                Id = id;
                Department = department;
            }
        }
    }
}
internal class Production
{
    internal int Id { get; set; }
    internal string Name { get; set; }
    internal Production(int id, string name)
    {
        Id = id;
        Name = name;
    }
}
