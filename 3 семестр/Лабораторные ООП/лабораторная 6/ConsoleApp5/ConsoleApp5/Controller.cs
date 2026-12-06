using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Controler
    {
        private readonly Port _port;

        public Controler(Port port)
        {
            _port = port;
        }

        public double GetAverageDisplacement()
        {
            double totalDisplacement = 0;
            int countShips = 0;

            foreach (Vehicle vehicle in _port.Vehicles)
            {
                if (vehicle is Sailboat sailboat)
                {
                    totalDisplacement += sailboat.Displacement;
                    countShips++;
                }
            }

            return countShips > 0 ? totalDisplacement / countShips : 0;
        }

        public double GetAverageSeatingCapacity()
        {
            double totalSeatingCapacity = 0;
            int countSteamships = 0;

            foreach (Vehicle vehicle in _port.Vehicles)
            {
                if (vehicle is Steamship steamship)
                {
                    totalSeatingCapacity += steamship.SeatingCapacity;
                    countSteamships++;
                }
            }

            return countSteamships > 0 ? totalSeatingCapacity / countSteamships : 0;
        }

        public void PrintShipsWithYoungCaptains()
        {
            Console.WriteLine();
            Console.WriteLine("Транспортные средства на которых плавают капитаны моложе 35 лет");

            foreach (Vehicle vehicle in _port.Vehicles)
            {
                if (vehicle is Ship ship && ship.ShipCaptain.Age < 35)
                {
                    Console.WriteLine(ship);
                }
            }
        }
    }

}
