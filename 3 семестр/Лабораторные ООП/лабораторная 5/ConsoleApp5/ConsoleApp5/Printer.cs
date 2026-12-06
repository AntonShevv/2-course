using ConsoleApp5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Printer
    {
        public static void IAmPrinting(Vehicle obj)
        {
            Console.WriteLine($"Тип объекта: {obj.GetType().Name}");
            Console.WriteLine($"Информация: {obj.ToString()}");
        }
    }

}
