

using MediatR;

namespace CineReserve.Application.Feature.Ticket.Commands
{
    public record GenerateTicketsCommand(Guid orderId) : IRequest;
}
