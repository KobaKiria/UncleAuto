using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq;
using UncleAuto.Models;
using Dapper;
using UncleAuto.Models.Features;

namespace UncleAuto.Repository
{
    public class VehicleRepository
    {
        private readonly string _connectionString;

        public VehicleRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Vehicle> GetActiveVehicles()
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                return connection.Query<Vehicle>("GetActiveVehicles", commandType: CommandType.StoredProcedure).ToList();
            }
        }
        public List<string> GetAdditionalPhotos(int VehicleId)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var m = new DynamicParameters();
                m.Add("VehicleId", VehicleId);

                return connection.Query<string>("sp_GetAdditionalPhotos", m, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        /// <summary>
        /// Loads the additional photos of many vehicles with one query (used by the vehicle list slider).
        /// </summary>
        public Dictionary<int, List<string>> GetAdditionalPhotosForVehicles(IEnumerable<int> vehicleIds)
        {
            var ids = vehicleIds?.Distinct().ToList() ?? new List<int>();
            if (ids.Count == 0)
                return new Dictionary<int, List<string>>();

            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var rows = connection.Query<(int VehicleID, string ImageName)>(
                    "SELECT VehicleID, ImageName FROM AdditionalPhotos WHERE VehicleID IN @ids ORDER BY ID",
                    new { ids });

                return rows
                    .GroupBy(r => r.VehicleID)
                    .ToDictionary(g => g.Key, g => g.Select(r => r.ImageName).ToList());
            }
        }

        public Vehicle GetCarById(int VehicleId)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var m = new DynamicParameters();
                m.Add("VehicleId", VehicleId);
                return WithMissingColumns(connection.Query<Vehicle>("GetCarById", m, commandType: CommandType.StoredProcedure).FirstOrDefault());
            }
        }
        public Vehicle GetMotorcycleById(int VehicleId)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var m = new DynamicParameters();
                m.Add("VehicleId", VehicleId);
                return WithMissingColumns(connection.Query<Vehicle>("GetMotorcycleById", m, commandType: CommandType.StoredProcedure).FirstOrDefault());
            }
        }

        /// <summary>The GetCarById/GetMotorcycleById procedures do not return IsSold and TransmissionType.</summary>
        private Vehicle WithMissingColumns(Vehicle vehicle)
        {
            if (vehicle == null)
                return null;
            var state = GetVehicleState(vehicle.Id);
            if (state != null)
            {
                vehicle.IsSold = state.IsSold;
                vehicle.TransmissionType = state.TransmissionType;
            }
            return vehicle;
        }

        public CarComfort GetCarComfortFeatures(int VehicleId)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var m = new DynamicParameters();
                m.Add("VehicleId", VehicleId);
                return connection.Query<CarComfort>("GetCarComfortByCarId", m, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }
        public CarInterior GetCarInteriorByCarId(int VehicleId)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var m = new DynamicParameters();
                m.Add("VehicleId", VehicleId);
                return connection.Query<CarInterior>("GetCarInteriorByCarId", m, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }
        public CarMultimedia GetCarMultimediaByCarId(int VehicleId)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var m = new DynamicParameters();
                m.Add("VehicleId", VehicleId);
                return connection.Query<CarMultimedia>("GetCarMultimediaByCarId", m, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }
        public CarSafety GetCarSafetyByCarId(int VehicleId)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var m = new DynamicParameters();
                m.Add("VehicleId", VehicleId);
                return connection.Query<CarSafety>("GetCarSafetyByCarId", m, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }
        public CarOtherFeature GetCarOtherFeaturesByCarId(int VehicleId)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var m = new DynamicParameters();
                m.Add("VehicleId", VehicleId);
                return connection.Query<CarOtherFeature>("GetCarOtherFeaturesByCarId", m, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }
        public MotorcycleComfort GetMotorcycleComfort(int VehicleId)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var m = new DynamicParameters();
                m.Add("VehicleId", VehicleId);
                return connection.Query<MotorcycleComfort>("GetMotorcycleComfort", m, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }
        public MotorcycleOtherFeature GetMotorcycleOtherFeatures(int VehicleId)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var m = new DynamicParameters();
                m.Add("VehicleId", VehicleId);
                return connection.Query<MotorcycleOtherFeature>("GetMotorcycleOtherFeatures", m, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }
        public MotorcycleSafetyFeatures GetMotorcycleSafetyFeatures(int VehicleId)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var m = new DynamicParameters();
                m.Add("VehicleId", VehicleId);
                return connection.Query<MotorcycleSafetyFeatures>("GetMotorcycleSafetyByMotorcycleId", m, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }
        public int AddNewCar(Vehicle car)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                try
                {
                    var m = new DynamicParameters();
                    m.Add("Title", car.Title);
                    m.Add("Make", car.Make);
                    m.Add("Model", car.Model);
                    m.Add("Year", car.Year);
                    m.Add("Price", car.Price);
                    m.Add("Transmission", car.TransmissionType.ToString());
                    m.Add("InteriorColor", car.InteriorColor.ToString());
                    m.Add("DriveWheels", car.DriveWheels.ToString());
                    m.Add("ExteriorColor", car.ExteriorColor.ToString());
                    m.Add("Category", car.Category.ToString());
                    m.Add("VinCode", (car.VinCode ?? string.Empty));
                    m.Add("Description", (car.Description ?? string.Empty));
                    m.Add("Mileage", car.Mileage);
                    m.Add("FuelType", car.FuelType.ToString());
                    m.Add("Cylinders", car.Cylinders.ToString());
                    m.Add("InteriorMaterial", car.InteriorMaterial.ToString());
                    m.Add("EngineVolume", car.EngineVolume);
                    m.Add("HasTurbo", car.Turbo);
                    m.Add("MainPhoto", (car.MainPhoto ?? string.Empty));
                    m.Add("Location", (car.Location ?? string.Empty));
                    m.Add("IsSold", car.IsSold.ToString());

                    // car comfort features
                    m.Add("ClimateControl", car.CarComfortFeatures?.ClimateControl ?? false);
                    m.Add("HeatedSteeringWheel", car.CarComfortFeatures?.HeatedSteeringWheel ?? false);
                    m.Add("HeatedSeats", car.CarComfortFeatures?.HeatedSeats ?? false);
                    m.Add("VentilatedSeats", car.CarComfortFeatures?.VentilatedSeats ?? false);
                    m.Add("ElectricWindows", car.CarComfortFeatures?.ElectricWindows ?? false);
                    m.Add("ElectricMirrors", car.CarComfortFeatures?.ElectricMirrors ?? false);
                    m.Add("PowerSteering", car.CarComfortFeatures?.PowerSteering ?? false);
                    m.Add("CentralLocking", car.CarComfortFeatures?.CentralLocking ?? false);
                    m.Add("StartSystem", car.CarComfortFeatures?.StartStopSystem ?? false);

                    // Car Interior Features
                    m.Add("SunRoof", car.CarInteriorFeatures?.Sunroof ?? false);
                    m.Add("SeatHeating", car.CarInteriorFeatures?.SeatHeating ?? false);
                    m.Add("SeatMemory", car.CarInteriorFeatures?.SeatMemory ?? false);

                    // Car Safety Features
                    m.Add("ABS", car.CarSafetyFeatures?.ABS ?? false);
                    m.Add("StabilityControl", car.CarSafetyFeatures?.StabilityControlSystem ?? false);
                    m.Add("Airbags", car.CarSafetyFeatures?.Airbags ?? false);
                    m.Add("CentralLockingSystem", car.CarSafetyFeatures?.CentralLockingSystem ?? false);
                    m.Add("ParkingSensors", car.CarSafetyFeatures?.ParkingSensors ?? false);

                    // Car Multimedia Features
                    m.Add("CD", car.CarMultimediaFeatures?.CDPlayer ?? false);
                    m.Add("AUX", car.CarMultimediaFeatures?.AUX ?? false);
                    m.Add("Bluetooth", car.CarMultimediaFeatures?.Bluetooth ?? false);
                    m.Add("OnBoardComputer", car.CarMultimediaFeatures?.OnBoardComputer ?? false);

                    // Car Other Features
                    m.Add("AlloyWheels", car.CarOtherFeatures?.AlloyWheels ?? false);
                    m.Add("CruiseControl", car.CarOtherFeatures?.CruiseControl ?? false);
                    m.Add("LightSensor", car.CarOtherFeatures?.LightSensor ?? false);


                    return connection.Query<int>("AddNewCar", m, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
                catch (Exception)
                {
                    return 0;
                }

            }

        }

        /// <summary>Columns that GetCarById/GetMotorcycleById do not return: cover photo, sold flag, transmission (null if the vehicle does not exist).</summary>
        public VehicleState GetVehicleState(int vehicleId)
        {
            using IDbConnection connection = new SqlConnection(_connectionString);
            return connection.QueryFirstOrDefault<VehicleState>(
                "SELECT MainPhoto, IsSold, TransmissionType FROM Vehicles WHERE Id = @vehicleId", new { vehicleId });
        }

        public void AddAdditionalPhoto(int vehicleId, string imageName)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                try
                {
                    var m = new DynamicParameters();
                    m.Add("VehicleID", vehicleId);
                    m.Add("ImageName", imageName);

                    connection.Execute("sp_AddAdditionalPhoto", m, commandType: CommandType.StoredProcedure);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error adding additional photo for Vehicle ID {vehicleId}: {ex.Message}");
                }
            }
        }

        public bool  DeleteAdditionalPhoto(int vehicleId, string imageName)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                try
                {
                    var m = new DynamicParameters();
                    m.Add("VehicleID", vehicleId);
                    m.Add("ImageName", imageName);

                    var rowsAffected = connection.Execute("sp_DeleteAdditionalPhoto", m, commandType: CommandType.StoredProcedure);
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting additional photo for Vehicle ID {vehicleId}: {ex.Message}");
                    return false;
                }
            }
        }
        public List<CarMake> GetCarMakes()
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                return connection.Query<CarMake>("SELECT MakeId, MakeName FROM CarMake").ToList();
            }
        }

        public List<CarModel> GetCarModels(string makeName)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@MakeName", makeName);

                return connection.Query<CarModel>(
                    "GetCarModels", parameters, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<MotorcycleMake> GetMotorcycleMakes()
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                return connection.Query<MotorcycleMake>("SELECT MakeId, MakeName FROM MotorcycleMake").ToList();
            }
        }
        public List<MotorcycleModel> GetMotorcycleModels(string makeName)
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@MakeName", makeName);

                    return connection.Query<MotorcycleModel>(
                        "GetMotorcycleModels", parameters, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }

        }

        public int AddNewmotorcycle(Vehicle motorcycle)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                try
                {
                    var m = new DynamicParameters();
                    m.Add("Title", motorcycle.Title);
                    m.Add("Make", motorcycle.Make);
                    m.Add("Model", motorcycle.Model);
                    m.Add("Year", motorcycle.Year);
                    m.Add("Price", motorcycle.Price);
                    m.Add("Transmission", motorcycle.TransmissionType.ToString());
                    m.Add("ExteriorColor", motorcycle.ExteriorColor.ToString());
                    m.Add("VinCode", (motorcycle.VinCode ?? string.Empty));
                    m.Add("Description", (motorcycle.Description ?? string.Empty));
                    m.Add("Mileage", motorcycle.Mileage);
                    m.Add("Cylinders", motorcycle.Cylinders.ToString());
                    m.Add("CC", motorcycle.MotorcycleCC);
                    m.Add("MainPhoto", (motorcycle.MainPhoto ?? string.Empty));
                    m.Add("Location", (motorcycle.Location ?? string.Empty));
                    m.Add("FuelType", motorcycle.FuelType.ToString());
                    m.Add("IsSold", motorcycle.IsSold.ToString());

                    // Motorcycle comfort features
                    m.Add("Windshield", motorcycle.MotorcycleComfortFeatures?.Windshield ?? false);
                    m.Add("ElectricStarter", motorcycle.MotorcycleComfortFeatures?.ElectricStarter ?? false);

                    // Motorcycle Safety Features
                    m.Add("ABS", motorcycle.MotorcycleSafetyFeatures?.ABS ?? false);

                    // Motorcycle Other Features
                    m.Add("LuggageRack", motorcycle.MotorcycleOtherFeatures?.LuggageRack ?? false);


                    connection.Execute("AddNewMotorcycle", m, commandType: CommandType.StoredProcedure);

                    return connection.QueryFirstOrDefault<int>(
                        "SELECT TOP 1 Id FROM Vehicles WHERE MainPhoto = @MainPhoto ORDER BY Id DESC",
                        new { MainPhoto = motorcycle.MainPhoto });
                }
                catch (Exception)
                {
                    return 0;
                }

            }


        }

        public bool DeleteVehicle(int vehicleId)
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {

                    var m = new DynamicParameters();
                    m.Add("VehicleId", vehicleId);

                    var rowsAffected = connection.Execute("DeleteVehicle", m, commandType: CommandType.StoredProcedure);
                    return rowsAffected > 0;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool MakeVehicleSold(int vehicleId, string sellingNote)
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {

                    var m = new DynamicParameters();
                    m.Add("VehicleId", vehicleId);
                    m.Add("SellingNote", sellingNote);

                    var rowsAffected = connection.Execute("MakeVehicleSold", m, commandType: CommandType.StoredProcedure);
                    return rowsAffected > 0;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void MakeVehicleUnSold(int vehicleId) 
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {

                    var m = new DynamicParameters();
                    m.Add("VehicleId", vehicleId);

                    connection.Execute("MakeVehicleUnSold", m, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public bool UpdateCar(Vehicle car)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var m = new DynamicParameters();
                m.Add("@Id", car.Id);
                m.Add("@Title", car.Title);
                m.Add("@Mileage", car.Mileage);
                m.Add("@Make", car.Make);
                m.Add("@Model", car.Model);
                m.Add("@FuelType", car.FuelType.ToString());
                m.Add("@Cylinders", car.Cylinders);
                m.Add("@TransmissionType", car.TransmissionType.ToString());
                m.Add("@ExteriorColor", car.ExteriorColor.ToString());
                m.Add("@InteriorColor", car.InteriorColor.ToString());
                m.Add("@InteriorMaterial", car.InteriorMaterial.ToString());
                m.Add("@DriveWheels", car.DriveWheels.ToString());
                m.Add("@EngineVolume", car.EngineVolume);
                m.Add("@Category", car.Category.ToString());
                m.Add("@Turbo", car.Turbo);
                m.Add("@VinCode", car.VinCode ?? string.Empty);
                m.Add("@Year", car.Year);
                m.Add("@Price", car.Price);
                m.Add("@Location", car.Location ?? string.Empty);
                m.Add("@Description", car.Description ?? string.Empty);
                m.Add("@MainPhoto", car.MainPhoto);


                m.Add("@Comfort_ClimateControl", car.CarComfortFeatures?.ClimateControl ?? false);
                m.Add("@Comfort_HeatedSteeringWheel", car.CarComfortFeatures?.HeatedSteeringWheel ?? false);
                m.Add("@Comfort_HeatedSeats", car.CarComfortFeatures?.HeatedSeats ?? false);
                m.Add("@Comfort_VentilatedSeats", car.CarComfortFeatures?.VentilatedSeats ?? false);
                m.Add("@Comfort_ElectricWindows", car.CarComfortFeatures?.ElectricWindows ?? false);
                m.Add("@Comfort_ElectricMirrors", car.CarComfortFeatures?.ElectricMirrors ?? false);
                m.Add("@Comfort_PowerSteering", car.CarComfortFeatures?.PowerSteering ?? false);
                m.Add("@Comfort_CentralLocking", car.CarComfortFeatures?.CentralLocking ?? false);
                m.Add("@Comfort_StartStopSystem", car.CarComfortFeatures?.StartStopSystem ?? false);

                m.Add("@Interior_Sunroof", car.CarInteriorFeatures?.Sunroof ?? false);
                m.Add("@Interior_SeatHeating", car.CarInteriorFeatures?.SeatHeating ?? false);
                m.Add("@Interior_SeatMemory", car.CarInteriorFeatures?.SeatMemory ?? false);

                m.Add("@Safety_ABS", car.CarSafetyFeatures?.ABS ?? false);
                m.Add("@Safety_StabilityControlSystem", car.CarSafetyFeatures?.StabilityControlSystem ?? false);
                m.Add("@Safety_Airbags", car.CarSafetyFeatures?.Airbags ?? false);
                m.Add("@Safety_CentralLockingSystem", car.CarSafetyFeatures?.CentralLockingSystem ?? false);
                m.Add("@Safety_ParkingSensors", car.CarSafetyFeatures?.ParkingSensors ?? false);

                m.Add("@Multimedia_CDPlayer", car.CarMultimediaFeatures?.CDPlayer ?? false);
                m.Add("@Multimedia_AUX", car.CarMultimediaFeatures?.AUX ?? false);
                m.Add("@Multimedia_Bluetooth", car.CarMultimediaFeatures?.Bluetooth ?? false);
                m.Add("@Multimedia_OnBoardComputer", car.CarMultimediaFeatures?.OnBoardComputer ?? false);

                m.Add("@Other_AlloyWheels", car.CarOtherFeatures?.AlloyWheels ?? false);
                m.Add("@Other_CruiseControl", car.CarOtherFeatures?.CruiseControl ?? false);
                m.Add("@Other_LightSensor", car.CarOtherFeatures?.LightSensor ?? false);

                connection.Execute("UpdateCar", m, commandType: CommandType.StoredProcedure);
                return true; // errors are thrown to the caller, which logs them
            }
        }

        public bool UpdateMotorcycle(Vehicle motorcycle)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var m = new DynamicParameters();
                m.Add("Id", motorcycle.Id);
                m.Add("Title", motorcycle.Title);
                m.Add("Make", motorcycle.Make);
                m.Add("Model", motorcycle.Model);
                m.Add("Year", motorcycle.Year);
                m.Add("Price", motorcycle.Price);
                m.Add("Transmission", motorcycle.TransmissionType.ToString());
                m.Add("ExteriorColor", motorcycle.ExteriorColor.ToString());
                m.Add("VinCode", (motorcycle.VinCode ?? string.Empty));
                m.Add("Description", (motorcycle.Description ?? string.Empty));
                m.Add("Mileage", motorcycle.Mileage);
                m.Add("Cylinders", motorcycle.Cylinders.ToString());
                m.Add("CC", motorcycle.MotorcycleCC);
                m.Add("MainPhoto", (motorcycle.MainPhoto ?? string.Empty));
                m.Add("Location", (motorcycle.Location ?? string.Empty));
                m.Add("FuelType", motorcycle.FuelType.ToString());

                // Motorcycle comfort features
                m.Add("Windshield", motorcycle.MotorcycleComfortFeatures?.Windshield ?? false);
                m.Add("ElectricStarter", motorcycle.MotorcycleComfortFeatures?.ElectricStarter ?? false);

                // Motorcycle Safety Features
                m.Add("ABS", motorcycle.MotorcycleSafetyFeatures?.ABS ?? false);

                // Motorcycle Other Features
                m.Add("LuggageRack", motorcycle.MotorcycleOtherFeatures?.LuggageRack ?? false);

                connection.Execute("UpdateMotorcycle", m, commandType: CommandType.StoredProcedure);
                return true; // errors are thrown to the caller, which logs them
            }
        }

        public PagedVehiclesResult GetFilteredVehiclesPaged(
       string vehicleType, string make, string model,
       int? yearFrom, int? yearTo,
       decimal? priceFrom, decimal? priceTo,
       string transmissionType, string fuelType,
       string vinCode, int? motorcycleEngineFrom,
       int? motorcycleEngineTo, int pageNumber, int pageSize, string sortOrder)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
            {
              
                    var parameters = new DynamicParameters();
                    parameters.Add("VehicleType", vehicleType);
                    parameters.Add("Make", make);
                    parameters.Add("Model", model);
                    parameters.Add("YearFrom", yearFrom);
                    parameters.Add("YearTo", yearTo);
                    parameters.Add("PriceFrom", priceFrom);
                    parameters.Add("PriceTo", priceTo);
                    parameters.Add("FuelType", fuelType);
                    parameters.Add("TransmissionType", transmissionType);
                    parameters.Add("VinCode", vinCode);
                    parameters.Add("MotorcycleEngineFrom", motorcycleEngineFrom);
                    parameters.Add("MotorcycleEngineTo", motorcycleEngineTo);
                    parameters.Add("PageNumber", pageNumber);
                    parameters.Add("PageSize", pageSize);
                    parameters.Add("SortOrder", sortOrder);

                    using (var multi = connection.QueryMultiple("GetFilteredVehicles", parameters, commandType: CommandType.StoredProcedure))
                    {
                        var totalCount = multi.ReadFirst<int>(); 
                        var vehicles = multi.Read<Vehicle>().ToList(); 

                        int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                        return new PagedVehiclesResult
                        {
                            Vehicles = vehicles,
                            TotalPages = totalPages,
                            CurrentPage = pageNumber
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public PagedVehiclesResult GetSoldVehicles(int pageNumber, int pageSize, string sortOrder)
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {

                    var parameters = new DynamicParameters();
                    parameters.Add("PageNumber", pageNumber);
                    parameters.Add("PageSize", pageSize);
                    parameters.Add("SortOrder", sortOrder);
                    using (var multi = connection.QueryMultiple("GetSoldVehicles", parameters, commandType: CommandType.StoredProcedure))
                    {
                        var totalCount = multi.ReadFirst<int>();
                        var vehicles = multi.Read<Vehicle>().ToList();

                        int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
                        return new PagedVehiclesResult
                        {
                            Vehicles = vehicles,
                            TotalPages = totalPages,
                            CurrentPage = pageNumber
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        public void AddViewCount(int vehicleId)
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {

                    var m = new DynamicParameters();
                    m.Add("VehicleId", vehicleId);

                    connection.Execute("AddViewCount", m, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void AddCarMake(string carMake)
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {

                    var m = new DynamicParameters();
                    m.Add("carMake", carMake);

                    connection.Execute("sp_AddCarMake", m, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void AddMotorcycleMake(string motorcycleMake)
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {

                    var m = new DynamicParameters();
                    m.Add("motorcycleMake", motorcycleMake);

                    connection.Execute("sp_AddMotorcycleMake", m, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void AddCarModel(int makeID, string carModel)
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {

                    var m = new DynamicParameters();
                    m.Add("makeID", makeID);
                    m.Add("carModel", carModel);

                    connection.Execute("sp_AddCarModel", m, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void AddMotorcycleModel(int makeID, string motorcyclerModel)
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {

                    var m = new DynamicParameters();
                    m.Add("makeID", makeID);
                    m.Add("motorcyclerModel", motorcyclerModel);

                    connection.Execute("sp_AddMotorcycleModel", m, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}