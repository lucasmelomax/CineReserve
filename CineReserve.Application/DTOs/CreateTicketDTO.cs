
using CineReserve.Domain.Models.Enum;

namespace CineReserve.Application.DTOs
{
    public class CreateTicketDTO
    {
        public Guid SeatId { get; set; }
        public TicketType ticketType { get; set; }
    }
}
