using MediatR;
using System.Text.Json.Nodes;

namespace StudentApp.Application.Features.Students.Queries.GetStudents;

public record GetStudentsQuery(JsonObject EncriptedData) : IRequest<object?>;