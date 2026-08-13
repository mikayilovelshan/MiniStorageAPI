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
                            IConfiguration _configuration) : IAuthService
    {
        public async Task<TokenDTO?> Login(LoginDTO model)
        {
            var user = await _userManager.FindByEmailAsync(model.EmailOrUsername)
                 ?? await _userManager.FindByNameAsync(model.EmailOrUsername);

            if (user == null)
                return null;

            if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
                return null;

            return await CreateTokenAsync(user);

           
        }

        private async Task<TokenDTO> CreateTokenAsync(AppUser user)
        {
            var tokenDTO = await GenerateAccessToken(user);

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
            return await CreateTokenAsync(user);
        }
        private async Task<TokenDTO> GenerateAccessToken(AppUser user)
        {
            var authClaims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email, user.Email ?? string.Empty ),
                new(ClaimTypes.Name, user.UserName ?? string.Empty),
                new(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
            };

            var userRoles = await _userManager.GetRolesAsync(user);

            foreach(var userRole in userRoles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, userRole));
            }

            var secretKey = _configuration["JWT:Secret"];

            if (string.IsNullOrWhiteSpace(secretKey))
            {
                throw new InvalidOperationException("Secret key not found or empty");
            }

            var authSignInKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            var tokenExpiration = DateTime.UtcNow.AddMinutes(5);

            var token = new JwtSecurityToken(
                issuer : _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                claims: authClaims,
                expires: tokenExpiration,
                signingCredentials: new SigningCredentials(authSignInKey, SecurityAlgorithms.HmacSha256)

                );

            return new TokenDTO
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
                AccessTokenExpiration = tokenExpiration.ToLocalTime()
            };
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
