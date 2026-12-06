using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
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
