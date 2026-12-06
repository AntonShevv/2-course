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
                if (age < 18 || age > 80)
                {
                    throw new CaptainAgeException("Возраст капитана должен быть в пределах 18-80 лет.");
                }
                Name = name;
                Age = age;
            }
        }


        public VehicleType Type { get; }
        protected double Speed { get; set; }
        public double Weight { get; set; }

        public Vehicle(VehicleType type, double speed, double weight)
        {
            if (speed < 0)
            {
                throw new InvalidSpeedException("Скорость не может быть отрицательной.");
            }
            if (weight < 0)
            {
                throw new WeightOutOfRangeException("Вес не может быть отрицательным.");
            }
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
