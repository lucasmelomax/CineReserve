
using CineReserve.Application.DTOs;
using CineReserve.Domain.Repositories;
using MediatR;

namespace CineReserve.Application.Feature.User.Queries
{
    public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, IEnumerable<UserDTO>>
    {
        private readonly IUserRepository _userRepository;

        public GetAllUsersQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<UserDTO>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await _userRepository.GetAll();
            return users.Select(x => new UserDTO {Id = x.Id, Email = x.Email });
        }
    }
}
