
namespace CineReserve.Domain.Models
{
    public class Session
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid MovieId { get; private set; }
        public Guid RoomId { get; private set; }

        public DateTime StartTime { get; private set; }
        public decimal Price { get; private set; }

        public Movie Movie { get; set; } = null!;
        public Room Room { get; set; } = null!;

        public List<Seat> Seats { get; set; } = null!;

        protected Session() { }

        public Session(Guid movieId, Guid roomId, DateTime startTime, decimal price)
        {
            if (price <= 0)
                throw new ArgumentException("Preço inválido");

            MovieId = movieId;
            RoomId = roomId;
            StartTime = startTime;
            Price = price;
        }


        public bool IsInThePast()
        {
            return StartTime < DateTime.UtcNow;
        }

        public void ValidateCanSell()
        {
            if (IsInThePast())
                throw new InvalidOperationException("Sessão já iniciada");
        }
    }
}
