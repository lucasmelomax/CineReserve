
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Session.Queries
{
    public class GetSessionByIdQueryHandler : IRequestHandler<GetSessionByIdQuery, SessionDTO>
    {

        private readonly ISessionService _sessionService;

        public GetSessionByIdQueryHandler(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<SessionDTO> Handle(GetSessionByIdQuery request, CancellationToken ct)
        {
            if (request == null) throw new ArgumentException("Dados invalidos.");

            var session = await _sessionService.BuscarSessionPorId(request.id);

            if (session == null) throw new KeyNotFoundException("Erro ao procura session.");

            return session;
        }
    }
}
