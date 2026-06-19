using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StudentApp.Domain.Entities;
using StudentApp.Domain.Interfaces.Security; // Referencia al Dominio
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace StudentApp.Infrastructure.Security
{
    public class JwtProvider : IJwtProvider
    {
        private readonly IConfiguration _config;
        public JwtProvider(IConfiguration config) => _config = config;
        public (string Token, DateTime ExpiresAt) GenerateToken(User user)
        {
            var jwtSettings = _config.GetSection("JwtSettings");
            //var secretKey = jwtSettings["SecretKey"];
            var minutes = int.Parse(jwtSettings["DurationInMinutes"] ?? "30");
            var expiresAt = DateTime.Now.AddMinutes(minutes);

            var claims = new[] {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim("StudentId", user.StudentId.ToString())
        };
            var token = CreaToken(claims, expiresAt);
            return (token, expiresAt);
        }
        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
        public ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            var jwtSettings = _config.GetSection("JwtSettings");
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!)),
                ValidateLifetime = false // Permite validar tokens expirados
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
            return principal;
        }
        private string CreaToken(Claim[] claims, DateTime expiresAt)
        {
            var jwtSettings = _config.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: expiresAt,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public string GenerateAccessToken(IEnumerable<Claim> claims)
        {
            var expiresAt = DateTime.Now.AddMinutes(30);
            return CreaToken(claims.ToArray(), expiresAt);
        }
    }
}