

using CineReserve.Application.DTOs;
using CineReserve.Domain.Repositories;
using MediatR;

namespace CineReserve.Application.Feature.User.Queries
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDTO>
    {
        private readonly IUserRepository _userRepository;

        public GetUserByIdQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserDTO> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            if (request.id == Guid.Empty) throw new ArgumentException("Id inválido.");
            var user = await _userRepository.GetUserById(request.id);

            if (user == null) throw new KeyNotFoundException("Usuario nao existe.");
            return new UserDTO {Id = user.Id, Email = user.Email };

        }
    }
}
