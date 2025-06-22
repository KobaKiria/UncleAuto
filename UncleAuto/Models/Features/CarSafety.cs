using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace UncleAuto.Models.Features
{
    public class CarSafety
    {
        public int ID { get; set; }
        public int CarID { get; set; }
        public bool ABS { get; set; }
        public bool StabilityControlSystem { get; set; }
        public bool Airbags { get; set; }
        public bool CentralLockingSystem { get; set; }
        public bool ParkingSensors { get; set; }
    }
}