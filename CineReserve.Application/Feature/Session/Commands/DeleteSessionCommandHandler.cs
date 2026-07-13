
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Session.Commands
{
    public class DeleteSessionCommandHandler : IRequestHandler<DeleteSessionCommand, bool>
    {
        private readonly IUnitOfWork _uow;
        private readonly ISessionService _sessionService;

        public DeleteSessionCommandHandler(IUnitOfWork uow, ISessionService sessionService)
        {
            _uow = uow;
            _sessionService = sessionService;
        }

        public async Task<bool> Handle(DeleteSessionCommand request, CancellationToken ct)
        {
            if (request == null) throw new ArgumentException("Dados invalidos.");

            var excluido = await _sessionService.DeletarSessionPorId(request.id);

            if (excluido == false) throw new KeyNotFoundException("Erro ao deletar sala.");

            await _uow.SaveChangesAsync(ct);

            return excluido;
        }
    }
}
