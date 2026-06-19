using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentApp.Infrastructure.Persistence;
using System.Text.Json.Nodes;
using Telegram.Bot.Types;

namespace StudentApp.Application.Features.Students.Queries.GetStudents;
public class GetStudentsQueryHandler : IRequestHandler<GetStudentsQuery, object?>
{
    private readonly StudentAppContext _context;
    public GetStudentsQueryHandler(StudentAppContext context) {
        _context = context;
    }
    public async Task<object?> Handle(GetStudentsQuery request, CancellationToken cancellationToken)
    {
        var students=await _context.Students
            //.Where(s=>s.IsActive)
            .Select(s => new {
                id=s.Id,
                firstName=s.FirstName,
                lastName=s.LastName,
                documentNumber=s.DocumentNumber,
                email =s.Email,                
                telegramChatId = s.TelegramChatId,
                isActive=s.IsActive,
                birthDate=s.BirthDate,
                phone=s.PhoneNumber,
                hasUser =_context.Users.Any(u=>u.StudentId == s.Id)
            }).ToListAsync(cancellationToken);

        return new { 
            success=true,
            data=students
        };
    }
}