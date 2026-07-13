
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Room.Commands
{
    public class DeleteRoomCommandHandler : IRequestHandler<DeleteRoomCommand, bool>
    {

        private readonly IUnitOfWork _uow;
        private readonly IRoomService _roomService;

        public DeleteRoomCommandHandler(IUnitOfWork uow, IRoomService roomService)
        {
            _uow = uow;
            _roomService = roomService;
        }
        public async Task<bool> Handle(DeleteRoomCommand request, CancellationToken ct)
        {
            if (request == null) throw new ArgumentException("Dados invalidos.");

            var excluido = await _roomService.DeletarRoomPorId(request.id);

            if (excluido == false) throw new KeyNotFoundException("Erro ao deletar sala.");

            await _uow.SaveChangesAsync(ct);

            return excluido;
        }
    }
}
