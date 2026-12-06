using ConsoleApp5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    sealed class Corvette : Ship
    {
        public int NumberOfCannons { get; set; }
        public double ArmorThickness { get; set; }

        public Corvette(double speed, double weight, Captain captain, double length, double displacement, int numberOfCannons, double armorThickness)
            : base(speed, weight, captain, length, displacement)
        {
            NumberOfCannons = numberOfCannons;
            ArmorThickness = armorThickness;
        }

        public override string ToString()
        {
            return $"Корвет: {base.ToString()}, Количество пушек = {NumberOfCannons}, Толщина брони = {ArmorThickness}";
        }

        public override bool DoClone(object Obj)
        {
            Corvette corvette = (Corvette)Obj;
            NumberOfCannons = corvette.NumberOfCannons;
            ArmorThickness = corvette.ArmorThickness;
            Console.WriteLine("Клонирование успешно ");

            return true;
        }
    }
}
