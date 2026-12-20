using Microsoft.AspNetCore.Mvc;
using UncleAuto.Models;
using UncleAuto.Repository;

namespace UncleAuto.Controllers
{
    public class HomeController : Controller
    {
        private readonly VehicleRepository _vehicleRepository;

        public HomeController(VehicleRepository vehicleRepository)
        {
            _vehicleRepository = vehicleRepository;
        }

        public IActionResult Index()
        {
            int pageSize = 10;
            int pageNumber = 1;

            var vehicles = _vehicleRepository.GetFilteredVehiclesPaged(
                null, null, null, null, null, null, null, null, null, null, null, null,
                pageNumber, pageSize, "date_desc"
            );

            AttachAdditionalPhotos(vehicles);

            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;

            return View(vehicles);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult GetSoldVehicles(string sortOrder, int page = 1)
        {
            if (string.IsNullOrEmpty(sortOrder))
                sortOrder = "soldDate_desc";

            int pageSize = 10;

            var result = _vehicleRepository.GetSoldVehicles(page, pageSize, sortOrder);
            AttachAdditionalPhotos(result);

            ViewBag.TotalPages = result.TotalPages;
            ViewBag.CurrentPage = page;

            return View(result);
        }

        [HttpPost]
        public IActionResult FilterVehicles(string vehicleType, string make, string model,
            int? yearFrom, int? yearTo, decimal? priceFrom, decimal? priceTo,
            string transmissionType, string fuelType, string vinCode,
            int? motorcycleEngineFrom, int? motorcycleEngineTo, string sortOrder, int page = 1)
        {
            int pageSize = 10;

            var result = _vehicleRepository.GetFilteredVehiclesPaged(
                vehicleType, make, model, yearFrom, yearTo, priceFrom, priceTo,
                transmissionType, fuelType, vinCode, motorcycleEngineFrom,
                motorcycleEngineTo, page, pageSize, sortOrder);
            AttachAdditionalPhotos(result);

            ViewBag.TotalPages = result.TotalPages;
            ViewBag.CurrentPage = page;

            return PartialView("_VehicleListPartial", result);
        }

        /// <summary>Fills AdditionalPhotos for every vehicle on the page, so the cards can show a photo slider.</summary>
        private void AttachAdditionalPhotos(PagedVehiclesResult result)
        {
            if (result?.Vehicles == null || result.Vehicles.Count == 0)
                return;

            var photos = _vehicleRepository.GetAdditionalPhotosForVehicles(result.Vehicles.Select(v => v.Id));
            foreach (var vehicle in result.Vehicles)
            {
                if (photos.TryGetValue(vehicle.Id, out var list))
                    vehicle.AdditionalPhotos = list;
            }
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
