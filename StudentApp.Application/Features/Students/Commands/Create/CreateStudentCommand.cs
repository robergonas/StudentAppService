using MediatR;
using System.Text.Json.Nodes;

namespace StudentApp.Application.Features.Students.Commands.Create;
public record CreateStudentCommand(JsonObject EncryptedData) : IRequest<object?>;