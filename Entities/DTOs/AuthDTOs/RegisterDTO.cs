using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.DTOs.AuthDTOs
{
    public record RegisterDTO
        (string Name, string Surname, string Email, string Password, string ConfirmPassword);
}
