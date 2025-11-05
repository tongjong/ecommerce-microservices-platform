using AuthenticationApi.Application.DTOs;
using AuthenticationApi.Application.Interfaces;
using AuthenticationApi.Domain.Entities;
using AuthenticationApi.Infrastructure.Data;
using Ecommerce.SharedLibrary.Responses;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthenticationApi.Infrastructure.Repo
{
    public class UserRepo(AuthenticationDbContext context, IConfiguration config) : IUser
    {
        public async Task<GetUserDTO> GetUser(int userId)
        {
            var user = await context.Users.FindAsync(userId);
            return user is null ? null! : new GetUserDTO(user.Id,
                                                         user.Name!,
                                                         user.PhoneNumber!,
                                                         user.Address!,
                                                         user.Email!,
                                                         user.Role!);
        }

        public async Task<Response> Login(LoginDTO loginDTO)
        {
            var user = await GetUserByEmail(loginDTO.Email);
            if (user is null) return new Response(false, "Invalid email or passsword");

            bool verifyPassword = BCrypt.Net.BCrypt.Verify(loginDTO.Password, user.Password);
            if (!verifyPassword) return new Response(false, "Invalid email or passsword");

            string token = GenerateToken(user, config);
            return new Response(true, token);
        }

        public async Task<Response> Register(AppUserDTO userDTO)
        {
            var user = await GetUserByEmail(userDTO.Email);
            if (user is not null) return new Response(false, "Can not use registered email");

            var newUser = context.Users.Add(new AppUser()
            {
                Name = userDTO.Name,
                Email = userDTO.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(userDTO.Password),
                PhoneNumber = userDTO.PhoneNumber,
                Address = userDTO.Address,
                Role = userDTO.Role
            }).Entity;

            await context.SaveChangesAsync();
            return newUser.Id > 0 ? new Response(true, "User registered successfully") :
                new Response(false, "Invalid data provided");
        }

        private async Task<AppUser> GetUserByEmail(string email)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Email == email);
            return user is null ? null! : user;
        }

        private static string GenerateToken(AppUser user, IConfiguration config)
        {
            var key = Encoding.UTF8.GetBytes(config.GetSection("Authentication:Key").Value!);
            var securityKey = new SymmetricSecurityKey(key);
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.Name!),
                new(ClaimTypes.Email, user.Email!)
            };

            if (!string.IsNullOrEmpty(user.Role) || Equals("string", user.Role))
                claims.Add(new(ClaimTypes.Role, user.Role!));

            var token = new JwtSecurityToken(
                issuer: config["Authentication:Issuer"],
                audience: config["Authentication:Audience"],
                claims,
                expires: null,
                signingCredentials: credentials
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
