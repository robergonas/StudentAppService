using MediatR;
using System.Text.Json.Nodes;

namespace StudentApp.Application.Features.Users.Queries.GetUsers;

public record GetUsersQuery(JsonObject EncryptedData) : IRequest<object?>;