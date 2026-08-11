using Business.Abstract;
using Entities.DTOs.AuthDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebUI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AuthController(IAuthService _authService) : ControllerBase
    {
        [HttpPost("register")]

        public async Task<IActionResult> Register([FromBody] RegisterDTO model)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);


           var result = await _authService.Register(model);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new {message = "İstifadəçi uğurla qeydiyyatdan keçdi."});
        }

        [HttpPost("login")]

        public async Task<IActionResult> Login([FromBody] LoginDTO model)
        {
            if(!ModelState.IsValid) 
                return BadRequest();
            
          var result = await _authService.Login(model);

            if (result == null)
                return Unauthorized(new { message = "Email/İstifadəçi adı və ya şifrə yanlışdır. " });

            return Ok(result);
          
        }

        [HttpPost("refresh-token")]

        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

           var result = await _authService.RefreshToken(model);

            if (result == null)
                return Unauthorized(new { message = "Sessiyanızın vaxtı bitib. Zəhmət olmasa yenidən daxil olun." });
            
            return Ok(result);
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { message = "Token daxilində ID tapılmadı." });

            await _authService.Logout(userId);

            return Ok(new { message = "Sistemdən uğurla çıxış edildı." });
        }


    }
    
}
