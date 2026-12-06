using ConsoleApp5;
namespace ConsoleApp5
{
    partial class Ship : Vehicle, ICloneable
    {
        public override double CalculatePower() => Speed * Displacement;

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