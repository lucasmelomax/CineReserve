

using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Seat.Queries
{
    public class GetAssentosReservadosQueryHandler : IRequestHandler<GetAssentosReservadosQuery, IEnumerable<SeatDTO>>
    {

        private readonly ISeatService _seatService;

        public GetAssentosReservadosQueryHandler(ISeatService seatService)
        {
            _seatService = seatService;
        }
        public async Task<IEnumerable<SeatDTO>> Handle(GetAssentosReservadosQuery request, CancellationToken cancellationToken)
        {
            if (request.sessionId == Guid.Empty) throw new ArgumentException("Id invalido.");

            var assentos = await _seatService.ObterAssentosReservados(request.sessionId);

            return assentos;
        }
    }
}
