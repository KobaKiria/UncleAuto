using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace UncleAuto.Models.Features
{
    public class CarComfort
    {
        public int ID { get; set; }
        public int CarID { get; set; }
        public bool ClimateControl { get; set; }
        public bool HeatedSteeringWheel { get; set; }
        public bool HeatedSeats { get; set; }
        public bool VentilatedSeats { get; set; }
        public bool ElectricWindows { get; set; }
        public bool ElectricMirrors { get; set; }
        public bool PowerSteering { get; set; }
        public bool CentralLocking { get; set; }
        public bool StartStopSystem { get; set; }
    }
}