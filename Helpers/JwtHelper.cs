using Microsoft.IdentityModel.Tokens;
using Silent_Voice.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Silent_Voice.Helpers
{
    public class JwtHelper
    {
        private readonly IConfiguration _configuration;

        public JwtHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(AppUser user)
        {
            var secretKey = _configuration["Jwt:SecretKey"] ?? throw new Exception("JWT Secret Key is missing!");

            var issuer =
                _configuration["Jwt:Issuer"]
                ?? throw new Exception("JWT Issuer is missing!");

            var audience =
                _configuration["Jwt:Audience"]
                ?? throw new Exception("JWT Audience is missing!");

            var expiryMinutes =
                int.TryParse(_configuration["Jwt:ExpiryMinutes"], out var minutes)
                    ? minutes
                    : 1440; 

            // Create claims (user information stored in the token)
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.GivenName, user.FName),
                new Claim(ClaimTypes.Surname, user.LName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // Create signing key
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Create the token
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: credentials
            );

            // Return the token as a string
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
