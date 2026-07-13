

using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.User.Queries
{
    public record GetUserByIdQuery(Guid id) : IRequest<UserDTO>
    {
    }
}
