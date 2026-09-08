using Entities.DTOs.AuthDTOs;
using Entities.Entities.Users;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface IAuthService 
    {
        public Task<IdentityResult> Register(RegisterDTO model);

        public Task<TokenDTO?> Login (LoginDTO model);

        public Task<TokenDTO?> RefreshToken(RefreshTokenDTO model);

        public Task Logout(string userId);
        
    }
}
