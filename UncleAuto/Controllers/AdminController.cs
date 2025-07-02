using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UncleAuto.Repository;
using UncleAuto.Models;
using UncleAuto.Models.Features;
using System.IO;
using System.Configuration;

namespace UncleAuto.Controllers
{
    public class AdminController : Controller
    {
        private readonly VehicleRepository _vehicleRepository;

        public AdminController()
        {
            _vehicleRepository = new VehicleRepository();
        }
        public ActionResult Admin()
        {
            return View();
        }

        [HttpPost]
        public JsonResult AddNewCar(Vehicle car, HttpPostedFileBase MainPhotoFile)
        {
            try
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };

                if (MainPhotoFile == null || MainPhotoFile.ContentLength == 0)
                {
                    return Json(new { success = false, message = "Main photo is required." });
                }

                string extension = Path.GetExtension(MainPhotoFile.FileName)?.ToLower();
                if (!allowedExtensions.Contains(extension))
                {
                    return Json(new { success = false, message = "Only JPG and PNG formats are allowed." });
                }

                string newFileName = Guid.NewGuid().ToString() + extension;

                string uploadPath = ConfigurationManager.AppSettings["VehiclePhotoPath"];
                if (!string.IsNullOrWhiteSpace(uploadPath))
                {
                    MainPhotoFile.InputStream.Position = 0;
                    MainPhotoFile.SaveAs(Path.Combine(uploadPath, newFileName));
                }

                car.MainPhoto = newFileName;

                bool result = _vehicleRepository.AddNewCar(car);

                if (!result)
                {
                    return Json(new { success = false, message = "Could not add the car." });
                }

                return Json(new { success = true, message = "Car is added successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public ActionResult GetCarMakes()
        {
            var makes = _vehicleRepository.GetCarMakes();
            return Json(makes, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetCarModels(string makeName)
        {
            var models = _vehicleRepository.GetCarModels(makeName);
            return Json(models, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetMotorcycleMakes()
        { 
            var makes = _vehicleRepository.GetMotorcycleMakes();
            return Json(makes, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetMotorcycleModels(string makeName)
        {
            var models = _vehicleRepository.GetMotorcycleModels(makeName);
            return Json(models, JsonRequestBehavior.AllowGet);
        }

        public ActionResult AddNewMotorcycle(Vehicle motorcycle, HttpPostedFileBase MainPhotoFile)
        {
            try
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };

                if (MainPhotoFile == null || MainPhotoFile.ContentLength == 0)
                {
                    return Json(new { success = false, message = "Main photo is required." });
                }

                string extension = Path.GetExtension(MainPhotoFile.FileName)?.ToLower();
                if (!allowedExtensions.Contains(extension))
                {
                    return Json(new { success = false, message = "Only JPG and PNG formats are allowed." });
                }

                string newFileName = Guid.NewGuid().ToString() + extension;

                string uploadPath = ConfigurationManager.AppSettings["VehiclePhotoPath"];
                if (!string.IsNullOrWhiteSpace(uploadPath))
                {
                    MainPhotoFile.InputStream.Position = 0;
                    MainPhotoFile.SaveAs(Path.Combine(uploadPath, newFileName));
                }

                motorcycle.MainPhoto = newFileName;

                bool result = _vehicleRepository.AddNewmotorcycle(motorcycle);

                if (!result)
                {
                    return Json(new { success = false, message = "Could not add the motorcycle." });
                }

                return Json(new { success = true, message = "motorcycle is added successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

    }
}