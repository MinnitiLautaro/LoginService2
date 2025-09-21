using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AuthService.Models
{
    public class UserRecord
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public byte[] PasswordHash { get; set; }
        public byte[] Salt { get; set; }
        public int Iterations { get; set; }
        public bool Activo { get; set; }
    }
}