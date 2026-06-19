using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StudentApp.Domain.Entities;
using StudentApp.Domain.Interfaces.Security;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography; // Para el Refresh Token
using System.Text;

namespace StudentApp.Domain.Interfaces.Security
{
    public interface IJwtProvider
    {
        /// <summary>
        /// Genera un token JWT y devuelve el string del token junto con su fecha de expiración.
        /// </summary>
        (string Token, DateTime ExpiresAt) GenerateToken(User user);
        string GenerateAccessToken(IEnumerable<Claim> claims);
        string GenerateRefreshToken();        
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
