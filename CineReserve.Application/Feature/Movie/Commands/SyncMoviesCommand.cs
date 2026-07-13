

using MediatR;

namespace CineReserve.Application.Feature.Movie.Commands
{
    public record SyncMoviesCommand() : IRequest<Unit>
    {
    }
}
