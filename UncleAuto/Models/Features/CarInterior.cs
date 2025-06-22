using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace UncleAuto.Models.Features
{
    public class CarInterior
    {
        public int ID { get; set; }
        public int CarID { get; set; }
        public bool Sunroof { get; set; }
        public bool SeatHeating { get; set; }
        public bool SeatMemory { get; set; }
    }
}