using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace UncleAuto.Models.Features
{
    public class CarOtherFeature
    {
        public int ID { get; set; }
        public int CarID { get; set; }
        public bool AlloyWheels { get; set; }
        public bool CruiseControl { get; set; }
        public bool LightSensor { get; set; }
    }
}