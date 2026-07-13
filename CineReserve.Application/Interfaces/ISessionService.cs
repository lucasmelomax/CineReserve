using CineReserve.Application.DTOs;

namespace CineReserve.Application.Interfaces
{
    public interface ISessionService
    {
        Task<SessionDTO> CriarSession(SessionDTO sessionDTO);
        Task<IEnumerable<SessionDTO>> BuscarSessionsPorCinema(Guid id);
        Task<SessionDTO> BuscarSessionPorId(Guid id);
        Task<bool> DeletarSessionPorId(Guid id);

    }
}
