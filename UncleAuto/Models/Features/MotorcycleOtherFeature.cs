using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace UncleAuto.Models.Features
{
    public class MotorcycleOtherFeature
    {
        public int ID { get; set; }
        public int MotorcycleID { get; set; }
        public bool LuggageRack { get; set; }
    }
}