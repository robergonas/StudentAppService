using MediatR;
using System.Text.Json.Nodes;

namespace StudentApp.Application.Features.Students.Commands.Delete;

public record DeleteStudentCommand(JsonObject EncryptedData) : IRequest<object?>;