
using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.User.Queries
{
    public record GetAllUsersQuery() : IRequest<IEnumerable<UserDTO>>
    {
    }
}
