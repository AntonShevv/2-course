using ConsoleApp5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    sealed class Boat : Vehicle
    {
        public string BoatType { get; set; }

        public Boat(double speed, double weight, string boatType)
            : base(VehicleType.Boat, speed, weight)
        {

            BoatType = boatType;
        }

        public override double CalculatePower() => Speed * Weight;
        public override bool DoClone(object Obj)
        {
            Boat boat = (Boat)Obj;
            BoatType = boat.BoatType;
            Console.WriteLine("Клонирование успешно ");

            return true;
        }

        public override string ToString()
        {
            return $"Лодка: {base.ToString()}, Тип = {BoatType}";
        }
    }
}
