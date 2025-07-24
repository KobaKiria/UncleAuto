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
using UncleAuto.Helpers;
using UncleAuto.Fileter;

namespace UncleAuto.Controllers
{
    public class AdminController : Controller
    {
        private readonly VehicleRepository _vehicleRepository;
        private readonly AdminRepository _adminRepository;

        public AdminController()
        {
            _vehicleRepository = new VehicleRepository();
            _adminRepository = new AdminRepository();
        }

        [AdminAuthorize]
        public ActionResult Admin()
        {
            return View();
        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var admin = _adminRepository.GetAdminByUsername(username);
            if (admin != null)
            {
                var inputPasswordHash = PasswordHelper.HashPassword(password);
                if (admin.PasswordHash == inputPasswordHash)
                {
                    Session["AdminId"] = admin.Id;
                    return RedirectToAction("Admin", "Admin"); 
                }
            }

            ViewBag.Error = "Invalid username or password";
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        [AdminAuthorize]
        [HttpPost]
        public JsonResult AddNewCar(Vehicle car, HttpPostedFileBase MainPhotoFile, IEnumerable<HttpPostedFileBase> AdditionalPhotoFiles)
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

                int newCarId = _vehicleRepository.AddNewCar(car);

                if (newCarId == 0)
                {
                    return Json(new { success = false, message = "Could not add the car to the database." });
                }


                if (AdditionalPhotoFiles != null && AdditionalPhotoFiles.Any())
                {
                    foreach (var file in AdditionalPhotoFiles)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string additionalPhotoExtension = Path.GetExtension(file.FileName)?.ToLower();
                            if (!allowedExtensions.Contains(additionalPhotoExtension))
                            {
                                return Json(new { success = false, message = "Only JPG and PNG formats are allowed." });
                            }

                            string newAdditionalFileName = Guid.NewGuid().ToString() + additionalPhotoExtension;
                            string additionalFilePath = Path.Combine(uploadPath, newAdditionalFileName);

                            try
                            {
                                file.SaveAs(additionalFilePath);

                                _vehicleRepository.AddAdditionalPhoto(newCarId, newAdditionalFileName);
                            }
                            catch (Exception ex)
                            {
                                return Json(new { success = false, message = ex });
                            }
                        }
                    }
                }

                return Json(new { success = true, message = "Car and all photos added successfully." });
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

        [AdminAuthorize]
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

        [AdminAuthorize]
        public JsonResult DeleteVehicle(int vehicleId)
        {
            try
            {
                _vehicleRepository.DeleteVehicle(vehicleId);
                return Json(new { success = true, message = "Vehicle is Deleted successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [AdminAuthorize]
        public JsonResult MakeVehicleSold(int vehicleId, string sellingNote)
        {
            try
            {
                _vehicleRepository.MakeVehicleSold(vehicleId, sellingNote);
                return Json(new { success = true, message = "Vehicle was added into Sold vehicles successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [AdminAuthorize]
        public JsonResult MakeVehicleUnsold(int vehicleId)
        {
            try
            {
                _vehicleRepository.MakeVehicleUnSold(vehicleId);
                return Json(new { success = true, message = "Vehicle was added For Sale successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [AdminAuthorize]
        public ActionResult EditCarDetails(int VehicleId)
        {
            var car = _vehicleRepository.GetCarById(VehicleId);
            car.CarComfortFeatures = _vehicleRepository.GetCarComfortFeatures(VehicleId);
            car.CarInteriorFeatures = _vehicleRepository.GetCarInteriorByCarId(VehicleId);
            car.CarMultimediaFeatures = _vehicleRepository.GetCarMultimediaByCarId(VehicleId);
            car.CarSafetyFeatures = _vehicleRepository.GetCarSafetyByCarId(VehicleId);
            car.CarOtherFeatures = _vehicleRepository.GetCarOtherFeaturesByCarId(VehicleId);
            return View(car);
        }

        public ActionResult UpdateCar(Vehicle car, HttpPostedFileBase MainPhotoFile)
        {
            try
            {
                if (MainPhotoFile != null && MainPhotoFile.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(MainPhotoFile.FileName);
                    string uploadPath = Server.MapPath("~/UcleAutoPhotos/");

                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }

                    string filePath = Path.Combine(uploadPath, fileName);

                    MainPhotoFile.SaveAs(filePath);
                    car.MainPhoto = fileName;
                }
                _vehicleRepository.UpdateCar(car);
                    return Json(new { success = true, message = "Vehicle Updated Successfully." });
                
                }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [AdminAuthorize]
        public ActionResult EditMotorcycleDetails(int VehicleId)
        {
            var motorcycle = _vehicleRepository.GetMotorcycleById(VehicleId);
            motorcycle.MotorcycleComfortFeatures = _vehicleRepository.GetMotorcycleComfort(VehicleId);
            motorcycle.MotorcycleOtherFeatures = _vehicleRepository.GetMotorcycleOtherFeatures(VehicleId);
            motorcycle.MotorcycleSafetyFeatures = _vehicleRepository.GetMotorcycleSafetyFeatures(VehicleId);

            return View(motorcycle);
        }
        
        public ActionResult UpdateMotorcycle(Vehicle motorcycle, HttpPostedFileBase MainPhotoFile)
        {
            try
            {
                if (MainPhotoFile != null && MainPhotoFile.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(MainPhotoFile.FileName);
                    string uploadPath = Server.MapPath("~/UcleAutoPhotos/");

                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }

                    string filePath = Path.Combine(uploadPath, fileName);

                    MainPhotoFile.SaveAs(filePath);
                    motorcycle.MainPhoto = fileName;
                }
                _vehicleRepository.UpdateMotorcycle(motorcycle);
                return Json(new { success = true, message = "Vehicle Updated Successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}