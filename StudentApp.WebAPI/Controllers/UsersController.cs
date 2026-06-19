using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentApp.Application.Features.Users.Commands.ChangePassword;
using StudentApp.Application.Features.Users.Commands.CreateUser;
using StudentApp.Application.Features.Users.Commands.ForgotPassword;
using StudentApp.Application.Features.Users.Commands.Login;
using StudentApp.Application.Features.Users.Queries.GetUsers;
using System.Text.Json;
using System.Text.Json.Nodes;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;
    public UserController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] JsonObject encryptedRequest)
    {
        var result = await _mediator.Send(new LoginCommand(encryptedRequest));
        if (result == null) return Unauthorized(new { success = false, message = "Invalid credentials" });
        return Ok(result);
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] JsonObject request)
    {
        var result = await _mediator.Send(new ForgotPasswordCommand(request));

        if (result == null)
            return BadRequest(new { success = false, message = "El usuario o el correo no corresponden" });

        return Ok(result);
    }

    // Agregar este Endpoint en tu UserController.cs existente

    [Authorize]
    [HttpPost("list")]
    public async Task<IActionResult> GetList([FromBody] JsonObject encryptedRequest)
    {
        var result = await _mediator.Send(new GetUsersQuery(encryptedRequest));
        if (result == null) return BadRequest(new { success = false, message = "No se pudo obtener la lista de usuarios" });
        return Ok(result);
    }

    [Authorize]
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] JsonObject encryptedRequest)
    {
        var result = await _mediator.Send(new CreateUserCommand(encryptedRequest));

        if (result == null)
            return BadRequest(new { success = false, message = "No se pudo procesar la solicitud de registro." });

        // Como el handler devuelve un objeto anónimo con { success = true/false, message = "..." }
        // mapeamos dinámicamente el resultado para retornar el StatusCode adecuado.
        var jsonStr = JsonSerializer.Serialize(result);
        using var doc = JsonDocument.Parse(jsonStr);
        var root = doc.RootElement;

        if (root.TryGetProperty("success", out var successProp) && successProp.GetBoolean() == false)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] JsonObject encryptedRequest)
    {
        var result = await _mediator.Send(new ChangePasswordCommand(encryptedRequest));

        if (result == null)
            return BadRequest(new { success = false, message = "No se pudo procesar el cambio de contraseña." });

        // Evaluamos si la operación fue exitosa para responder con el código HTTP correspondiente
        var jsonStr = JsonSerializer.Serialize(result);
        using var doc = JsonDocument.Parse(jsonStr);
        var root = doc.RootElement;

        if (root.TryGetProperty("success", out var successProp) && successProp.GetBoolean() == false)
        {
            return BadRequest(result); // Retorna 400 con el mensaje detallado de validación
        }

        return Ok(result); // Retorna 200 con { success = true, message = "..." }
    }
}