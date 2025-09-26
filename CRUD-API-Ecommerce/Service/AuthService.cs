using CRUD_API_Ecommerce.Data;
using CRUD_API_Ecommerce.DTO;
using CRUD_API_Ecommerce.Model;
using CRUD_API_Ecommerce.Service.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CRUD_API_Ecommerce.Service
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        private readonly IPasswordHasher<User> _hasher;

        public AuthService(ApplicationDbContext context,IConfiguration config ,IPasswordHasher<User> hasher)
        {
            _context = context;
            _config = config;
            _hasher = hasher;
        }

        public string Login(LoginReqDTO userLogin)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == userLogin.Email);
            if (user == null) return null;

            var res = _hasher.VerifyHashedPassword(user, user.PasswordHash, userLogin.Password);
            if (res == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return GenerateToken(user);
        }

        public async Task<UserDTO> Register(UserDTO userDto)
        {
            if (_context.Users.Any(u => u.Email == userDto.Email))
                return null;

            var user = new User
            {
                Name = userDto.Name,
                Email = userDto.Email,
                Role = userDto.Role,
                CreatedAt = DateTime.UtcNow
            };
            user.PasswordHash = _hasher.HashPassword(user, userDto.PasswordHash);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return userDto;
        }

        private string GenerateToken(User user)
        {
            var claims = new[] {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role,user.Role)
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(1),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
