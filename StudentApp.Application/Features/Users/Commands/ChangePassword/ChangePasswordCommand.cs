using MediatR;
using System.Text.Json.Nodes;

namespace StudentApp.Application.Features.Users.Commands.ChangePassword;
public record ChangePasswordCommand(JsonObject EncryptedData) : IRequest<object?>;