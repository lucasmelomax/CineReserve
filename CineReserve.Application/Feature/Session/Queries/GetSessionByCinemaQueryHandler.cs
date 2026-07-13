
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Session.Queries
{
    public class GetSessionByCinemaQueryHandler : IRequestHandler<GetSessionByCinemaQuery, IEnumerable<SessionDTO>>
    {

        private readonly ISessionService _sessionService;

        public GetSessionByCinemaQueryHandler(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<IEnumerable<SessionDTO>> Handle(GetSessionByCinemaQuery request, CancellationToken ct)
        {
            if (request == null) throw new ArgumentException("Dados invalidos.");

            var session = await _sessionService.BuscarSessionsPorCinema(request.id);

            if (session == null) throw new KeyNotFoundException("Erro ao procurar sessao.");

            return session;
        }
    }
}
