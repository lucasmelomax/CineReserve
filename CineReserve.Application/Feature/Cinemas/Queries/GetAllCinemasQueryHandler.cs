
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Cinemas.Queries
{
    public class GetAllCinemasQueryHandler : IRequestHandler<GetAllCinemasQuery, IEnumerable<CinemaDTO>>
    {

        private readonly ICinemaService _cinemaService;

        public GetAllCinemasQueryHandler(ICinemaService cinemaService)
        {
            _cinemaService = cinemaService;
        }

        public async Task<IEnumerable<CinemaDTO>> Handle(GetAllCinemasQuery request, CancellationToken cancellationToken)
        {

            var cinemas = await _cinemaService.BuscarTodosCinemas();

            if (cinemas == null)
                throw new KeyNotFoundException("Cinema não encontrado");

            return cinemas;
        }
    }
}
