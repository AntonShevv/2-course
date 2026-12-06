using System;

namespace ConsoleApp9
{
    internal class Plant
    {
        public string Name { get; private set; }
        public double Height { get; private set; }
        public string Type { get; private set; }
        public bool IsEvergreen { get; private set; }

        public Plant(string name, double height, string type, bool isEvergreen)
        {
            Name = name;
            Height = height;
            Type = type;
            IsEvergreen = isEvergreen;
        }

        public override string ToString()
        {
            return $"Название: {Name}, Высота: {Height}, Тип: {Type}, Вечнозеленое: {IsEvergreen}";
        }

        public override bool Equals(object? obj)
        {
            if (obj == null || obj.GetType() != GetType())
                return false;

            Plant other = (Plant)obj;
            return Name == other.Name && Height == other.Height && Type == other.Type && IsEvergreen == other.IsEvergreen;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Height, Type, IsEvergreen);
        }
    }
}
