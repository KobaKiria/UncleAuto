using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace UncleAuto.Models.Features
{

    public class CarMultimedia
    {
        public int ID { get; set; }
        public int CarID { get; set; }
        public bool CDPlayer { get; set; }
        public bool AUX { get; set; }
        public bool Bluetooth { get; set; }
        public bool OnBoardComputer { get; set; }
    }
}