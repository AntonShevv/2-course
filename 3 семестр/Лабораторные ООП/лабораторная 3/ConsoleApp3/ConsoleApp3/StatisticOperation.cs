using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal static class StatisticOperation
    {
        public static double Sum(Vector vector)
        { 
            double sum = 0;
            for (int i = 0; i < vector.Data.Count; i++)
            {
                sum += vector.Data[i];
            }

            return sum;
        }
        public static double Difference(Vector vector)
        {
            double max = Double.MinValue;
            double min = Double.MaxValue;

            for (int i = 0; i < vector.Data.Count; i++)
            {
                if(vector.Data[i] > max)
                {
                    max = vector.Data[i];
                }
                if (vector.Data[i] < min)
                {
                    min = vector.Data[i];
                }
            }
            return max - min;
        }

        public static int CountElements(Vector vector)
        {
            int count = 0;

            foreach (var item in vector.Data)
            {
                count++;
            }

            return count;
        }
 
        public static string TruncateFromStart(this string str, int length)
        {
            if (str == null || length < 0 || length > str.Length)
            {
                return str;
            }


            return str.Substring(length);
        }

        public static string ReverseString(this string str)
        {
            char[] charArray = str.ToCharArray();
            Array.Reverse(charArray);
           
            return new string(charArray);
        }

        public static void RemovePositiveElements(this Vector vector)
        {
            if (vector.Data.Count == 0)
            {
                Console.WriteLine("Вектор пуст");
                return;
            }

            vector.Data.RemoveAll(x => x > 0);
        }
    }
}
