using ConsoleApp5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Port
    {
        internal List<Vehicle> Vehicles { get; set; }

        public Port()
        {
            Vehicles = new List<Vehicle>();
        }

        public void Add(Vehicle vehicle)
        {
            if (vehicle != null)
            {
                Vehicles.Add(vehicle);
                Console.WriteLine($"{vehicle.GetType().Name} добавлен в порт.");
            }
            else
            {
                Console.WriteLine("Ошибка!");
            }
        }

        public void Del(Vehicle vehicle)
        {
            if (Vehicles.Contains(vehicle))
            {
                Vehicles.Remove(vehicle);
                Console.WriteLine($"{vehicle.GetType().Name} удалён из порта.");
            }
            else
            {
                Console.WriteLine($"{vehicle.GetType().Name} не найден в порту.");
            }
        }

        public void Print()
        {
            foreach (Vehicle vehicle in Vehicles)
            {
                Console.WriteLine(vehicle);
            }
        }
    }
}



