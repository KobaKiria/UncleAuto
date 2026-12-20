using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UncleAuto.Helpers;
using UncleAuto.Models;
using UncleAuto.Repository;

namespace UncleAuto.Controllers
{
    // Every action in this controller requires a logged-in admin, except the ones marked [AllowAnonymous].
    [Authorize]
    public class AdminController : Controller
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

        private readonly VehicleRepository _vehicleRepository;
        private readonly AdminRepository _adminRepository;
        private readonly ILogger<AdminController> _logger;
        private readonly string _photoFolderPath;

        public AdminController(
            VehicleRepository vehicleRepository,
            AdminRepository adminRepository,
            IWebHostEnvironment environment,
            IConfiguration configuration,
            ILogger<AdminController> logger)
        {
            _vehicleRepository = vehicleRepository;
            _adminRepository = adminRepository;
            _logger = logger;

            var photoFolder = configuration["VehiclePhotoPath"] ?? "UcleAutoPhotos";
            _photoFolderPath = Path.Combine(environment.WebRootPath, photoFolder);
            Directory.CreateDirectory(_photoFolderPath);
        }

        public IActionResult Admin()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var admin = _adminRepository.GetAdminByUsername(username);
            if (admin != null && admin.PasswordHash == PasswordHelper.HashPassword(password ?? string.Empty))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, admin.Id.ToString()),
                    new Claim(ClaimTypes.Name, admin.Username),
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
                return RedirectToAction("Admin", "Admin");
            }

            ViewBag.Error = "Invalid username or password";
            return View();
        }

        public IActionResult AddModelAndMake()
        {
            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        [HttpPost]
        public IActionResult AddNewCar(Vehicle car, IFormFile MainPhotoFile, List<IFormFile> AdditionalPhotoFiles)
        {
            try
            {
                if (MainPhotoFile == null || MainPhotoFile.Length == 0)
                    return Json(new { success = false, message = "Main photo is required." });

                if (!IsAllowedPhoto(MainPhotoFile))
                    return Json(new { success = false, message = "Only JPG and PNG formats are allowed." });

                car.MainPhoto = SavePhoto(MainPhotoFile);

                int newCarId = _vehicleRepository.AddNewCar(car);
                if (newCarId == 0)
                    return Json(new { success = false, message = "Could not add the car to the database." });

                foreach (var file in AdditionalPhotoFiles ?? new List<IFormFile>())
                {
                    if (file == null || file.Length == 0)
                        continue;

                    if (!IsAllowedPhoto(file))
                        return Json(new { success = false, message = "Only JPG and PNG formats are allowed." });

                    _vehicleRepository.AddAdditionalPhoto(newCarId, SavePhoto(file));
                }

                return Json(new { success = true, message = "Car and all photos added successfully.", vehicleId = newCarId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding a new car");
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Public: the search form on the home page uses these lists too.
        [AllowAnonymous]
        public IActionResult GetCarMakes()
        {
            return Json(_vehicleRepository.GetCarMakes());
        }

        // Public: the search form on the home page uses these lists too.
        [AllowAnonymous]
        public IActionResult GetCarModels(string makeName)
        {
            return Json(_vehicleRepository.GetCarModels(makeName));
        }

        // Public: the search form on the home page uses these lists too.
        [AllowAnonymous]
        public IActionResult GetMotorcycleMakes()
        {
            return Json(_vehicleRepository.GetMotorcycleMakes());
        }

        // Public: the search form on the home page uses these lists too.
        [AllowAnonymous]
        public IActionResult GetMotorcycleModels(string makeName)
        {
            return Json(_vehicleRepository.GetMotorcycleModels(makeName));
        }

        [HttpPost]
        public IActionResult AddNewMotorcycle(Vehicle motorcycle, IFormFile MainPhotoFile, List<IFormFile> AdditionalPhotoFiles)
        {
            try
            {
                if (MainPhotoFile == null || MainPhotoFile.Length == 0)
                    return Json(new { success = false, message = "Main photo is required." });

                if (!IsAllowedPhoto(MainPhotoFile))
                    return Json(new { success = false, message = "Only JPG and PNG formats are allowed." });

                motorcycle.MainPhoto = SavePhoto(MainPhotoFile);

                int newMotorcycleId = _vehicleRepository.AddNewmotorcycle(motorcycle);
                if (newMotorcycleId == 0)
                    return Json(new { success = false, message = "Could not add the motorcycle." });

                AddNewAdditionalPhotos(newMotorcycleId, AdditionalPhotoFiles);

                return Json(new { success = true, message = "Motorcycle added successfully.", vehicleId = newMotorcycleId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding a new motorcycle");
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult DeleteVehicle(int vehicleId)
        {
            try
            {
                _vehicleRepository.DeleteVehicle(vehicleId);
                return Json(new { success = true, message = "Vehicle is Deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting vehicle {VehicleId}", vehicleId);
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult MakeVehicleSold(int vehicleId, string sellingNote)
        {
            try
            {
                _vehicleRepository.MakeVehicleSold(vehicleId, sellingNote);
                return Json(new { success = true, message = "Vehicle was added into Sold vehicles successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking vehicle {VehicleId} as sold", vehicleId);
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult MakeVehicleUnsold(int vehicleId)
        {
            try
            {
                _vehicleRepository.MakeVehicleUnSold(vehicleId);
                return Json(new { success = true, message = "Vehicle was added For Sale successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking vehicle {VehicleId} as unsold", vehicleId);
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult EditCarDetails(int VehicleId)
        {
            var car = _vehicleRepository.GetCarById(VehicleId);
            if (car == null)
                return NotFound();

            car.CarComfortFeatures = _vehicleRepository.GetCarComfortFeatures(VehicleId);
            car.CarInteriorFeatures = _vehicleRepository.GetCarInteriorByCarId(VehicleId);
            car.CarMultimediaFeatures = _vehicleRepository.GetCarMultimediaByCarId(VehicleId);
            car.CarSafetyFeatures = _vehicleRepository.GetCarSafetyByCarId(VehicleId);
            car.CarOtherFeatures = _vehicleRepository.GetCarOtherFeaturesByCarId(VehicleId);
            car.AdditionalPhotos = _vehicleRepository.GetAdditionalPhotos(VehicleId);

            return View(car);
        }

        [HttpPost]
        public IActionResult UpdateCar(Vehicle car, IFormFile MainPhotoFile,
            List<IFormFile> AdditionalPhotoFiles, List<string> ExistingAdditionalPhotoFiles)
        {
            try
            {
                if (MainPhotoFile != null && MainPhotoFile.Length > 0)
                {
                    if (!IsAllowedPhoto(MainPhotoFile))
                        return Json(new { success = false, message = "Only JPG and PNG formats are allowed for main photo." });

                    DeletePhotoFile(car.MainPhoto);
                    car.MainPhoto = SavePhoto(MainPhotoFile);
                }

                bool updateResult = _vehicleRepository.UpdateCar(car);
                bool updatePhotosResult = RemoveDeletedAdditionalPhotos(car.Id, ExistingAdditionalPhotoFiles);

                if (!updateResult && !updatePhotosResult)
                    return Json(new { success = false, message = "Could not update car details in the database." });

                AddNewAdditionalPhotos(car.Id, AdditionalPhotoFiles);

                return Json(new { success = true, message = "Vehicle updated successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating car {VehicleId}", car?.Id);
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        public IActionResult EditMotorcycleDetails(int VehicleId)
        {
            var motorcycle = _vehicleRepository.GetMotorcycleById(VehicleId);
            if (motorcycle == null)
                return NotFound();

            motorcycle.MotorcycleComfortFeatures = _vehicleRepository.GetMotorcycleComfort(VehicleId);
            motorcycle.MotorcycleOtherFeatures = _vehicleRepository.GetMotorcycleOtherFeatures(VehicleId);
            motorcycle.MotorcycleSafetyFeatures = _vehicleRepository.GetMotorcycleSafetyFeatures(VehicleId);
            motorcycle.AdditionalPhotos = _vehicleRepository.GetAdditionalPhotos(VehicleId);

            return View(motorcycle);
        }

        public IActionResult UpdateMotorcycle(Vehicle motorcycle, IFormFile MainPhotoFile,
            List<IFormFile> AdditionalPhotoFiles, List<string> ExistingAdditionalPhotoFiles)
        {
            try
            {
                if (MainPhotoFile != null && MainPhotoFile.Length > 0)
                {
                    if (!IsAllowedPhoto(MainPhotoFile))
                        return Json(new { success = false, message = "Only JPG and PNG formats are allowed for main photo." });

                    DeletePhotoFile(motorcycle.MainPhoto);
                    motorcycle.MainPhoto = SavePhoto(MainPhotoFile);
                }

                bool updateResult = _vehicleRepository.UpdateMotorcycle(motorcycle);
                bool updatePhotosResult = RemoveDeletedAdditionalPhotos(motorcycle.Id, ExistingAdditionalPhotoFiles);

                if (!updateResult && !updatePhotosResult)
                    return Json(new { success = false, message = "Could not update motorcycle details in the database." });

                AddNewAdditionalPhotos(motorcycle.Id, AdditionalPhotoFiles);

                return Json(new { success = true, message = "Vehicle updated successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating motorcycle {VehicleId}", motorcycle?.Id);
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        public IActionResult AddCarMake(string carMake)
        {
            _vehicleRepository.AddCarMake(carMake);
            return Json(new { success = true, message = "Car Make Added successfully." });
        }

        public IActionResult AddMotorcycleMake(string motorcycleMake)
        {
            _vehicleRepository.AddMotorcycleMake(motorcycleMake);
            return Json(new { success = true, message = "Motorcycle Make Added successfully." });
        }

        public IActionResult AddCarModel(int makeID, string carModel)
        {
            _vehicleRepository.AddCarModel(makeID, carModel);
            return Json(new { success = true, message = "Car Model Added successfully." });
        }

        public IActionResult AddMotorcycleModel(int makeID, string motorcycleModel)
        {
            _vehicleRepository.AddMotorcycleModel(makeID, motorcycleModel);
            return Json(new { success = true, message = "Motorcycle Model Added successfully." });
        }

        // ---------- Photo helpers ----------

        private static bool IsAllowedPhoto(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            return AllowedExtensions.Contains(extension);
        }

        /// <summary>Saves the photo under a new random name and returns that name.</summary>
        private string SavePhoto(IFormFile file)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName).ToLowerInvariant();
            using var stream = new FileStream(Path.Combine(_photoFolderPath, fileName), FileMode.Create);
            file.CopyTo(stream);
            return fileName;
        }

        private void DeletePhotoFile(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return;

            // Path.GetFileName prevents paths like "../../web.config" from escaping the photo folder.
            var path = Path.Combine(_photoFolderPath, Path.GetFileName(fileName));
            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);
        }

        /// <summary>Deletes additional photos that the admin removed in the edit form.</summary>
        private bool RemoveDeletedAdditionalPhotos(int vehicleId, List<string> photosToKeep)
        {
            bool result = true;
            var currentPhotos = _vehicleRepository.GetAdditionalPhotos(vehicleId) ?? new List<string>();
            var photosToDelete = currentPhotos.Except(photosToKeep ?? new List<string>()).ToList();

            foreach (var photo in photosToDelete)
            {
                DeletePhotoFile(photo);
                result = _vehicleRepository.DeleteAdditionalPhoto(vehicleId, photo);
            }

            return result;
        }

        private void AddNewAdditionalPhotos(int vehicleId, List<IFormFile> files)
        {
            foreach (var file in files ?? new List<IFormFile>())
            {
                if (file == null || file.Length == 0 || !IsAllowedPhoto(file))
                    continue;

                _vehicleRepository.AddAdditionalPhoto(vehicleId, SavePhoto(file));
            }
        }
    }
}
