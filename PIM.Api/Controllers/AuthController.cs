using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PIM.Api.Dtos;
using PIM.Api.Interfaces;
using PIM.Api.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PIM.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _users;
        private readonly IConfiguration _config;

        public AuthController(IUserRepository users, IConfiguration config)
        {
            _users = users;
            _config = config;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest req)
        {
            // 1️⃣ Get user from DB using email
            var user = await _users.GetByEmailAsync(req.Email);

            // 2️⃣ Check user exists and active
            if (user == null || !user.IsActive)
                return Unauthorized("Invalid email or password");

            // 3️⃣ SIMPLE password check (NO HASHING)
            if (user.PasswordHash != req.Password)
                return Unauthorized("Invalid email or password");

            // 4️⃣ Create JWT token
            var token = GenerateToken(user);

            // 5️⃣ Return response
            return Ok(new LoginResponse(
      user.UserId,
      user.FullName,
      user.Email,
      user.RoleName,
      token
  ));
        }

        private string GenerateToken(User user)
        {
            var jwt = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt["Key"]!)
            );

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.RoleName) // role saved here
            };

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    int.Parse(jwt["ExpiryMinutes"]!)
                ),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}