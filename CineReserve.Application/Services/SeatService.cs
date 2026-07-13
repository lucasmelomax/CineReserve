
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using CineReserve.Domain.Models;
using CineReserve.Domain.Repositories;

namespace CineReserve.Application.Services
{
    public class SeatService : ISeatService
    {
        private readonly ISeatRepository _seatRepository;

        public SeatService(ISeatRepository seatRepository)
        {
            _seatRepository = seatRepository;
        }

        public async Task<IEnumerable<SeatDTO>> ObterAssentosDaSessao(Guid sessionId)
        {
            if(sessionId == Guid.Empty) throw new ArgumentException("Sessão inválida.");

            var assentos = await _seatRepository.GetSeatsBySession(sessionId);

            return assentos.Select(a => new SeatDTO {Id = a.Id, SessionId = a.SessionId, Row = a.Row, Number = a.Number, IsReserved = a.IsReserved } );
        }

        public async Task<IEnumerable<SeatDTO>> ObterAssentosDisponiveis(Guid sessionId)
        {
            if (sessionId == Guid.Empty) throw new ArgumentException("Sessão inválida.");

            var assentos = await _seatRepository.GetAvailableSeatsBySession(sessionId);

            return assentos.Select(a => new SeatDTO { Id = a.Id, SessionId = a.SessionId, Row = a.Row, Number = a.Number, IsReserved = a.IsReserved });
        }

        public async Task<IEnumerable<SeatDTO>> ObterAssentosReservados(Guid sessionId)
        {
            if (sessionId == Guid.Empty) throw new ArgumentException("Sessão inválida.");

            var assentos = await _seatRepository.GetReservedSeatsBySession(sessionId);

            return assentos.Select(a => new SeatDTO { Id = a.Id, SessionId = a.SessionId, Row = a.Row, Number = a.Number, IsReserved = a.IsReserved });
        }

        public async Task GenerateSeats(Session session, Room room)
        {
            for (var row = 0; row < room.TotalRows; row++)
            {
                var rowString = ((char)('A' + row)).ToString();

                for (var seat = 1; seat <= room.SeatsPerRow; seat++)
                {
                    await _seatRepository.Add(new Seat(session.Id, rowString, seat));
                }
            }
        }
    }
}

