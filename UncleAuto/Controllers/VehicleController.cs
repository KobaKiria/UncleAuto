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
        public ActionResult CarDetails(int vehicleId)
        {

            var car = _vehicleRepository.GetCarById(vehicleId);
            car.CarComfortFeatures = _vehicleRepository.GetCarComfortFeatures(vehicleId);
            car.CarInteriorFeatures = _vehicleRepository.GetCarInteriorByCarId(vehicleId);
            car.CarMultimediaFeatures = _vehicleRepository.GetCarMultimediaByCarId(vehicleId);
            car.CarSafetyFeatures = _vehicleRepository.GetCarSafetyByCarId(vehicleId);
            car.CarOtherFeatures = _vehicleRepository.GetCarOtherFeaturesByCarId(vehicleId);
            car.AdditionalPhotos = _vehicleRepository.GetAdditionalPhotos(vehicleId);


            return View(car);
        }

        public ActionResult MotorcycleDetails(int vehicleId)
        {

            var motorcycle = _vehicleRepository.GetMotorcycleById(vehicleId);
            motorcycle.MotorcycleComfortFeatures = _vehicleRepository.GetMotorcycleComfort(vehicleId);
            motorcycle.MotorcycleOtherFeatures = _vehicleRepository.GetMotorcycleOtherFeatures(vehicleId);
            motorcycle.MotorcycleSafetyFeatures = _vehicleRepository.GetMotorcycleSafetyFeatures(vehicleId);
            motorcycle.AdditionalPhotos = _vehicleRepository.GetAdditionalPhotos(vehicleId);

            return View(motorcycle);
        }

        [HttpPost] 
        public JsonResult AddViewCountAjax(int vehicleId)
        {
            try
            {
                _vehicleRepository.AddViewCount(vehicleId);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error adding view count: " + ex.Message });
            }
        }

    }
}