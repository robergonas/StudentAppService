using MediatR;
using StudentApp.Domain.Interfaces;
using StudentApp.Infrastructure.Persistence;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace StudentApp.Application.Features.Students.Commands.Delete;

public class DeleteStudentCommandHandler : IRequestHandler<DeleteStudentCommand, object?>
{
    private readonly StudentAppContext _context;
    private readonly ICryptographyService _cryptoService;
    public DeleteStudentCommandHandler(StudentAppContext context, ICryptographyService cryptoService)
    {
        _context = context;
        _cryptoService = cryptoService;
    }

    public async Task<object?> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var encryptedData = request.EncryptedData["data"]?.GetValue<string>();
            if (string.IsNullOrEmpty(encryptedData)) return new { success = false, message = "Datos vacíos." };

            var decryptedJson = _cryptoService.Decrypt(encryptedData);
            var data = JsonSerializer.Deserialize<Dictionary<string, string>>(decryptedJson);
            var studentId = Guid.Parse(data["id"]);

            var student = await _context.Students.FindAsync(new object[] { studentId }, cancellationToken);
            if (student == null) return new { success = false, message = "Estudiante no encontrado." };

            // REGLA DE NEGOCIO ADICIONADA:
            // Si el estudiante está ACTIVO y lo quieren DESACTIVAR (student.IsActive == true)
            if (student.IsActive)
            {
                // Verificar si existe un usuario vinculado que también esté ACTIVO
                var hasActiveUser = await _context.Users
                    .AnyAsync(u => u.StudentId == studentId && u.IsActive, cancellationToken);

                if (hasActiveUser)
                {
                    return new
                    {
                        success = false,
                        message = "No se puede desactivar al estudiante porque tiene un usuario administrativo activo asignado. Desactive primero el usuario."
                    };
                }
            }

            // INVERSIÓN DINÁMICA DEL ESTADO (Existente)
            student.IsActive = !student.IsActive;
            student.UpdatedAt = DateTime.Now;

            _context.Students.Update(student);
            await _context.SaveChangesAsync(cancellationToken);

            string estadoMensaje = student.IsActive ? "activado" : "desactivado";
            return new { success = true, message = $"Estudiante {estadoMensaje} correctamente." };
        }
        catch (Exception ex)
        {
            return new { success = false, message = "Error al cambiar el estado: " + ex.Message };
        }
    }
    /*
    public async Task<object?> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var encryptedData = request.EncryptedData["data"]?.GetValue<string>();
            if (string.IsNullOrEmpty(encryptedData)) return new { success = false, message = "Datos vacíos." };

            var decryptedJson = _cryptoService.Decrypt(encryptedData);
            var data = JsonSerializer.Deserialize<Dictionary<string, string>>(decryptedJson);
            var studentId = Guid.Parse(data["id"]);

            var student = await _context.Students.FindAsync(new object[] { studentId }, cancellationToken);
            if (student == null) return new { success = false, message = "Estudiante no encontrado." };

            // INVERSIÓN DINÁMICA DEL ESTADO: Si está activo pasa a inactivo, y viceversa
            student.IsActive = !student.IsActive;
            student.UpdatedAt = DateTime.Now;

            _context.Students.Update(student);
            await _context.SaveChangesAsync(cancellationToken);

            string estadoMensaje = student.IsActive ? "activado" : "desactivado";
            return new { success = true, message = $"Estudiante {estadoMensaje} correctamente." };
        }
        catch (Exception ex)
        {
            return new { success = false, message = "Error al cambiar el estado: " + ex.Message };
        }
    }
    */
}