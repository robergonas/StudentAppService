using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentApp.Infrastructure.Persistence;
using StudentApp.Domain.Interfaces;
using System.Text.Json;

namespace StudentApp.Application.Features.Users.Queries.GetUsers;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, object?>
{
    private readonly StudentAppContext _context;
    private readonly ICryptographyService _cryptoService;

    public GetUsersQueryHandler(StudentAppContext context, ICryptographyService cryptoService)
    {
        _context = context;
        _cryptoService = cryptoService;
    }

    public async Task<object?> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var encryptedData = request.EncryptedData["data"]?.GetValue<string>();
            if (string.IsNullOrEmpty(encryptedData)) return null;

            // Descifrar parámetros de paginación y filtros
            var decryptedJson = _cryptoService.Decrypt(encryptedData);
            var data = JsonSerializer.Deserialize<Dictionary<string, string>>(decryptedJson);

            // Valores por defecto para la paginación a demanda (bloques de 5)
            int pageNumber = data.ContainsKey("pageNumber") ? int.Parse(data["pageNumber"]) : 1;
            int pageSize = 5;

            // Filtros opcionales enviados desde el Front-End
            var usernameFilter = data.ContainsKey("username") ? data["username"].Trim().ToLower() : "";
            var emailFilter = data.ContainsKey("email") ? data["email"].Trim().ToLower() : "";
            var statusFilter = data.ContainsKey("status") ? data["status"].Trim() : "TODOS";

            // Query base sobre la tabla Users
            var query = _context.Users.AsNoTracking().AsQueryable();

            // Aplicación de filtros eficientes en Servidor
            if (!string.IsNullOrEmpty(usernameFilter))
                query = query.Where(u => u.Username.ToLower().Contains(usernameFilter));

            if (!string.IsNullOrEmpty(emailFilter))
                query = query.Where(u => u.Student.Email.ToLower().Contains(emailFilter));

            if (statusFilter != "TODOS")
            {
                bool activeParam = statusFilter == "ACTIVO";
                query = query.Where(u => u.IsActive == activeParam);
            }

            // Contar total histórico bajo esos filtros
            int totalRecords = await query.CountAsync(cancellationToken);

            // PAGINACIÓN BAJO DEMANDA EFICIENTE (Skip / Take)
            var usersList = await query
                .OrderBy(u => u.Username)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new {
                    u.Id,
                    u.Username,
                    u.IsActive,
                    u.Student.Email,
                    u.Student.FirstName,
                    u.Student.LastName
                })
                .ToListAsync(cancellationToken);

            bool hasMore = (pageNumber * pageSize) < totalRecords;

            return new
            {
                success = true,
                data = usersList,
                hasMore = hasMore,
                total = totalRecords
            };
        }
        catch (Exception ex)
        {
            return new { success = false, message = "Error al obtener usuarios: " + ex.Message };
        }
    }
}