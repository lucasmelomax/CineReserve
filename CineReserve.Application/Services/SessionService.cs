
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using CineReserve.Domain.Models;
using CineReserve.Domain.Repositories;

namespace CineReserve.Application.Services
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ISeatService _seatService;
        private readonly IRoomRepository _roomRepository;

        public SessionService(ISessionRepository sessionRepository, ISeatService seatService, IRoomRepository roomRepository)
        {
            _sessionRepository = sessionRepository;
            _seatService = seatService;
            _roomRepository = roomRepository;
        }

        public async Task<SessionDTO> BuscarSessionPorId(Guid id)
        {
            if (id == Guid.Empty) throw new ArgumentException("Id inválido.");
            var session = await _sessionRepository.GetById(id);

            if (session == null) throw new KeyNotFoundException("Sessao inválida.");

            return new SessionDTO { Id = session.Id, MovieId = session.MovieId, RoomId = session.RoomId, StartTime = session.StartTime, Price = session.Price };
        }

        public async Task<IEnumerable<SessionDTO>> BuscarSessionsPorCinema(Guid id)
        {
            if (id == Guid.Empty) throw new ArgumentException("Id inválido.");
            var session = await _sessionRepository.GetAllByCinema(id);

            if (session == null) throw new KeyNotFoundException("Session inválida.");

            return session.Select(r => new SessionDTO { Id = r.Id, MovieId = r.MovieId, RoomId = r.RoomId, StartTime = r.StartTime, Price = r.Price });
        }

        public async Task<SessionDTO> CriarSession(SessionDTO sessionDTO)
        {
            if (sessionDTO == null) throw new KeyNotFoundException("Session inválida.");
            if (sessionDTO.StartTime <= DateTime.UtcNow) throw new KeyNotFoundException("Data da sessão inválida.");
            var session = new Session(sessionDTO.MovieId, sessionDTO.RoomId, sessionDTO.StartTime, sessionDTO.Price);

            var room = await _roomRepository.GetById(sessionDTO.RoomId);
            if (room is null) throw new KeyNotFoundException("Sala não encontrada.");

            await _sessionRepository.Add(session);
            await _seatService.GenerateSeats(session, room);

            return new SessionDTO { Id = session.Id, MovieId = session.MovieId, RoomId = session.RoomId, StartTime = session.StartTime, Price = session.Price };
        }

        public async Task<bool> DeletarSessionPorId(Guid id)
        {
            if (id == Guid.Empty) throw new ArgumentException("Id inválido.");
            await _sessionRepository.Delete(id);
            return true;
        }
    }
}
