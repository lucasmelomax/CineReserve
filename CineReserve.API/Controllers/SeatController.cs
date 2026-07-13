
using CineReserve.Application.Feature.Seat.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineReserve.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SeatController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SeatController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("seat/session/{id:guid}")]
        public async Task<IActionResult> GetSeatBySession(Guid id, CancellationToken ct)
        {
            var assentos = await _mediator.Send(new GetAssentoBySessaoQuery(id), ct);

            if (assentos == null) return NotFound("Erro ao encontrar assentos.");

            return Ok(assentos);
        }

        [HttpGet("seat/disponiveis/{id:guid}")]
        public async Task<IActionResult> GetSeatDisponiveis(Guid id, CancellationToken ct)
        {
            var assentos = await _mediator.Send(new GetAssentosDisponiveisQuery(id), ct);

            if (assentos == null) return NotFound("Erro ao encontrar assentos.");

            return Ok(assentos);
        }

        [HttpGet("seat/reservados/{id:guid}")]
        public async Task<IActionResult> GetSeatReservados(Guid id, CancellationToken ct)
        {
            var assentos = await _mediator.Send(new GetAssentosReservadosQuery(id), ct);

            if (assentos == null) return NotFound("Erro ao encontrar assentos.");

            return Ok(assentos);
        }

    }
}
