using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentApp.Application.Features.Users.Commands.ForgotPassword;
using StudentApp.Domain.Interfaces;
using StudentApp.Infrastructure.Persistence;
using StudentApp.Infrastructure.Security;
using System.Text.Json;

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, object?>
{
    private readonly StudentAppContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITelegramService _telegramService;
    private readonly ICryptographyService _cryptoService;

    public ForgotPasswordCommandHandler(StudentAppContext context, IPasswordHasher passwordHasher, ITelegramService telegramService, ICryptographyService cryptoService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _cryptoService = cryptoService;
        _telegramService = telegramService;
    }

    public async Task<object?> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var encryptedData = request.EncryptedData["data"]?.GetValue<string>();
        if (string.IsNullOrEmpty(encryptedData)) return null;

        try
        {
            var decryptedJson = _cryptoService.Decrypt(encryptedData);

            // 3. Conversión dinámica: Extraemos 'usuario' y 'password' sin crear clases DTO
            using var doc = JsonDocument.Parse(decryptedJson);
            var root = doc.RootElement;
            // 1. Extraer datos del JsonObject
            string userName = root.GetProperty("user").GetString()?.Trim();
            string email = root.GetProperty("email").GetString()?.Trim();

            // 2. Validar en la BD StudentApp (MSI\DEVSQL2022)
            var user = await _context.Users
            .Include(u => u.Student) // Asumiendo que existe la propiedad de navegación 'Student'
            .FirstOrDefaultAsync(u =>
                u.Username == userName &&
                u.Student.Email == email &&
                u.IsActive,
                cancellationToken);

            if (user == null) return null; // Esto provocará el BadRequest en el Controller

            // 3. Generar nueva clave temporal (8 caracteres)
            string nuevaClave = Guid.NewGuid().ToString().Substring(0, 8);

            // 4. Actualizar Hash en la BD (BCrypt)
            user.PasswordHash = _passwordHasher.Hash(nuevaClave);
            await _context.SaveChangesAsync(cancellationToken);

            // 5. Notificar vía Telegram
            // Asumimos que la entidad User tiene la propiedad TelegramChatId
            if (user.Student != null && user.Student.TelegramChatId != 0)
            {
                string mensaje = $"*StudentApp - Recuperación*\n\nHola {user.Username}, tu nueva clave de acceso es: `{nuevaClave}`";
                await _telegramService.SendMessageAsync(user.Student?.TelegramChatId ?? 0, mensaje);
            }

            return new { success = true, message = "Clave enviada" };
        }
        catch (Exception)
        {

            throw;
        }        
    }
}