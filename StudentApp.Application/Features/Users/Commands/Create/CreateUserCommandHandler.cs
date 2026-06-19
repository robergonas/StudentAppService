using MediatR;
using StudentApp.Infrastructure.Persistence;
using StudentApp.Domain.Entities;
using StudentApp.Domain.Interfaces;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace StudentApp.Application.Features.Users.Commands.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, object?>
{
    private readonly StudentAppContext _context;
    private readonly ICryptographyService _cryptoService;

    public CreateUserCommandHandler(StudentAppContext context, ICryptographyService cryptoService)
    {
        _context = context;
        _cryptoService = cryptoService;
    }
    public async Task<object?> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var encryptedData = request.EncryptedData["data"]?.GetValue<string>();
            if (string.IsNullOrEmpty(encryptedData)) return null;

            var decryptedJson = _cryptoService.Decrypt(encryptedData);
            var data = JsonSerializer.Deserialize<Dictionary<string, string>>(decryptedJson);

            var username = data["username"].Trim();

            // Regla de Negocio: Recibimos el ID del estudiante ya existente
            if (!data.ContainsKey("studentId") || !Guid.TryParse(data["studentId"], out Guid studentId))
            {
                return new { success = false, message = "Debe seleccionar un estudiante válido." };
            }

            // 1. Validar que el estudiante exista en el sistema
            var studentExists = await _context.Students
                .AnyAsync(s => s.Id == studentId, cancellationToken);

            if (!studentExists)
            {
                return new { success = false, message = "El estudiante seleccionado no existe." };
            }

            // 2. Regla de Negocio: Validar que el estudiante NO tenga ya un usuario asignado
            var studentHasUser = await _context.Users
                .AnyAsync(u => u.StudentId == studentId, cancellationToken); // Asumiendo que la FK mapeada es StudentId

            if (studentHasUser)
            {
                return new { success = false, message = "El estudiante seleccionado ya posee una cuenta de usuario administrativa." };
            }

            // 3. Validar que el Username propuesto no esté repetido
            var usernameExists = await _context.Users
                .AnyAsync(u => u.Username.ToLower() == username.ToLower(), cancellationToken);

            if (usernameExists)
            {
                return new { success = false, message = "El nombre de usuario (Username) ya está en uso por otra cuenta." };
            }

            // 4. Crear el Usuario vinculando el ID del estudiante existente
            var newUser = new User
            {
                Id = Guid.NewGuid(),
                Username = username,
                PasswordHash = data["password"], // Recuerda aplicar tu Hash (BCrypt/SHA256) aquí
                IsActive = true,
                StudentId = studentId // Seteamos la llave foránea directa al estudiante existente
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync(cancellationToken);

            return new { success = true, message = "Usuario administrativo vinculado y creado con éxito." };
        }
        catch (Exception ex)
        {
            return new { success = false, message = "Error interno del servidor: " + ex.Message };
        }
    }
}