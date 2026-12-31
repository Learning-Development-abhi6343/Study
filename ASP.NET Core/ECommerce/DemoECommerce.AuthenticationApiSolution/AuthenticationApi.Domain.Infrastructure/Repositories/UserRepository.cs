using AuthenticationApi.Application.DTOs;
using AuthenticationApi.Application.Interfaces;
using AuthenticationApi.Domain.Entities;
using AuthenticationApi.Infrastructure.Data;
using eCommerce.SharedLibrary.Responses;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using BCrypt.Net;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace AuthenticationApi.Infrastructure.Repositories
{
    /// <summary>
    /// Provides access to user data in the authentication database.
    /// </summary>
    /// <param name="db">The authentication database context.</param>
    /// <param name="configuration">The application configuration.</param>
    public class UserRepository(AuthenticationDbContext db, IConfiguration configuration) : IUser
    {
        /// <summary>
        /// Asynchronously retrieves the first user with the specified email address.
        /// </summary>
        /// <param name="email">The email address to search for.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the matching user, or <see langword="null" /> if no user is found.</returns>
        private async Task<AppUser> GetUserByEmail(string email)
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
            return user is null ? null! : user!;
        }

        private string GenerateToken(AppUser user)
        {
            var key = Encoding.UTF8.GetBytes(configuration.GetSection("Authentication:Key").Value!);
            var securityKey = new SymmetricSecurityKey(key);
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.Name!),
                new(ClaimTypes.Email, user.Email!),
                // new(ClaimTypes.Role, user.Role!),
            };

            if (!string.IsNullOrEmpty(user.Role) || !Equals("string", user.Role))
                claims.Add(new(ClaimTypes.Role, user.Role!));
            var token = new JwtSecurityToken(issuer: configuration["Authentication:Issuer"], audience: configuration["Authentication:Audience"], claims: claims, expires: null, signingCredentials: credentials);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <inheritdoc/>
        public async Task<GetUserDTO> GetUser(int userId)
        {
            var user = await db.Users.FindAsync(userId);
            return user is not null ? new GetUserDTO(user.Id, user.Name!, user.TelephoneNumber!, user.Address!, user.Email!, user.Role!) : null!;
        }

        /// <inheritdoc/>
        public async Task<Response> Login(LoginDTO loginDTO)
        {
            var getUser = await GetUserByEmail(loginDTO.Email);
            if (getUser is null)
                return new Response(false, "Invalid credentials");

            bool verifyPassword = BCrypt.Net.BCrypt.Verify(loginDTO.Password, getUser.Password);
            if (!verifyPassword)
                return new Response(false, "Invalid  credentials");
            string token = GenerateToken(getUser);
            return new Response(true, token);
        }

        /// <inheritdoc/>
        public async Task<Response> Register(AppUserDTO appUserDTO)
        {
            var getUser = await GetUserByEmail(appUserDTO.Email);
            if (getUser is not null)
            {
                return new Response(false, $"you cannot use this email for registration");
            }
            var result = db.Users.Add(new AppUser()
            {
                Name = appUserDTO.Name,
                Email = appUserDTO.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(appUserDTO.Password),
                TelephoneNumber = appUserDTO.TelephoneNumber,
                Role = appUserDTO?.Role,
            });

            await db.SaveChangesAsync();
            return result.Entity.Id > 0 ? new Response(true, "User registered successfully") : new Response(false, "invalid data provided");
        }
    }
}
