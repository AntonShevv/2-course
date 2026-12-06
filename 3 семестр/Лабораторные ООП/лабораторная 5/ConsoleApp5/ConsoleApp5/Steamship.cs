using ConsoleApp5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Steamship : Ship
    {
        public int NumberOfEngines { get; set; }
        public int SeatingCapacity { get; set; }

        public Steamship(double speed, double weight, Captain captain, double length, double displacement, int numberOfEngines, int seatingCapacity)
            : base(speed, weight, captain, length, displacement)
        {
            NumberOfEngines = numberOfEngines;
            SeatingCapacity = seatingCapacity;
        }

        public override double CalculatePower() => Speed * Displacement;
        public override string ToString()
        {
            return $"Пароход: {base.ToString()}, Количество двигателей = {NumberOfEngines}, Посадочных мест = {SeatingCapacity}";
        }


        public override bool DoClone(object Obj)
        {
            Steamship steamship = (Steamship)Obj;
            NumberOfEngines = steamship.NumberOfEngines;
            SeatingCapacity = steamship.SeatingCapacity;
            Console.WriteLine("Клонирование успешно ");

            return true;
        }
    }
}
