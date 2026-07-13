

namespace CineReserve.Application.Interfaces.TicketsGeneration
{
    public interface ITicketGenerationService
    {
        Task GenerateAsync(Guid orderId);
    }
}
