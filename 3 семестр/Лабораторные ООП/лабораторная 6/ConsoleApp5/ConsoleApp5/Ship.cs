using ConsoleApp5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    partial class Ship : Vehicle, ICloneable
    {
        public Captain ShipCaptain { get; set; }
        public double Length { get; set; }
        public double Displacement { get; set; }

        public Ship(double speed, double weight, Captain captain, double length, double displacement)
            : base(VehicleType.Ship, speed, weight)
        {
            ShipCaptain = captain;
            Length = length;
            Displacement = displacement;
        }
    }
}
