
using CineReserve.Domain.Models.Enum;

namespace CineReserve.Domain.Models
{
    public class Ticket
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid OrderId { get; private set; }
        public Guid SessionId { get; private set; }
        public Guid SeatId { get; private set; }
        public TicketType Type { get; private set; }
        public decimal Price { get; private set; }
        public bool Generated { get; private set; }
        public DateTime? GeneratedAt { get; private set; }
        public string? PdfPath { get; private set; }

        public Order Order { get; set; } = null!;
        public Session Session { get; set; } = null!;

        protected Ticket() { }

        public Ticket(Guid orderId, Guid sessionId, Guid seatId, TicketType type, decimal basePrice)
        {
            OrderId = orderId;

            SessionId = sessionId;
            SeatId = seatId;
            Type = type;

            Price = CalculatePrice(type, basePrice);
        }

        private decimal CalculatePrice(TicketType type, decimal basePrice)
        {
            if (basePrice <= 0)
                throw new ArgumentException("Preço base inválido");

            if (type == TicketType.Half)
            {
                return basePrice / 2;
            }

            return basePrice;
        }

        public void MarkAsGenerated(string pdfPath)
        {
            Generated = true;
            GeneratedAt = DateTime.UtcNow;
            PdfPath = pdfPath;
        }
    }
}
