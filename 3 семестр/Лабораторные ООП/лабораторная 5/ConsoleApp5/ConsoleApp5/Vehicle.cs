using System;

namespace ConsoleApp5
{
    internal abstract class Vehicle
    {
        public enum VehicleType
        {
            Ship,
            Steamship,
            Sailboat,
            Corvette,
            Boat
        }

        public struct CaptainInfo
        {
            public string Name { get; set; }
            public int Age { get; set; }

            public CaptainInfo(string name, int age)
            {
                Name = name;
                Age = age;
            }
        }


        public VehicleType Type { get; }
        protected double Speed { get; set; }
        protected double Weight { get; set; }

        public Vehicle(VehicleType type, double speed, double weight)
        {
            Type = type;
            Speed = speed;
            Weight = weight;
        }

        public abstract bool DoClone(object obj);

        public virtual double CalculatePower() => Speed * Weight;

        public override string ToString()
        {
            return $"{Type}: Скорость = {Speed}, вес = {Weight}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Vehicle other)
            {
                return Speed == other.Speed && Weight == other.Weight;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Speed, Weight);
        }
    }
}
