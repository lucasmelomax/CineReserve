
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Seat.Queries
{
    public class GetAssentosDisponiveisQueryHandler : IRequestHandler<GetAssentosDisponiveisQuery, IEnumerable<SeatDTO>>
    {

        private readonly ISeatService _seatService;

        public GetAssentosDisponiveisQueryHandler(ISeatService seatService)
        {
            _seatService = seatService;
        }
        public async Task<IEnumerable<SeatDTO>> Handle(GetAssentosDisponiveisQuery request, CancellationToken cancellationToken)
        {
            if (request.sessionId == Guid.Empty) throw new ArgumentException("Id invalido.");

            var assentos = await _seatService.ObterAssentosDisponiveis(request.sessionId);

            return assentos;
        }
    }
}
