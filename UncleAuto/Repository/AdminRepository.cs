using Dapper;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq;
using UncleAuto.Models;

namespace UncleAuto.Repository
{
    public class AdminRepository
    {
        private readonly string _connectionString;

        public AdminRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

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