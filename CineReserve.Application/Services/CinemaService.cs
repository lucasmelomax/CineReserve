
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using CineReserve.Domain.Models;
using CineReserve.Domain.Repositories;

namespace CineReserve.Application.Services
{
    public class CinemaService : ICinemaService
    {

        private readonly ICinemaRepository _cinemaRepository;

        public CinemaService(ICinemaRepository cinemaRepository)
        {
            _cinemaRepository = cinemaRepository;
        }

        public async Task<CinemaDTO> BuscarCinemaPorId(Guid id)
        {
            if (id == Guid.Empty) throw new ArgumentException("Id inválido.");

            var cinema = await _cinemaRepository.GetById(id);

            return new CinemaDTO
            {
                id = cinema.Id,
                Name = cinema.Name,
                City = cinema.City
            };
        }

        public async Task<IEnumerable<CinemaDTO>> BuscarTodosCinemas()
        {
            var cinemas = await _cinemaRepository.GetAll();
            if (cinemas == null) throw new KeyNotFoundException("Cinemas inválidos.");

            return cinemas.Select(c => new CinemaDTO
            {
                id = c.Id,
                Name = c.Name,
                City = c.City
            });
        }

        public async Task<CinemaDTO> CriarCinema(CinemaDTO cinemaDTO)
        {
            if (cinemaDTO == null)
                throw new ArgumentNullException(nameof(cinemaDTO));

            var cinema = new Cinema(cinemaDTO.Name, cinemaDTO.City);

            await _cinemaRepository.Add(cinema);

            return new CinemaDTO
            {
                id = cinema.Id,
                Name = cinema.Name,
                City = cinema.City
            };
        }
    }
}
