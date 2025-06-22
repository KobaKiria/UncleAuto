using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using UncleAuto.Models;
using Dapper;
using UncleAuto.Models.Features;

namespace UncleAuto.Repository
{
    public class VehicleRepository
    {
        private static string _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ToString();
        public List<Vehicle> GetActiveVehicles()
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                return connection.Query<Vehicle>( "GetActiveVehicles", commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public Vehicle GetCarById(int VehicleId)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var m = new DynamicParameters();
                m.Add("VehicleId", VehicleId);
                return connection.Query<Vehicle>("GetCarById", m, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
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
    }
}