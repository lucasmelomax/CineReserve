
using CineReserve.Domain.Models.Enum;

namespace CineReserve.Application.DTOs
{
    public class OrderDTO
    {
        public Guid Id { get; set; } 
        public Guid UserId { get; set; }

        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }

        public OrderStatus Status { get; set; }

    }
}
