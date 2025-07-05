using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UncleAuto.Fileter;
using UncleAuto.Models;
using UncleAuto.Repository;

namespace UncleAuto.Controllers
{
    public class VehicleController : Controller
    {
        private readonly VehicleRepository _vehicleRepository;

        public VehicleController()
        {
            _vehicleRepository = new VehicleRepository();
        }
        public ActionResult CarDetails(int VehicleId)
        {
            var car = _vehicleRepository.GetCarById(VehicleId);
            car.CarComfortFeatures = _vehicleRepository.GetCarComfortFeatures(VehicleId);
            car.CarInteriorFeatures = _vehicleRepository.GetCarInteriorByCarId(VehicleId);
            car.CarMultimediaFeatures = _vehicleRepository.GetCarMultimediaByCarId(VehicleId);
            car.CarSafetyFeatures = _vehicleRepository.GetCarSafetyByCarId(VehicleId);
            car.CarOtherFeatures = _vehicleRepository.GetCarOtherFeaturesByCarId(VehicleId);

            return View(car);
        }

        public ActionResult MotorcycleDetails(int vehicleId)
        {
            var motorcycle = _vehicleRepository.GetMotorcycleById(vehicleId);
            motorcycle.MotorcycleComfortFeature = _vehicleRepository.GetMotorcycleComfort(vehicleId);
            motorcycle.MotorcycleOtherFeatures = _vehicleRepository.GetMotorcycleOtherFeatures(vehicleId);
            motorcycle.MotorcycleSafetyFeatures = _vehicleRepository.GetMotorcycleSafetyFeatures(vehicleId);

            return View(motorcycle);
        }



    }
}