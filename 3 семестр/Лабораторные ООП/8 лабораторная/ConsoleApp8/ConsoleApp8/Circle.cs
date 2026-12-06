using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    public class Circle
    {
        public string Name { get; set; }
        public double Center { get; private set; }
        public double Radius { get; private set; }

        public Circle(string name, double center, double radius)
        {
            Name = name;
            Center = center;
            Radius = radius;
        }

        public void HandleMove(double offset)
        {
            Center += offset;
            Console.WriteLine($"{Name} переместился на {offset}. Новая позиция центра: {Center}");
        }

        public void HandleCompress(double factor)
        {
            Radius *= factor;
            Console.WriteLine($"{Name} сжался с коэффициентом {factor}. Новый радиус: {Radius}");
        }
    }
}
