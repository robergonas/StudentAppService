using MediatR;
using StudentApp.Domain.Entities;
using StudentApp.Infrastructure.Persistence;
using StudentApp.Domain.Interfaces;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace StudentApp.Application.Features.Students.Commands.Create;
public class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, object?>
{
    private readonly StudentAppContext _context;
    private readonly ICryptographyService _cryptoService;
    public CreateStudentCommandHandler(StudentAppContext context, ICryptographyService cryptoService)
    {
        _context = context;
        _cryptoService = cryptoService;
    }
    public async Task<object?> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var encryptedData = request.EncryptedData["data"]?.GetValue<string>();
            if (string.IsNullOrEmpty(encryptedData)) return null;

            var decryptedJson = _cryptoService.Decrypt(encryptedData);

            var data = JsonSerializer.Deserialize<Dictionary<string, string>>(decryptedJson);

            var email = data["email"].Trim();
            var docNumber = data["documentNumber"].Trim();
            var phone = data.ContainsKey("phoneNumber") ? data["phoneNumber"].Trim() : null;
            var telegramId = data.ContainsKey("telegramChatId") ? string.IsNullOrEmpty(data["telegramChatId"].Trim()) ? 0 : int.Parse(data["telegramChatId"].Trim()) : 0;

            var existingStudent = await _context.Students
            .Where(s => s.Email == email || s.DocumentNumber == docNumber)
            .Select(s => new { s.Email, s.DocumentNumber })
            .FirstOrDefaultAsync(cancellationToken);

            if (existingStudent != null)
            {
                if (existingStudent.Email.Equals(email, StringComparison.OrdinalIgnoreCase))
                    return new { success = false, message = "El correo electrónico ya está registrado." };

                if (existingStudent.DocumentNumber == docNumber)
                    return new { success = false, message = "El número de documento ya está registrado." };
            }

            //using var doc = JsonDocument.Parse(decryptedJson);
            //var root = doc.RootElement;

            var newStudent = new Student
            {
                Id = Guid.NewGuid(),
                FirstName = data["firstName"].Trim(),
                LastName = data["lastName"].Trim(),
                DocumentNumber = docNumber,
                Email = email,
                PhoneNumber = phone, // No es único, se inserta directamente
                TelegramChatId = telegramId, // Opcional
                BirthDate = DateTime.Parse(data["birthDate"]),
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            _context.Students.Add(newStudent);
            await _context.SaveChangesAsync(cancellationToken);

            return new { success = true, id = newStudent.Id };
        }
        catch (Exception ex)
        {
            return new { success = false, message = "Error interno: " + ex.Message };
        }        
    }
}