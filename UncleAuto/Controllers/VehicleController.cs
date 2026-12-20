using Microsoft.AspNetCore.Mvc;
using UncleAuto.Repository;

namespace UncleAuto.Controllers
{
    public class VehicleController : Controller
    {
        private readonly VehicleRepository _vehicleRepository;
        private readonly ILogger<VehicleController> _logger;

        public VehicleController(VehicleRepository vehicleRepository, ILogger<VehicleController> logger)
        {
            _vehicleRepository = vehicleRepository;
            _logger = logger;
        }

        public IActionResult CarDetails(int vehicleId)
        {
            var car = _vehicleRepository.GetCarById(vehicleId);
            if (car == null)
                return NotFound();

            car.CarComfortFeatures = _vehicleRepository.GetCarComfortFeatures(vehicleId);
            car.CarInteriorFeatures = _vehicleRepository.GetCarInteriorByCarId(vehicleId);
            car.CarMultimediaFeatures = _vehicleRepository.GetCarMultimediaByCarId(vehicleId);
            car.CarSafetyFeatures = _vehicleRepository.GetCarSafetyByCarId(vehicleId);
            car.CarOtherFeatures = _vehicleRepository.GetCarOtherFeaturesByCarId(vehicleId);
            car.AdditionalPhotos = _vehicleRepository.GetAdditionalPhotos(vehicleId);

            return View(car);
        }

        public IActionResult MotorcycleDetails(int vehicleId)
        {
            var motorcycle = _vehicleRepository.GetMotorcycleById(vehicleId);
            if (motorcycle == null)
                return NotFound();

            motorcycle.MotorcycleComfortFeatures = _vehicleRepository.GetMotorcycleComfort(vehicleId);
            motorcycle.MotorcycleOtherFeatures = _vehicleRepository.GetMotorcycleOtherFeatures(vehicleId);
            motorcycle.MotorcycleSafetyFeatures = _vehicleRepository.GetMotorcycleSafetyFeatures(vehicleId);
            motorcycle.AdditionalPhotos = _vehicleRepository.GetAdditionalPhotos(vehicleId);

            return View(motorcycle);
        }

        [HttpPost]
        public IActionResult AddViewCountAjax(int vehicleId)
        {
            try
            {
                _vehicleRepository.AddViewCount(vehicleId);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding view count for vehicle {VehicleId}", vehicleId);
                return Json(new { success = false, message = "Error adding view count." });
            }
        }
    }
}
