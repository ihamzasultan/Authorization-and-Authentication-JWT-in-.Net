using AuthWebApi.Data;
using AuthWebApi.Entities;
using AuthWebApi.Models;
using Azure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthWebApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly AuthWebApiContext _authWebApiContext;

        public AuthService(IConfiguration configuration, AuthWebApiContext authWebApiContext)
        {
            _configuration = configuration;
            _authWebApiContext = authWebApiContext;
        }

        public async Task<User?> RegisterAsync(Userdto request)
        {
            if (await _authWebApiContext.Users.AnyAsync(u => u.UserName == request.username))
            {
                return null; // User already exists
            }

            User user = new User();
            user.UserName = request.username;
            user.Roles = request.roles;
            user.PasswordHash = new PasswordHasher<User>()
                .HashPassword(user, request.password);

            _authWebApiContext.Users.Add(user);
            await _authWebApiContext.SaveChangesAsync();
            return user;
        }

        public async Task<String?> LoginAsync(Userdto request)
        {
            User? user = await _authWebApiContext.Users.FirstOrDefaultAsync(u => u.UserName == request.username);
            if (user == null)
                return null;

            var result = new PasswordHasher<User>().
                VerifyHashedPassword(user, user.PasswordHash, request.password);

            if(result == PasswordVerificationResult.Failed)
                return null; // Invalid password

            string jwtToken = CreateJwtToken(user);
            return jwtToken;

        }

        private string CreateJwtToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Roles)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetValue<string>("Appsetting:Token")!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration.GetValue<string>("Appsetting:Issuer"),
                audience: _configuration.GetValue<string>("Appsetting:Audience"),
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}