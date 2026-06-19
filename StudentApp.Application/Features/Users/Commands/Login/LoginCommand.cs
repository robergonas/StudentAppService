using MediatR;
using System.Text.Json.Nodes;

namespace StudentApp.Application.Features.Users.Commands.Login;

// El Command solo transporta el JsonObject encriptado que llega del Front
public record LoginCommand(JsonObject EncryptedData) : IRequest<object?>;