using Business.Abstract;
using Entities.DTOs.AuthDTOs;
using Entities.Entities.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Business.Concrete
{
    public class TokenManager(UserManager<AppUser> _userManager, IConfiguration _configuration) : ITokenService
    {
        public async Task<TokenDTO> CreateTokenAsync(AppUser user)
        {
            var authClaims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email, user.Email ?? string.Empty ),
                new(ClaimTypes.Name, user.UserName ?? string.Empty),
                new(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
            };

            var userRoles = await _userManager.GetRolesAsync(user);

            foreach (var userRole in userRoles)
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
                issuer: _configuration["JWT:ValidIssuer"],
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
    }
}
