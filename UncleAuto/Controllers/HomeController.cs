using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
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

            List<Vehicle> activeVehicles = _vehicleRepository.GetActiveVehicles();
            return View(activeVehicles);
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
    }
}