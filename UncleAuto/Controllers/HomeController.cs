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

        public ActionResult GetSoldVehicles()
        {
            List<Vehicle> SoldVehicles = _vehicleRepository.GetSoldVehicles();
            return View(SoldVehicles);
        }

       
    }
}