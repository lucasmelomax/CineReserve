

using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Cinemas.Commands
{
    public class PostCinemaCommandHandler : IRequestHandler<PostCinemaCommand, CinemaDTO>
    {
        private readonly ICinemaService _cinemaService;
        private readonly IUnitOfWork _uow;

        public PostCinemaCommandHandler(ICinemaService cinemaService, IUnitOfWork uow)
        {
            _cinemaService = cinemaService;
            _uow = uow;
        }

        public async Task<CinemaDTO> Handle(PostCinemaCommand request, CancellationToken ct)
        {
            if (request.cinemaDTO.Name == null || request.cinemaDTO.City == null) throw new ArgumentException("Nome ou cidade inválido.");

            var criado = await _cinemaService.CriarCinema(request.cinemaDTO);

            if(criado == null) throw new KeyNotFoundException("Erro ao cadastrar cinema.");

            await _uow.SaveChangesAsync(ct);

            return criado;
        }
    }
}
