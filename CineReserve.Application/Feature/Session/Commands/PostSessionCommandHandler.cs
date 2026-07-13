

using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Session.Commands
{
    public class PostSessionCommandHandler : IRequestHandler<PostSessionCommand, SessionDTO>
    {
        private readonly IUnitOfWork _uow;
        private readonly ISessionService _sessionService;

        public PostSessionCommandHandler(IUnitOfWork uow, ISessionService sessionService)
        {
            _uow = uow;
            _sessionService = sessionService;
        }

        public async Task<SessionDTO> Handle(PostSessionCommand request, CancellationToken ct)
        {
            if (request == null) throw new ArgumentException("Dados invalidos.");

            var criado = await _sessionService.CriarSession(request.sessionDTO);

            if (criado == null) throw new KeyNotFoundException("Erro ao criar sessao.");

            await _uow.SaveChangesAsync(ct);

            return criado;
        }
    }
}
