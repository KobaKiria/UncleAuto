using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace UncleAuto.Models.Features
{
    public class MotorcycleSafetyFeatures
    {
        public int ID { get; set; }
        public int MotorcycleID { get; set; }
        public bool ABS { get; set; }
    }
}