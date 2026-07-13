

using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Room.Commands
{
    public class PostRoomCommandHandler : IRequestHandler<PostRoomCommand, RoomDTO>
    {

        private readonly IUnitOfWork _uow;
        private readonly IRoomService _roomService;

        public PostRoomCommandHandler(IUnitOfWork uow, IRoomService roomService)
        {
            _uow = uow;
            _roomService = roomService;
        }

        public async Task<RoomDTO> Handle(PostRoomCommand request, CancellationToken ct)
        {
            if (request == null) throw new ArgumentException("Dados invalidos.");

            var criado = await _roomService.CriarRoom(request.roomDTO);

            if (criado == null) throw new KeyNotFoundException("Erro ao criar sala.");

            await _uow.SaveChangesAsync(ct);

            return criado;
        }
    }
}
