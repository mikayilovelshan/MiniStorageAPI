using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.DTOs.AuthDTOs
{
    public record TokenDTO
    {
        public string AccessToken { get; set; }   

        public string RefreshToken { get; set; }

        public DateTime AccessTokenExpiration { get; set; }
    }
}
