
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Seat.Queries
{
    public class GetAssentoBySessaoQueryHandler : IRequestHandler<GetAssentoBySessaoQuery, IEnumerable<SeatDTO>>
    {

        private readonly ISeatService _seatService;

        public GetAssentoBySessaoQueryHandler(ISeatService seatService)
        {
            _seatService = seatService;
        }

        public async Task<IEnumerable<SeatDTO>> Handle(GetAssentoBySessaoQuery request, CancellationToken cancellationToken)
        {
            if (request.sessionId == Guid.Empty) throw new ArgumentException("Id invalido.");

            var assentos = await _seatService.ObterAssentosDaSessao(request.sessionId);

            return assentos;
        }
    }
}
