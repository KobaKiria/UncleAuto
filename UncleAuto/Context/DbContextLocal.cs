//// -----------------------------------------------------------------------
//// <copyright file="DbContextLocal.cs" company="Fluent.Infrastructure">
////     Copyright © Fluent.Infrastructure. All rights reserved.
//// </copyright>
////-----------------------------------------------------------------------
/// This is a test file created by Fluent Infrastructure in order to 
/// illustrate its operation.
/// See more at: https://github.com/dn32/Fluent.Infrastructure/wiki
////-----------------------------------------------------------------------

using System.Configuration;
using System.Data.Entity;
using Fluent.Infrastructure.FluentDBContext;
using UncleAuto.Models;

namespace UncleAuto.DataBase 
{
    public class DbContextLocal : DBContext
    {
        public DbContextLocal()
           : base(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString) { }

        public DbSet<Forum> Forum { get; set; }
    }
}