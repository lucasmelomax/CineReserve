

using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Cinemas.Queries
{
    public class GetCinemaByIdQueryHandler : IRequestHandler<GetCinemaByIdQuery, CinemaDTO>
    {
        private readonly ICinemaService _cinemaService;

        public GetCinemaByIdQueryHandler(ICinemaService cinemaService)
        {
            _cinemaService = cinemaService;
        }

        public async Task<CinemaDTO> Handle(GetCinemaByIdQuery request, CancellationToken cancellationToken)
        {
            if (request.id == Guid.Empty)
                throw new ArgumentException("Id inválido");

            var cinema = await _cinemaService.BuscarCinemaPorId(request.id);

            if (cinema == null)
                throw new KeyNotFoundException("Cinema não encontrado");

            return cinema;
        }
    }
}
