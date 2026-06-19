using MediatR;
using System.Text.Json.Nodes;

namespace StudentApp.Application.Features.Users.Commands.ToggleStatus;

public record ToggleUserStatusCommand(JsonObject EncryptedData) : IRequest<object?>;