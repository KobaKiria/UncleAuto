using System;
using System.Collections.Generic;
using System.Web.Mvc;
using UncleAuto.Fileter;
using UncleAuto.Models;
using UncleAuto.Repository;


namespace UncleAuto.Controllers
{
    public class HomeController : Controller
    {
        private readonly VehicleRepository _vehicleRepository;

        public HomeController()
        {
            _vehicleRepository = new VehicleRepository();
        }
        //public ActionResult Index()
        //{
        //    var filteredVehicles = _vehicleRepository.GetFilteredVehicles( null, null, null, null, null, null, null, null, null, null, null, null);
        //    //List<Vehicle> activeVehicles = _vehicleRepository.GetActiveVehicles();
        //    return View(filteredVehicles);
        //}

        public ActionResult Index()
        {
            int pageSize = 10;
            int pageNumber = 1;
            //int skip = (page - 1) * pageSize;

            var vehicles = _vehicleRepository.GetFilteredVehiclesPaged(
                null, null, null, null, null, null, null, null, null, null, null, null,
                pageNumber, pageSize, null
            );

            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;

            return View(vehicles);
        }
        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }

        public ActionResult GetSoldVehicles()
        {
            List<Vehicle> SoldVehicles = _vehicleRepository.GetSoldVehicles();
            return View(SoldVehicles);
        }
        //[HttpPost]
        //public ActionResult FilterVehicles(string vehicleType, string make, string model, int? yearFrom, int? yearTo, decimal? priceFrom, decimal? priceTo, string transmissionType, string fuelType, string vinCode,  int? motorcycleEngineFrom, int? motorcycleEngineTo)
        //{
        //    var filteredVehicles = _vehicleRepository.GetFilteredVehicles(vehicleType,  make, model, yearFrom, yearTo, priceFrom, priceTo, transmissionType, fuelType, vinCode, motorcycleEngineFrom,  motorcycleEngineTo);
        //    return PartialView("_VehicleListPartial", filteredVehicles);
        //}

        [HttpPost]
        public ActionResult FilterVehicles(string vehicleType, string make, string model,
      int? yearFrom, int? yearTo, decimal? priceFrom, decimal? priceTo,
      string transmissionType, string fuelType, string vinCode,
      int? motorcycleEngineFrom, int? motorcycleEngineTo, string sortOrder, int page = 1)
        {
            int pageSize = 10;

            var result = _vehicleRepository.GetFilteredVehiclesPaged(
                vehicleType, make, model, yearFrom, yearTo, priceFrom, priceTo,
                transmissionType, fuelType, vinCode, motorcycleEngineFrom,
                motorcycleEngineTo, page, pageSize, sortOrder);

            ViewBag.TotalPages = result.TotalPages;
            ViewBag.CurrentPage = page;

            return PartialView("_VehicleListPartial", result);
        }



        //   public ActionResult FilterVehicles(
        //string vehicleType,
        //string make,
        //string model,
        //int? yearFrom,
        //int? yearTo,
        //decimal? priceFrom,
        //decimal? priceTo,
        //string fuelType,
        //string transmissionType,
        //string vinCode,
        //decimal? engineFrom,
        //decimal? engineTo,
        //string searchKeyword,
        //string sortOrder = "date_desc",
        //int page = 1,
        //int pageSize = 10)
        //   {
        //       var vehicles = _vehicleRepository.SearchVehicles(
        //           vehicleType, make, model, yearFrom, yearTo,
        //           priceFrom, priceTo, fuelType, transmissionType,
        //           vinCode, engineFrom, engineTo, searchKeyword,
        //           sortOrder);

        //       var paginated = vehicles
        //           .Skip((page - 1) * pageSize)
        //           .Take(pageSize)
        //           .ToList();

        //       ViewBag.CurrentPage = page;
        //       ViewBag.TotalPages = (int)Math.Ceiling((double)vehicles.Count / pageSize);

        //       return PartialView("_VehicleListPartial", paginated);
        //   }


    }
}