
using CineReserve.Application.Feature.Movie.Commands;
using CineReserve.Application.Feature.Movie.Queries.Movie;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineReserve.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MovieController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]

        public async Task<IActionResult> GetAllFilmes(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetAllMoviesQuery(), ct);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetFilmeByExternalId(int id, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetMovieByExternalIdQuery(id), ct);

            return Ok(result);
        }

        [HttpPost("Sync")]
        public async Task<IActionResult> AsyncMovies(CancellationToken ct)
        {
            await _mediator.Send(new SyncMoviesCommand(), ct);

            return Ok("Sincronizado com sucesso.");
        }
    }
}
