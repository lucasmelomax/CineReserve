
using CineReserve.Application.Feature.Cinemas.Commands;
using CineReserve.Application.Feature.Cinemas.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineReserve.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CinemaController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CinemaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet()]
        public async Task<IActionResult> GetAllCinemas(CancellationToken ct)
        {
            var cinemas = await _mediator.Send(new GetAllCinemasQuery(), ct);

            if (cinemas == null) return NotFound("Erro ao encontrar cinemas.");

            return Ok(cinemas);
        }

        [HttpGet("{id:guid}",Name = "ObterCinema")]
        public async Task<IActionResult> GetCinemaById(Guid id, CancellationToken ct)
        {
            var cinema = await _mediator.Send(new GetCinemaByIdQuery(id), ct);

            if (cinema == null) return NotFound("Erro ao encontrar cinema.");

            return Ok(cinema);
        }

        [HttpPost]
        public async Task<IActionResult> PostCinema([FromBody] PostCinemaCommand command, CancellationToken ct)
        {
            var criado = await _mediator.Send(command, ct);

            if (criado == null) return NotFound("Erro ao cadastrar cinema.");

            return new CreatedAtRouteResult("ObterCinema", new { id = criado.id }, criado);
        }
    }
}
