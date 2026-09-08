using Business.Abstract;
using Entities.DTOs.AuthDTOs;
using Entities.Entities.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Business.Concrete
{
    public class AuthManager(UserManager<AppUser> _userManager,
                            RoleManager<AppRole> _roleManager,
                            ITokenService _tokenService) : IAuthService
    {
        public async Task<TokenDTO?> Login(LoginDTO model)
        {
            var user = await _userManager.FindByEmailAsync(model.EmailOrUsername)
                 ?? await _userManager.FindByNameAsync(model.EmailOrUsername);

            if (user == null)
                return null;

            if (!await _userManager.CheckPasswordAsync(user, model.Password))
                return null;

            return await GenerateAndSaveTokensAsync(user);

           
        }

        private async Task<TokenDTO> GenerateAndSaveTokensAsync(AppUser user)
        {
            var tokenDTO = await _tokenService.CreateTokenAsync(user);

            string newRefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenEndDate = DateTime.UtcNow.AddDays(7);

            await _userManager.UpdateAsync(user);

            tokenDTO.RefreshToken = newRefreshToken;

            return  tokenDTO;
        }

        public async Task<TokenDTO?> RefreshToken(RefreshTokenDTO model)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == model.RefreshToken);

            if (user == null || user.RefreshTokenEndDate < DateTime.UtcNow)
                return null;
            return await GenerateAndSaveTokensAsync(user);
        }
       
        public async Task<IdentityResult> Register(RegisterDTO model)
        {
            AppUser user = new()
            {
                Name = model.Name,
                Surname = model.Surname,
                Email = model.Email,
                UserName = model.Email
            };

           

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                if(!await _roleManager.RoleExistsAsync("User"))
                {
                    await _roleManager.CreateAsync(new AppRole { Name = "User" });
                }

                await _userManager.AddToRoleAsync(user, "User");
            }

           
            return result;

        }
   

        public async Task Logout(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if(user != null)
            {
                user.RefreshToken = null;
                user.RefreshTokenEndDate = null;

               await  _userManager.UpdateAsync(user);
            }

        }

      
    }
}
