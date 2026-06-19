using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StudentApp.Domain.Interfaces;
using StudentApp.Infrastructure.Persistence;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentApp.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly StudentAppContext _context;
    private readonly IConfiguration _config;

    public AuthService(StudentAppContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task<object?> ValidateAndGenerateToken(string username, string password)
    {
        // 1. Validación contra las tablas reales de tu SQL
        // Nota: Username y PasswordHash son los nombres de tu script
        var user = await _context.Users
            .Where(u => u.Username == username && u.PasswordHash == password && u.IsActive == true)
            .FirstOrDefaultAsync();

        if (user == null) return null;

        // 2. Generar el Token con tus JwtSettings
        var token = GenerarJwtToken(user.Username, user.Id);

        // 3. Respuesta dinámica para el Frontend
        return new
        {
            success = true,
            token = token,
            usuario = user.Username,
            lastLogin = DateTime.Now
        };
    }
    private string GenerarJwtToken(string username, Guid userId)
    {
        // Acceso a la estructura exacta de tu appsettings.json
        var jwtSettings = _config.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"];
        var issuer = jwtSettings["Issuer"];
        var audience = jwtSettings["Audience"];
        var expiration = double.Parse(jwtSettings["DurationInMinutes"] ?? "30");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("userId", userId.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.Now.AddMinutes(expiration),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}