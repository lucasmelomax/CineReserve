

using CineReserve.Application.Interfaces;
using CineReserve.Application.Interfaces.TicketsGeneration;
using MediatR;

namespace CineReserve.Application.Feature.Ticket.Commands
{
    public class GenerateTicketsCommandHandler : IRequestHandler<GenerateTicketsCommand>
    {
        private readonly ITicketGenerationService _ticketGenerationService;
        private readonly IUnitOfWork _unitOfWork;

        public GenerateTicketsCommandHandler(ITicketGenerationService ticketGenerationService,IUnitOfWork unitOfWork)
        {
            _ticketGenerationService = ticketGenerationService;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(GenerateTicketsCommand request,CancellationToken cancellationToken)
        {
            await _ticketGenerationService.GenerateAsync(request.orderId);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
