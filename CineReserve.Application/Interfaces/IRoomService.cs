

using CineReserve.Application.DTOs;

namespace CineReserve.Application.Interfaces
{
    public interface IRoomService
    {
        Task<RoomDTO> CriarRoom(RoomDTO room);
        Task<IEnumerable<RoomDTO>> BuscarRoomPorCinema(Guid id);
        Task<RoomDTO> BuscarRoomPorId(Guid id);
        Task<bool> DeletarRoomPorId(Guid id);
    }
}
