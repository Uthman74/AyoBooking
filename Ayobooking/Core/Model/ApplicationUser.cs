using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Model
{
    public class ApplicationUser : IdentityUser
    {
        public string Password { get; set; }
        public string ComfirmPassword { get; set; }
        public bool Active { get; set; }
        public bool Deleted { get; set; }
        public bool IsAdmin { get; set; }
  
    }
}
