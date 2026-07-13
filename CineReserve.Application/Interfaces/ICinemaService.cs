
using CineReserve.Application.DTOs;

namespace CineReserve.Application.Interfaces
{
    public interface ICinemaService
    {
        Task<CinemaDTO> CriarCinema(CinemaDTO cinemaDTO);
        Task<IEnumerable<CinemaDTO>> BuscarTodosCinemas();
        Task<CinemaDTO> BuscarCinemaPorId(Guid id);
    }
}
