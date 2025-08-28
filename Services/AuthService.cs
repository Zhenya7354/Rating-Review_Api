using Azure.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Rating.ReviewApi.Data;
using Rating.ReviewApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Rating.ReviewApi.Services
{
    public class AuthService(RatingDbContext context,IConfiguration configuration) : IAuthService
    {
        private readonly RatingDbContext _context = context;

        public async Task<string?> LoginAsync(UserDto request)
        {
            var user = await _context.users.FirstOrDefaultAsync(u => u.Identifier.ToLower() == request
            .Identifier.ToLower());
            if (user is null)
            {
                return null;
            }
            if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password)
                == PasswordVerificationResult.Failed)
            {
                return null;
            }
            string token = GenerateToken(user);
            return token;
        }

        
        public async Task<User?> RegisterAsync(UserDto request)
        {
            if (await _context.users.AnyAsync(u => u.Identifier.ToLower() == request.
            Identifier.ToLower() )) { return null; }

            var user = new User();
            var hashedPassword = new PasswordHasher<User>().HashPassword(user, request.Password);

            user.Identifier = request.Identifier;
            user.PasswordHash = hashedPassword;

            _context.users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        private string GenerateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Identifier),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.
                GetBytes(configuration.GetValue<string>("AppSettings:Token")!));
            var creds = new SigningCredentials(key,SecurityAlgorithms.HmacSha512);

            var tokenDescriptor = new JwtSecurityToken
            (
                issuer: configuration.GetValue<string>("AppSettings:Issuer"),
                audience: configuration.GetValue<string>("AppSettings:Audience"),
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }
    }
}
