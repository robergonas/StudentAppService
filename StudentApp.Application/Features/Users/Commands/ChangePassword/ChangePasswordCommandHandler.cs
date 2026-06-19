using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentApp.Infrastructure.Persistence;
using StudentApp.Domain.Interfaces;
using StudentApp.Infrastructure.Security; // <-- IMPORTANTE: Namespace para IPasswordHasher
using System.Text.Json;

namespace StudentApp.Application.Features.Users.Commands.ChangePassword;
public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, object?>
{
    private readonly StudentAppContext _context;
    private readonly ICryptographyService _cryptoService;
    private readonly IPasswordHasher _passwordHasher; // <-- Inyectamos el componente correcto de OWASP

    // Añadimos el passwordHasher en el constructor del Handler
    public ChangePasswordCommandHandler(
        StudentAppContext context,
        ICryptographyService cryptoService,
        IPasswordHasher passwordHasher)
    {
        _context = context;
        _cryptoService = cryptoService;
        _passwordHasher = passwordHasher;
    }

    public async Task<object?> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // 1. Extraer y desencriptar el payload AES proveniente de Angular
            var encryptedData = request.EncryptedData["data"]?.GetValue<string>();
            if (string.IsNullOrEmpty(encryptedData))
                return new { success = false, message = "Datos de solicitud vacíos." };

            var decryptedJson = _cryptoService.Decrypt(encryptedData);
            var data = JsonSerializer.Deserialize<Dictionary<string, string>>(decryptedJson);

            if (data == null ||
                !data.TryGetValue("username", out var username) ||
                !data.TryGetValue("currentPassword", out var currentPassword) ||
                !data.TryGetValue("newPassword", out var newPassword))
            {
                return new { success = false, message = "El payload no contiene los campos obligatorios." };
            }

            // 2. Buscar el usuario administrativo en la base de datos
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username.ToLower() == username.Trim().ToLower(), cancellationToken);

            if (user == null)
                return new { success = false, message = "El usuario no existe en el sistema." };

            // 3. Verificar que la contraseña actual sea válida usando IPasswordHasher
            // Tomando como referencia tu RegisterUserHandler, usamos _passwordHasher.Verify o el método que exponga tu interfaz para match.
            // NOTA: Si tu interfaz 'IPasswordHasher' usa BCrypt nativo, el método de comparación suele llamarse 'Verify(password, hash)'
            bool isCurrentPasswordValid = _passwordHasher.Verify(currentPassword, user.PasswordHash);
            if (!isCurrentPasswordValid)
                return new { success = false, message = "La contraseña actual es incorrecta." };

            // 4. Generar el nuevo hash usando el método .Hash() tal como se ve en RegisterUserHandler
            user.PasswordHash = _passwordHasher.Hash(newPassword);

            _context.Users.Update(user);
            await _context.SaveChangesAsync(cancellationToken);

            return new { success = true, message = "Contraseña actualizada exitosamente." };
        }
        catch (Exception ex)
        {
            return new { success = false, message = "Error interno al procesar el cambio de clave: " + ex.Message };
        }
    }
}