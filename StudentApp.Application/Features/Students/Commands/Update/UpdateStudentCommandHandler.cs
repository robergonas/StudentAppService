using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentApp.Domain.Interfaces;
using StudentApp.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace StudentApp.Application.Features.Students.Commands.Update
{
    public class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, object?>
    {
        private readonly StudentAppContext _context;
        private readonly ICryptographyService _cryptoService;

        public UpdateStudentCommandHandler(StudentAppContext context, ICryptographyService cryptoService)
        {
            _context = context;
            _cryptoService = cryptoService;
        }

        public async Task<object?> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var encryptedData = request.EncryptedData["data"]?.GetValue<string>();
                if (string.IsNullOrEmpty(encryptedData)) return new { success = false, message = "Datos vacíos." };

                var decryptedJson = _cryptoService.Decrypt(encryptedData);
                var data = JsonSerializer.Deserialize<Dictionary<string, string>>(decryptedJson);

                if (data == null || !data.ContainsKey("id")) return new { success = false, message = "ID de estudiante no proporcionado." };

                var studentId = Guid.Parse(data["id"]);
                var student = await _context.Students.FindAsync(new object[] { studentId }, cancellationToken);

                if (student == null) return new { success = false, message = "Estudiante no encontrado." };

                var email = data["email"].Trim();
                var docNumber = data["documentNumber"].Trim();
                var phone = data.ContainsKey("phoneNumber") ? data["phoneNumber"].Trim() : null;
                int telegramId = 0; // Valor por defecto si no se envía o está vacío
                if (data.ContainsKey("telegramChatId") && !string.IsNullOrWhiteSpace(data["telegramChatId"]))
                {
                    int.TryParse(data["telegramChatId"], out telegramId);
                }

                // Validación de duplicados en OTROS registros diferentes al que se edita
                var duplicate = await _context.Students
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id != studentId && (s.Email == email || s.DocumentNumber == docNumber), cancellationToken);

                if (duplicate != null)
                {
                    if (duplicate.Email.Equals(email, StringComparison.OrdinalIgnoreCase))
                        return new { success = false, message = "El correo electrónico ya pertenece a otro estudiante." };

                    if (duplicate.DocumentNumber == docNumber)
                        return new { success = false, message = "El número de documento ya pertenece a otro estudiante." };
                }

                // Actualización de campos
                student.FirstName = data["firstName"].Trim();
                student.LastName = data["lastName"].Trim();
                student.DocumentNumber = docNumber;
                student.Email = email;
                student.PhoneNumber = phone;
                student.TelegramChatId = telegramId;
                student.BirthDate = DateTime.Parse(data["birthDate"]);
                student.UpdatedAt = DateTime.Now;

                _context.Students.Update(student);
                await _context.SaveChangesAsync(cancellationToken);

                return new { success = true, message = "Datos del estudiante actualizados correctamente." };
            }
            catch (Exception ex)
            {
                return new { success = false, message = "Error al actualizar: " + ex.Message };
            }
        }
    }
}