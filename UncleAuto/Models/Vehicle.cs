using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Web;

namespace UncleAuto.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public TransmissionType TransmissionType { get; set; }

        public decimal Price { get; set; }
        public string Model { get; set; }
        public VehicleType Type { get; set; }
        public string Make { get; set; }
        public string Description { get; set; }
        public int Year { get; set; }
        public DateTime AddedTime { get; set; }
        public bool IsSold { get; set; }
        public bool IsActive { get; set; }
        public int ViewedTimes { get; set; }
        public decimal Mileage { get; set; }
        public FuelType FuelType { get; set; }
        public string Location { get; set; }
        public string MainPhoto { get; set; }
        public string SellingNote { get; set; }
        public string VinCode { get; set; }
        public Color ExteriorColor { get; set; }
        public Color InteriorColor { get; set; }
        public int Cylinders { get; set; } 
        public bool Turbo { get; set; }    
        public Category Category { get; set; } 
        public DriveWheels DriveWheels { get; set; } 
        public InteriorMaterial InteriorMaterial { get; set; } 
        public decimal EngineVolume { get; set; }
        public int MotorcycleCC { get; set; }
        public Features.CarComfort CarComfortFeatures { get; set; }
        public Features.CarInterior CarInteriorFeatures { get; set; }
        public Features.CarMultimedia CarMultimediaFeatures { get; set; }
        public Features.CarSafety CarSafetyFeatures { get; set; }
        public Features.CarOtherFeature CarOtherFeatures { get; set; }
        public Features.MotorcycleComfort  MotorcycleComfortFeatures { get; set; }
        public Features.MotorcycleSafetyFeatures MotorcycleSafetyFeatures { get; set; }
        public Features.MotorcycleOtherFeature MotorcycleOtherFeatures { get; set; }

        public List<string> AdditionalPhotos { get; set; } = new List<string>(); 
    }

        public enum Color { Black, White, Grey, Silver, Red, Blue, Green, Yellow, Orange, Brown, Beige, Gold, Burgundy, DarkBlue, LightBlue, DarkGreen, LightGreen, Purple, Pink, Other }
        public enum VehicleType { Car, Motorcycle, Truck, Bus }
        public enum TransmissionType { Manual, Automatic, SemiAutomatic }
        public enum FuelType { Gasoline, Diesel, Electric, Hybrid, LPG, CNG }
        public enum Category { Sedan, Coupe, SUV, Hatchback, Minivan, Wagon, Convertible, Pickup, Crossover, Other }
        public enum DriveWheels { FWD, RWD, FourXFour } 
        public enum InteriorMaterial { Leather, Fabric, Alcantara, Vinyl, Other }
    
}