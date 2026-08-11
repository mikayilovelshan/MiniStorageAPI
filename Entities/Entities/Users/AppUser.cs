

using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities.Entities.Users
{
    public class AppUser : IdentityUser<Guid>
    {
       public string Name { get; set; }

       public string Surname { get; set; }

        public string? RefreshToken { get; set; }

        public DateTime? RefreshTokenEndDate { get; set; }


    }
}
