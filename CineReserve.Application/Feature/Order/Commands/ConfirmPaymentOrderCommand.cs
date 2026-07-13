
using MediatR;

namespace CineReserve.Application.Feature.Order.Commands
{
    public record ConfirmPaymentOrderCommand(Guid OrderId) : IRequest<Unit>;
}
