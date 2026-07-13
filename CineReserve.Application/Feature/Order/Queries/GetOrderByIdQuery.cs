using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Order.Queries
{
    public record GetOrderByIdQuery(Guid id) : IRequest<OrderDTO>
    {
    }
}
