
using CineReserve.Application.DTOs;
using CineReserve.Domain.Models;

namespace CineReserve.Application.Interfaces
{
    public interface ISeatService
    {
        Task GenerateSeats(Session session, Room room);
        Task<IEnumerable<SeatDTO>> ObterAssentosDaSessao(Guid sessionId);
        Task<IEnumerable<SeatDTO>> ObterAssentosDisponiveis(Guid sessionId);
        Task<IEnumerable<SeatDTO>> ObterAssentosReservados(Guid sessionId);
    }
}
