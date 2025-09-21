using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AuthService.Models
{
    public class LoginResponse
    {
        public bool IsValid { get; set; }
        public string Message { get; set; } = "";
    }
}