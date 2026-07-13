

using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Room.Queries
{
    public class GetRoomByCinemaQueryHandler : IRequestHandler<GetRoomByCinemaQuery, IEnumerable<RoomDTO>>
    {
        private readonly IRoomService _roomService;

        public GetRoomByCinemaQueryHandler(IRoomService roomService)
        {
            _roomService = roomService;
        }

        public async Task<IEnumerable<RoomDTO>> Handle(GetRoomByCinemaQuery request, CancellationToken ct)
        {
            if (request == null) throw new ArgumentException("Dados invalidos.");

            var salas = await _roomService.BuscarRoomPorCinema(request.id);

            if (salas == null) throw new KeyNotFoundException("Erro ao procurar salas.");

            return salas;
        }
    }
}
