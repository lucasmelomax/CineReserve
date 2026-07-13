
using CineReserve.Application.Feature.Movie.Queries.MovieProvider;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineReserve.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieProviderController : ControllerBase
    {

        private readonly IMediator _mediator;

        public MovieProviderController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("movies/popular")]
        public async Task<IActionResult> GetPopularMovies(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetPopularMoviesQuery(),ct);

            return Ok(result);
        }

        [HttpGet("movies/search/{filme}")]
        public async Task<IActionResult> GetSearchMovies(string filme, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(filme)) return BadRequest("Erro ao procurar filme.");

            var result = await _mediator.Send(new GetSearchMoviesQuery(filme), ct);

            return Ok(result);
        }

        [HttpGet("movies/{id}")]
        public async Task<IActionResult> GetMoviesById(int id, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("Erro ao procurar filme.");

            var result = await _mediator.Send(new GetMoviesByIdQuery(id), ct);

            return Ok(result);
        }
    }
}
