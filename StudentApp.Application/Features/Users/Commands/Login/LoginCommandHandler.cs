using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentApp.Domain.Entities;
using StudentApp.Domain.Interfaces;
using StudentApp.Domain.Interfaces.Security;
using StudentApp.Infrastructure.Persistence; // Asumiendo que aquí reside tu StudentAppContext
using StudentApp.Infrastructure.Security;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace StudentApp.Application.Features.Users.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, object?>
{
    private readonly StudentAppContext _context;
    private readonly ICryptographyService _cryptoService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtProvider _jwtProvider;

    public LoginCommandHandler(StudentAppContext context, ICryptographyService cryptoService, IPasswordHasher passwordHasher, IJwtProvider jwtProvider)
    {
        _context = context;
        _cryptoService = cryptoService;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
    }

    public async Task<object?> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // 1. Extraer la trama encriptada del JsonObject[cite: 2]        
        var encryptedData = request.EncryptedData["data"]?.GetValue<string>();
        if (string.IsNullOrEmpty(encryptedData)) return null;

        try
        {
            // 2. Desencriptar con AES
            var decryptedJson = _cryptoService.Decrypt(encryptedData);

            // 3. Conversión dinámica: Extraemos 'usuario' y 'password' sin crear clases DTO
            using var doc = JsonDocument.Parse(decryptedJson);
            var root = doc.RootElement;

            string userName = root.GetProperty("user").GetString()?.Trim();
            string password = root.GetProperty("password").GetString()?.Trim();

            // 4. Validación en BD usando la entidad User
            // Se busca por Username y se verifica que esté activo
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == userName && u.IsActive, cancellationToken);

            if (user == null) return null;

            // 5. Verificación del Hash de la contraseña
            bool isValid=_passwordHasher.Verify(password, user.PasswordHash);
            if (!isValid) return null;
            //if (!_passwordHasher.Verify(password, user.PasswordHash)) return null;

            // 6. Generación de Seguridad
            var (token, expiresAt)=_jwtProvider.GenerateToken(user);
            var refreshToken = _jwtProvider.GenerateRefreshToken();

            // Guardar en BD
            user.RefreshToken= refreshToken;
            user.RefreshTokenExpiryTime=DateTime.Now.AddDays(7);
            await _context.SaveChangesAsync(cancellationToken);

            return new
            {
                success = true,
                token=token,
                refreshToken=refreshToken,
                expiresAt=expiresAt,                
                username = user.Username,
                studentId = user.StudentId
            };
        }
        catch (CryptographicException)
        {
            // Log: Error de padding o llave incorrecta
            return null;
        }        
    }
}