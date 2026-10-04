using Barandaz.Domian.Framework;
using Barandaz.Domian.IRepositories;
using Barandaz.Domian.User;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.JwtService
{
    public class JwtService : IJwtService
    {
        private readonly IUserRepository _userRepository;
        private readonly string _key;
        private readonly string _issuer;
        private readonly string _audience;

        public JwtService(IConfiguration configuration , IUserRepository userRepository)
        {
            _key = configuration["Jwt:Key"];
            _issuer = configuration["Jwt:Issuer"];
            _audience = configuration["Jwt:Audience"];
            _userRepository = userRepository;
        }
        public string GenerateAccessToken(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user), "ورودی نامعتبر است");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name , user.PhoneNumber.Value),
                new Claim(ClaimTypes.Role,
                user.Role == UserRole.Customer ?
                "Customer" : user.Role == UserRole.Admin ?
                "Admin" : user.Role == UserRole.Broker ? "Broker" : "Unknown")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
            var signing = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = _issuer,
                Audience = _audience,
                Claims = claims.ToDictionary(c => c.Type, c => (object)c.Value),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = signing
            };

            var handler = new JwtSecurityTokenHandler();
            var token = handler.CreateToken(tokenDescriptor);

            return handler.WriteToken(token);
        }
       
        async Task<RefreshToken> IJwtService.GenerateRefreshToken(UserId id)
        {
            User? user = await _userRepository.GetByIdAsync(id);
            if(user is null)
                throw new NotFoundException($"user : {id.Value}" ,  id);

            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return new RefreshToken( Convert.ToBase64String(randomNumber) , DateTime.UtcNow.AddMonths(3) , false);
        }
    }
}
