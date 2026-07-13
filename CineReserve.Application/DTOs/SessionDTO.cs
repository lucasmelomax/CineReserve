

using CineReserve.Domain.Models;

namespace CineReserve.Application.DTOs
{
    public class SessionDTO
    {
        public Guid Id { get; set; }
        public Guid MovieId { get; set; }
        public Guid RoomId { get; set; }
        public DateTime StartTime { get; set; }
        public decimal Price { get; set; }
    }
}
