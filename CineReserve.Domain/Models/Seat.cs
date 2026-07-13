
namespace CineReserve.Domain.Models
{
    public class Seat
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid SessionId { get; private set; }

        public string Row { get; private set; } = string.Empty;
        public int Number { get; private set; }

        public bool IsReserved { get; private set; }

        public Session Session { get; set; } = null!;

        protected Seat() { }

        public Seat(Guid sessionId, string row, int number)
        {
            SessionId = sessionId;
            Row = row;
            Number = number;
            IsReserved = false;
        }
        public void Reserve()
        {
            if (IsReserved)
                throw new InvalidOperationException("Assento já está reservado");

            IsReserved = true;
        }

        public void Release()
        {
            if (!IsReserved)
                throw new InvalidOperationException("Assento não está reservado");

            IsReserved = false;
        }
    }
}
