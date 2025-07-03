using Dapper;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using UncleAuto.Models;
using System.Configuration;

namespace UncleAuto.Repository
{
    public class AdminRepository
    {
        private static string _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ToString();
        public Admin GetAdminByUsername(string username)
        {
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Username", username);

                return connection.QueryFirstOrDefault<Admin>(
                    "GetAdminByUsername", parameters, commandType: CommandType.StoredProcedure);
            }
        }
    }
}