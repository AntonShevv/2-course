using System;

namespace ConsoleApp4
{
    internal abstract class Vehicle
    {
        protected double Speed { get; set; }
        protected double Weight { get; set; }

        public Vehicle(double speed, double weight)
        {
            Speed = speed;
            Weight = weight;
        }

        public abstract bool DoClone(object obj);

        public virtual double CalculatePower() => Speed * Weight;

        public override string ToString()
        {
            return $"Транспортное средство: Скорость = {Speed}, вес = {Weight}";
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
