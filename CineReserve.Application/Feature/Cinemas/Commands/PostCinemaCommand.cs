
using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Cinemas.Commands
{
    public record PostCinemaCommand(CinemaDTO cinemaDTO) : IRequest<CinemaDTO>
    {
    }
}
