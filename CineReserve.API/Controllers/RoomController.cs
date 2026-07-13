
using CineReserve.Application.Feature.Room.Commands;
using CineReserve.Application.Feature.Room.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineReserve.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RoomController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RoomController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id:guid}", Name = "ObterRoom")]
        public async Task<IActionResult> GetRoomById(Guid id, CancellationToken ct)
        {
            var sala = await _mediator.Send(new GetRoomByIdQuery(id), ct);

            if (sala == null) return NotFound("Erro ao encontrar sala.");

            return Ok(sala);
        }

        [HttpGet("cinema/{id:guid}")]
        public async Task<IActionResult> GetRoomByCinemaId(Guid id, CancellationToken ct)
        {
            var salas = await _mediator.Send(new GetRoomByCinemaQuery(id), ct);

            if (salas == null) return NotFound("Erro ao encontrar salas.");

            return Ok(salas);
        }

        [HttpPost]
        public async Task<IActionResult> PostRoom([FromBody] PostRoomCommand command, CancellationToken ct)
        {
            var criado = await _mediator.Send(command, ct);

            if (criado == null) return NotFound("Erro ao cadastrar sala.");

            return new CreatedAtRouteResult("ObterRoom", new { id = criado.Id }, criado);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteRoom(DeleteRoomCommand command, CancellationToken ct)
        {
            var deletado = await _mediator.Send(command, ct);

            if (deletado == false) return NotFound("Erro ao deletar sala.");

            return Ok("Sala deletada com sucesso.");

        }

    }
}
