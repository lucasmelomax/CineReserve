

using CineReserve.Domain.Models;

namespace CineReserve.Application.Interfaces.TicketsGeneration
{
    public interface IPdfService
    {
        byte[] GenerateTicketPdf(Ticket ticket, byte[] qrCode, string seatName);
    }
}
