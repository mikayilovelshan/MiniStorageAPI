using Entities.DTOs.AuthDTOs;
using Entities.Entities.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface ITokenService
    {
       Task<TokenDTO> CreateTokenAsync(AppUser user);
    }
}
