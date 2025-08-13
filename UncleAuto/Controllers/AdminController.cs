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

        public ActionResult AddModelAndMake()
        {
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

                string uploadPath = Server.MapPath(ConfigurationManager.AppSettings["VehiclePhotoPath"]);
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

                string uploadPath = Server.MapPath(ConfigurationManager.AppSettings["VehiclePhotoPath"]);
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
            car.AdditionalPhotos = _vehicleRepository.GetAdditionalPhotos(VehicleId);

            return View(car);
        }

        [HttpPost]
        public JsonResult UpdateCar(
        Vehicle car,
        HttpPostedFileBase MainPhotoFile,
        IEnumerable<HttpPostedFileBase> AdditionalPhotoFiles,
        List<string> ExistingAdditionalPhotoFiles 
    )
        {
            try
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                string uploadFolderPath = Server.MapPath("~/UcleAutoPhotos/");

                if (!Directory.Exists(uploadFolderPath))
                {
                    Directory.CreateDirectory(uploadFolderPath);
                }

                if (MainPhotoFile != null && MainPhotoFile.ContentLength > 0)
                {
                    string mainPhotoExtension = Path.GetExtension(MainPhotoFile.FileName)?.ToLower();
                    if (!allowedExtensions.Contains(mainPhotoExtension))
                    {
                        return Json(new { success = false, message = "Only JPG and PNG formats are allowed for main photo." });
                    }

                    if (!string.IsNullOrEmpty(car.MainPhoto))
                    {
                        string oldMainPhotoPath = Path.Combine(uploadFolderPath, car.MainPhoto);
                        if (System.IO.File.Exists(oldMainPhotoPath))
                        {
                            System.IO.File.Delete(oldMainPhotoPath);
                        }
                    }

                    string newMainFileName = Guid.NewGuid().ToString() + mainPhotoExtension;
                    string newMainFilePath = Path.Combine(uploadFolderPath, newMainFileName);
                    MainPhotoFile.SaveAs(newMainFilePath);
                    car.MainPhoto = newMainFileName; 
                }


                bool updateResult = _vehicleRepository.UpdateCar(car);
                bool updatePhotosResult = true;

                var currentPhotosInDb = _vehicleRepository.GetAdditionalPhotos(car.Id) ?? new List<string>();

                var photosToKeepFromUI = ExistingAdditionalPhotoFiles ?? new List<string>();

                var photosToDelete = currentPhotosInDb.Except(photosToKeepFromUI).ToList();

                foreach (var photoNameToDelete in photosToDelete)
                {
                    string filePathToDelete = Path.Combine(uploadFolderPath, photoNameToDelete);
                    if (System.IO.File.Exists(filePathToDelete))
                    {
                        System.IO.File.Delete(filePathToDelete);
                    }

                    updatePhotosResult = _vehicleRepository.DeleteAdditionalPhoto(car.Id, photoNameToDelete);
                }

                if (!updateResult && !updatePhotosResult)
                {
                    return Json(new { success = false, message = "Could not update car details in the database." });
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
                                continue;
                            }

                            string newAdditionalFileName = Guid.NewGuid().ToString() + additionalPhotoExtension;
                            string newAdditionalFilePath = Path.Combine(uploadFolderPath, newAdditionalFileName);

                            file.SaveAs(newAdditionalFilePath);
                            _vehicleRepository.AddAdditionalPhoto(car.Id, newAdditionalFileName);
                        }
                    }
                }

                return Json(new { success = true, message = "Vehicle updated successfully." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during UpdateCar: {ex.Message} - StackTrace: {ex.StackTrace}");
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        [AdminAuthorize]
        public ActionResult EditMotorcycleDetails(int VehicleId)
        {
            var motorcycle = _vehicleRepository.GetMotorcycleById(VehicleId);
            motorcycle.MotorcycleComfortFeatures = _vehicleRepository.GetMotorcycleComfort(VehicleId);
            motorcycle.MotorcycleOtherFeatures = _vehicleRepository.GetMotorcycleOtherFeatures(VehicleId);
            motorcycle.MotorcycleSafetyFeatures = _vehicleRepository.GetMotorcycleSafetyFeatures(VehicleId);
            motorcycle.AdditionalPhotos = _vehicleRepository.GetAdditionalPhotos(VehicleId);

            return View(motorcycle);
        }
        
        public ActionResult UpdateMotorcycle(Vehicle motorcycle, HttpPostedFileBase MainPhotoFile,
        IEnumerable<HttpPostedFileBase> AdditionalPhotoFiles,
        List<string> ExistingAdditionalPhotoFiles)
        {
            try
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                string uploadFolderPath = Server.MapPath("~/UcleAutoPhotos/");

                if (!Directory.Exists(uploadFolderPath))
                {
                    Directory.CreateDirectory(uploadFolderPath);
                }

                if (MainPhotoFile != null && MainPhotoFile.ContentLength > 0)
                {
                    string mainPhotoExtension = Path.GetExtension(MainPhotoFile.FileName)?.ToLower();
                    if (!allowedExtensions.Contains(mainPhotoExtension))
                    {
                        return Json(new { success = false, message = "Only JPG and PNG formats are allowed for main photo." });
                    }

                    if (!string.IsNullOrEmpty(motorcycle.MainPhoto))
                    {
                        string oldMainPhotoPath = Path.Combine(uploadFolderPath, motorcycle.MainPhoto);
                        if (System.IO.File.Exists(oldMainPhotoPath))
                        {
                            System.IO.File.Delete(oldMainPhotoPath);
                        }
                    }

                    string newMainFileName = Guid.NewGuid().ToString() + mainPhotoExtension;
                    string newMainFilePath = Path.Combine(uploadFolderPath, newMainFileName);
                    MainPhotoFile.SaveAs(newMainFilePath);
                    motorcycle.MainPhoto = newMainFileName;
                }


                bool updateResult = _vehicleRepository.UpdateMotorcycle(motorcycle);
                bool updatePhotosResult = true;

                var currentPhotosInDb = _vehicleRepository.GetAdditionalPhotos(motorcycle.Id) ?? new List<string>();

                var photosToKeepFromUI = ExistingAdditionalPhotoFiles ?? new List<string>();

                var photosToDelete = currentPhotosInDb.Except(photosToKeepFromUI).ToList();

                foreach (var photoNameToDelete in photosToDelete)
                {
                    string filePathToDelete = Path.Combine(uploadFolderPath, photoNameToDelete);
                    if (System.IO.File.Exists(filePathToDelete))
                    {
                        System.IO.File.Delete(filePathToDelete);
                    }

                    updatePhotosResult = _vehicleRepository.DeleteAdditionalPhoto(motorcycle.Id, photoNameToDelete);
                }

                if (!updateResult && !updatePhotosResult)
                {
                    return Json(new { success = false, message = "Could not update motorcycle details in the database." });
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
                                continue;
                            }

                            string newAdditionalFileName = Guid.NewGuid().ToString() + additionalPhotoExtension;
                            string newAdditionalFilePath = Path.Combine(uploadFolderPath, newAdditionalFileName);

                            file.SaveAs(newAdditionalFilePath);
                            _vehicleRepository.AddAdditionalPhoto(motorcycle.Id, newAdditionalFileName);
                        }
                    }
                }

                return Json(new { success = true, message = "Vehicle updated successfully." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during UpdateMotorcycle: {ex.Message} - StackTrace: {ex.StackTrace}");
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        public ActionResult AddCarMake(string carMake)
        {
            _vehicleRepository.AddCarMake(carMake);
            return Json(new { success = true, message = "Car Make Added successfully." });
        }
        public ActionResult AddMotorcycleMake(string motorcycleMake)
        {
            _vehicleRepository.AddMotorcycleMake(motorcycleMake);
            return Json(new { success = true, message = "Motorcycle Make Added successfully." });
        }
        public ActionResult AddCarModel(int makeID, string carModel)
        {
            _vehicleRepository.AddCarModel( makeID, carModel);
            return Json(new { success = true, message = "Car Model Added successfully." });
        }
        public ActionResult AddMotorcycleModel(int makeID, string motorcycleModel)
        {
            _vehicleRepository.AddMotorcycleModel( makeID, motorcycleModel);
            return Json(new { success = true, message = "Motorcycle Model Added successfully." });
        }

    }
}