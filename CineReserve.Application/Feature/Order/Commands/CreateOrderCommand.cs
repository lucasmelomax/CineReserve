

using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Order.Commands
{
    public record CreateOrderCommand(CreateOrderDTO createOrderDTO) : IRequest<OrderDTO>
    {
    }
}
