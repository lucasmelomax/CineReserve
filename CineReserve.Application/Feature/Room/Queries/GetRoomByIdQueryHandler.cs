
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Room.Queries
{
    public class GetRoomByIdQueryHandler : IRequestHandler<GetRoomByIdQuery, RoomDTO>
    {

        private readonly IRoomService _roomService;

        public GetRoomByIdQueryHandler(IRoomService roomService)
        {
            _roomService = roomService;
        }

        public async Task<RoomDTO> Handle(GetRoomByIdQuery request, CancellationToken cancellationToken)
        {
            if (request == null) throw new ArgumentException("Dados invalidos.");

            var sala = await _roomService.BuscarRoomPorId(request.id);

            if (sala == null) throw new KeyNotFoundException("Erro ao procura sala.");

            return sala;
        }
    }
}
