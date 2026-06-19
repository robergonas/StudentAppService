using MediatR;

namespace StudentApp.Application.Features.Users.Commands.RegisterUser
{
    public record RegisterUserCommand(
        string DocumentNumber, // Para buscar al estudiante existente
        string Username,
        string Password,
        Guid RoleId
        ) : IRequest<Guid>; // Retorna el Id del usuario registrado
}
