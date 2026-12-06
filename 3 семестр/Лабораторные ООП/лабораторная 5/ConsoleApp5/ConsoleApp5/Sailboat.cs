using ConsoleApp5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{

    sealed class Sailboat : Ship
    {
        public double SailArea { get; set; }
        public int MastCount { get; set; }

        public Sailboat(double speed, double weight, Captain captain, double length, double displacement, double sailArea, int mastCount)
            : base(speed, weight, captain, length, displacement)
        {
            SailArea = sailArea;
            MastCount = mastCount;
        }

        public override double CalculatePower() => Speed * Displacement;
        public override string ToString()
        {
            return $"Парусник: {base.ToString()}, Площадь парусов = {SailArea}, Количество мачт = {MastCount}";
        }

        public override bool DoClone(object Obj)
        {
            Sailboat sailboat = (Sailboat)Obj;
            SailArea = sailboat.SailArea;
            MastCount = sailboat.MastCount;
            Console.WriteLine("Клонирование успешно ");

            return true;
        }
    }
}
