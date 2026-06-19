using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentApp.Application.Features.Students.Commands.Create;
using StudentApp.Application.Features.Students.Commands.Delete;
using StudentApp.Application.Features.Students.Commands.Update;
using StudentApp.Application.Features.Students.Queries.GetStudents;
using System.Text.Json.Nodes;

namespace StudentApp.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public StudentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize]
        [HttpPost("list")]
        public async Task<IActionResult> GetList([FromBody] JsonObject request)
        {
            var result = await _mediator.Send(new GetStudentsQuery(request));

            if (result == null) return BadRequest(new { success = false, message = "No se pudo obtener la lista" });
            return Ok(result);
        }

        [Authorize]
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] JsonObject request)
        {
            var result = await _mediator.Send(new CreateStudentCommand(request));
            if (result == null) return BadRequest(new { success = false });
            return Ok(result);
        }

        [Authorize]
        [HttpPost("delete")]
        public async Task<IActionResult> Delete([FromBody] JsonObject request)
        {
            var result = await _mediator.Send(new DeleteStudentCommand(request));
            return Ok(result);
        }

        [Authorize]
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] JsonObject request)
        {
            var result = await _mediator.Send(new UpdateStudentCommand(request));
            if (result == null) return BadRequest(new { success = false });
            return Ok(result);

        }
    }
}