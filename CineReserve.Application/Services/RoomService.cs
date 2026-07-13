
using System.Xml.Linq;
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using CineReserve.Domain.Models;
using CineReserve.Domain.Repositories;

namespace CineReserve.Application.Services
{
    public class RoomService : IRoomService
    {
        
        private readonly IRoomRepository _roomRepository;

        public RoomService(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task<IEnumerable<RoomDTO>> BuscarRoomPorCinema(Guid id)
        {
            if(id == Guid.Empty) throw new ArgumentException("Id inválido.");
            var rooms = await _roomRepository.GetAllRoomsByCinema(id);

            if (rooms == null) throw new KeyNotFoundException("Sala inválida.");

            return rooms.Select(r => new RoomDTO { Id = r.Id, CinemaId = r.CinemaId, Name = r.Name, TotalRows = r.TotalRows, SeatsPerRow = r.SeatsPerRow, TotalSeats = r.TotalSeats });
        }

        public async Task<RoomDTO> BuscarRoomPorId(Guid id)
        {
            if (id == Guid.Empty) throw new ArgumentException("Id inválido.");
            var room = await _roomRepository.GetById(id);

            if (room == null) throw new KeyNotFoundException("Sala inválida.");
            return new RoomDTO { Id = room.Id, CinemaId = room.CinemaId, Name = room.Name, TotalRows = room.TotalRows, SeatsPerRow = room.SeatsPerRow, TotalSeats = room.TotalSeats };
        }

        public async Task<RoomDTO> CriarRoom(RoomDTO room)
        {
            if (room == null) throw new ArgumentException("Sala inválida.");
            var sala = new Room(room.CinemaId, room.Name, room.TotalRows, room.SeatsPerRow);
            await _roomRepository.Add(sala);
            return new RoomDTO { Id = sala.Id, CinemaId = sala.CinemaId, Name = sala.Name, TotalRows = sala.TotalRows, SeatsPerRow = sala.SeatsPerRow, TotalSeats = sala.TotalSeats };
        }

        public async Task<bool> DeletarRoomPorId(Guid id)
        {
            if (id == Guid.Empty) throw new ArgumentException("Id inválido.");
            await _roomRepository.Delete(id);
            return true;
        }
    }
}
