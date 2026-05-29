using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using StudentAPIDemo.Interface;
using StudentAPIDemo.Models;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace StudentAPIDemo.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepository;
        private readonly ITokenService _tokenService;

        public AuthController(IAuthRepository authRepository, ITokenService tokenService)
        {
            _authRepository = authRepository;
            _tokenService = tokenService;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginModel login)
        {
            var user = await _authRepository.ValidateUserAsync(login);

            if (user == null)
                return Unauthorized("Invalid Username or Password");
            
            string accessToken = _tokenService.GenerateJwtToken(user);
            string refreshToken = _tokenService.GenerateRefreshToken();

            await _authRepository.SaveRefreshTokenAsync(user.UserID, refreshToken);

            return Ok(new
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
            });
        }

        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshTokenAsync(RefreshTokenRequest request)
        {
            var user = await _authRepository.ValidateRefreshTokenAsync(request.RefreshToken);
            
            if (user == null)
                return Unauthorized("Invalid Refresh Token.");

            await _authRepository.DeactivateRefreshTokenAsync(request.RefreshToken);

            string newAccessToken = _tokenService.GenerateJwtToken(user);
            string newRefreshToken = _tokenService.GenerateRefreshToken();
            await _authRepository.SaveRefreshTokenAsync(user.UserID, newRefreshToken);

            return Ok(new TokenResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            });
        }
    }
}
