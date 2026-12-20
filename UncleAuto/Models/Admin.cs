using System;
using System.Collections.Generic;
using System.Linq;

namespace UncleAuto.Models
{
    public class Admin
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
    }
}