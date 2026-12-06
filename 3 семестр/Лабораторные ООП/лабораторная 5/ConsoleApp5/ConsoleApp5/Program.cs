using ConsoleApp5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ConsoleApp5.Vehicle;

namespace ConsoleApp5
{
    class Program
    {
        static void Main(string[] args)
        {
            Captain captain1 = new("Иван Иванов", 45);
            Captain captain2 = new("Иван Сидоров", 34);
            Captain captain3 = new("Дмитрий Сидоров", 29);


            Vehicle ship = new Ship(
                    speed: 20,
                    weight: 10000,
                    captain: captain1,
                    length: 100,
                    displacement: 5000);

            Vehicle ship2 = new Ship(
                  speed: 32,
                  weight: 9000,
                  captain: captain1,
                  length: 150,
                  displacement: 7500);

            Steamship steamShip = new Steamship(
                    speed: 15,
                    weight: 8000,
                    captain: captain2,
                    length: 269,
                    displacement: 46000,
                    numberOfEngines: 2,
                    seatingCapacity: 200);

            Steamship steamShip2 = new Steamship(
                    speed: 25,
                    weight: 7500,
                    captain: captain3,
                    length: 251,
                    displacement: 40000,
                    numberOfEngines: 2,
                    seatingCapacity: 150);

            Sailboat sailboat = new Sailboat(
                  speed: 25,
                  weight: 7500,
                  captain: captain3,
                  length: 251,
                  displacement: 40000,
                  sailArea: 150.23,
                  mastCount: 150
                );

            Boat boat = new Boat(
                    speed: 10,
                    weight: 1500,
                    boatType: "Лодка");

            Boat boat2 = new Boat(
                   speed: 15,
                   weight: 1750,
                   boatType: "Подводная");

            ship.DoClone(ship2);
            ((ICloneable)ship).DoClone(ship2);


            Console.WriteLine(ship.CalculatePower());
            Console.WriteLine(boat.CalculatePower());



            if (ship is Ship s)
            {
                Console.WriteLine($"Это корабль {s.ShipCaptain}");
            }
            if (boat2 is Boat b)
            {
                Console.WriteLine($"Это лодка типа {b.BoatType}");
            }
            if (steamShip is Steamship ss)
            {
                Console.WriteLine($"Это пароход {ss.ShipCaptain}");
            }

            Ship? ship_ = steamShip as Ship;
            if (ship_ != null)
            {
                Console.WriteLine($"Корабль длиной {ship_.Length} метров.");
            }

            Vehicle[] vehicles =
            {
                ship, steamShip, boat, steamShip2, sailboat
            };

            Console.WriteLine();

            foreach (var vehicle in vehicles)
            {
                Printer.IAmPrinting(vehicle);
                Console.WriteLine();
            }

            CaptainInfo captain = new CaptainInfo(name: "Anton", age: 25);

            Console.WriteLine("Порт: ");
            Port port = new Port();
            port.Add(vehicles[0]);
            port.Add(vehicles[1]);
            port.Add(vehicles[2]);
            port.Add(vehicles[3]);
            port.Add(vehicles[4]);
            port.Del(vehicles[0]);
            port.Print();

            Controler controler = new Controler(port);

            controler.PrintShipsWithYoungCaptains();
            Console.WriteLine("Среднее водоизмещение парусников =  " + controler.GetAverageDisplacement());
            Console.WriteLine("Среднее количество посадочных мест на пароходах = " + controler.GetAverageSeatingCapacity());


        }
    }

}
