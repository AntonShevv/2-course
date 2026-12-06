using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    public class Rectangle
    {
        public string Name { get; set; }
        public double Position { get; private set; }
        public double Width { get; private set; }
        public double Height { get; private set; }

        public Rectangle(string name, double position, double width, double height)
        {
            Name = name;
            Position = position;
            Width = width;
            Height = height;
        }

        public void HandleMove(double offset)
        {
            Position += offset;
            Console.WriteLine($"{Name} переместился на {offset}. Новая позиция: {Position}");
        }

        public void HandleCompress(double factor)
        {
            Width *= factor;
            Height *= factor;
            Console.WriteLine($"{Name} сжался с коэффициентом {factor}. Новые размеры: {Width}x{Height}");
        }
    }
}
