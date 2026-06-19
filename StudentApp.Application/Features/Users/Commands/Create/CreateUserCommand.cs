using MediatR;
using System.Text.Json.Nodes;

namespace StudentApp.Application.Features.Users.Commands.CreateUser;

public record CreateUserCommand(JsonObject EncryptedData) : IRequest<object?>;