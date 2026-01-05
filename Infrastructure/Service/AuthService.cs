using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Application.DTO;
using Application.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Service
{
     public class AuthService : IAuthService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IConfiguration _configuration;
        public AuthService(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, SignInManager<IdentityUser> signInManager,IConfiguration configuration)

        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _configuration = configuration;
        }

        public async Task<(string Token, DateTime Expiration)> LoginAsync(loginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.UserName);
            var checkPassword = await _userManager.CheckPasswordAsync(user,dto.Password);
            if (user == null || !checkPassword)
            {
                throw new UnauthorizedAccessException("Invalid Email or Password");
            }

            var userRole = await _userManager.GetRolesAsync(user);
            var claim = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id),
                new Claim(ClaimTypes.Email,user.Email!)
            };

            foreach(var role in userRole)
            {
                claim.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]));
            var expires = DateTime.UtcNow.AddMinutes(20);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:ValidIssuer"],
                audience: _configuration["Jwt:ValidAudience"],
                claims: claim,
                expires: DateTime.Now.AddMinutes(100),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
             );


            return(
                new JwtSecurityTokenHandler().WriteToken(token),expires
                );

        }
    }
}
