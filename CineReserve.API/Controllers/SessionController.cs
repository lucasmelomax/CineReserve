
using CineReserve.Application.Feature.Session.Commands;
using CineReserve.Application.Feature.Session.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineReserve.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SessionController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SessionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id:guid}", Name = "ObterSession")]
        public async Task<IActionResult> GetSessionById(Guid id, CancellationToken ct)
        {
            var session = await _mediator.Send(new GetSessionByIdQuery(id), ct);

            if (session == null) return NotFound("Erro ao encontrar sessao.");

            return Ok(session);
        }

        [HttpGet("session/cinema/{id:guid}")]
        public async Task<IActionResult> GetSessionByCinemaId(Guid id, CancellationToken ct)
        {
            var session = await _mediator.Send(new GetSessionByCinemaQuery(id), ct);

            if (session == null) return NotFound("Erro ao encontrar sessao.");

            return Ok(session);
        }

        [HttpPost]
        public async Task<IActionResult> PostSession([FromBody] PostSessionCommand command, CancellationToken ct)
        {
            var criado = await _mediator.Send(command, ct);

            if (criado == null) return NotFound("Erro ao cadastrar sessao.");

            return new CreatedAtRouteResult("ObterSession", new { id = criado.Id }, criado);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteSession(DeleteSessionCommand command, CancellationToken ct)
        {
            var deletado = await _mediator.Send(command, ct);

            if (deletado == false) return NotFound("Erro ao deletar sessao.");

            return Ok("Sessao deletada com sucesso.");

        }
    }
}
