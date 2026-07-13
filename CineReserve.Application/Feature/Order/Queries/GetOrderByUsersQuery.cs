

using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Order.Queries
{
    public record GetOrderByUsersQuery() : IRequest<IEnumerable<OrderDTO>>
    {
    }
}
