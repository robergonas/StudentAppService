using MediatR;
using System.Text.Json.Nodes;

namespace StudentApp.Application.Features.Students.Commands.Update
{
    public record UpdateStudentCommand(JsonObject EncryptedData) : IRequest<object?>;
}