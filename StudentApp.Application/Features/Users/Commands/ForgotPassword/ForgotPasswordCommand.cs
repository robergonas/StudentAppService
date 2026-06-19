using MediatR;
using System.Text.Json.Nodes;

namespace StudentApp.Application.Features.Users.Commands.ForgotPassword;
public record ForgotPasswordCommand(JsonObject EncryptedData) : IRequest<object?>;