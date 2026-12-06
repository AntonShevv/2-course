using ConsoleApp11;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Ship : Vehicle, ICloneable
    {
        public Captain ShipCaptain { get; set; }
        public double Length { get; set; }
        public double Displacement { get; set; }
        public Ship() : base(0, 0)
        {
            ShipCaptain = new Captain { Name = "Default Captain" };
            Length = 0;
            Displacement = 0;
        }
        public Ship(double speed, double weight, Captain captain, double length, double displacement)
            : base(speed, weight)
        {
            ShipCaptain = captain;
            Length = length;
            Displacement = displacement;
        }

        public override double CalculatePower() => Speed * Displacement;
        public double InvokePower(double power)
        {
            var result = 1 * power;
            Console.WriteLine($"Метод Invoke {result}");
            return result;
        }

        bool ICloneable.DoClone(object Obj)
        {
            if (Obj == null)
            {
                return false;
            }

            Ship ship = (Ship)Obj;
            Length = ship.Length;
            Displacement = ship.Displacement;
            Console.WriteLine("Клонирование успешно произведено в интерфейсе");

            return true;
        }

        public override bool DoClone(object Obj)
        {
            Ship ship = (Ship)Obj;
            Length = ship.Length;
            Displacement = ship.Displacement;
            Console.WriteLine("Клонирование успешно произведено в перегружаемом методе ");

            return true;
        }

        public override string ToString()
        {
            return $"Корабль: {base.ToString()}, капитан = {ShipCaptain.Name}, длина = {Length}, водоизмещение = {Displacement}";
        }
    }
}
