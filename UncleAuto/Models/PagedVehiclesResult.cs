using System;
using System.Collections.Generic;
using System.Linq;

namespace UncleAuto.Models
{
    public class PagedVehiclesResult
    {
        public List<Vehicle> Vehicles { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
    }
}