
using CineReserve.Domain.Models.Enum;

namespace CineReserve.Domain.Models
{
    public class Order
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid UserId { get; private set; }

        public DateTime CreatedAt { get; private set; }
        public decimal TotalAmount { get; private set; }

        public OrderStatus Status { get; private set; }

        public List<Ticket> Tickets { get; private set; } = [];

        protected Order() { }

        public Order(Guid userId)
        {
            UserId = userId;
            Status = OrderStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }
        
        public void AddTicket(Ticket ticket)
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Pedido já finalizado");

            Tickets.Add(ticket);
            TotalAmount += ticket.Price;
        }

        public void ConfirmPayment()
        {
            if (!Tickets.Any())
                throw new InvalidOperationException("Pedido sem ingressos");

            Status = OrderStatus.Paid;
        }

        public void Cancel()
        {
            Status = OrderStatus.Cancelled;
        }
    }
}
