using MediatR;
using StudentApp.Infrastructure.Persistence;
using StudentApp.Domain.Interfaces;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace StudentApp.Application.Features.Users.Commands.ToggleStatus;

public class ToggleUserStatusCommandHandler : IRequestHandler<ToggleUserStatusCommand, object?>
{
    private readonly StudentAppContext _context;
    private readonly ICryptographyService _cryptoService;

    public ToggleUserStatusCommandHandler(StudentAppContext context, ICryptographyService cryptoService)
    {
        _context = context;
        _cryptoService = cryptoService;
    }

    public async Task<object?> Handle(ToggleUserStatusCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var encryptedData = request.EncryptedData["data"]?.GetValue<string>();
            if (string.IsNullOrEmpty(encryptedData)) return new { success = false, message = "Datos inválidos." };

            var decryptedJson = _cryptoService.Decrypt(encryptedData);
            var data = JsonSerializer.Deserialize<Dictionary<string, string>>(decryptedJson);
            var userId = Guid.Parse(data["id"]);

            var user = await _context.Users.FindAsync(new object[] { userId }, cancellationToken);
            if (user == null) return new { success = false, message = "Usuario administrativo no encontrado." };

            // Inversión dinámica de estado
            user.IsActive = !user.IsActive;

            _context.Users.Update(user);
            await _context.SaveChangesAsync(cancellationToken);

            string estado = user.IsActive ? "activado" : "suspendido";
            return new { success = true, message = $"El usuario fue {estado} correctamente." };
        }
        catch (Exception ex)
        {
            return new { success = false, message = "Error interno: " + ex.Message };
        }
    }
}