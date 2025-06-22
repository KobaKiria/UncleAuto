using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace UncleAuto.Models.Features
{
    public class MotorcycleComfort
    {
        public int ID { get; set; }
        public int MotorcycleID { get; set; }
        public bool Windshield { get; set; }
        public bool ElectricStarter { get; set; }
    }
}