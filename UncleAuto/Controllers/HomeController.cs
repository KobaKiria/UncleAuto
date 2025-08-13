using Fluent.Infrastructure.FluentModel;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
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

        public ActionResult Index()
        {
            int pageSize = 10;
            int pageNumber = 1;

            var vehicles = _vehicleRepository.GetFilteredVehiclesPaged(
                null, null, null, null, null, null, null, null, null, null, null, null,
                pageNumber, pageSize, "date_desc"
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

        public ActionResult GetSoldVehicles(string sortOrder, int page = 1)
        {
            if (string.IsNullOrEmpty(sortOrder))
                sortOrder = "soldDate_desc"; 

            int pageSize = 10;

            var result  = _vehicleRepository.GetSoldVehicles(page, pageSize, sortOrder);

            ViewBag.TotalPages = result.TotalPages;
            ViewBag.CurrentPage = page;

            return View(result);
        }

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

    }
}