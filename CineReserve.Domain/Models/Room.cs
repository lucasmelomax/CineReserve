
namespace CineReserve.Domain.Models
{
    public class Room
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid CinemaId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public int TotalRows { get; private set; }
        public int SeatsPerRow { get; private set; }
        public int TotalSeats { get; private set; }

        public Cinema Cinema { get; set; } = null!;
        public List<Session> Sessions { get; set; } = null!;

        protected Room() { }
        public Room(Guid cinemaId, string name, int totalRows, int seatsPerRow)
        {
            if (totalRows <= 0)
                throw new ArgumentException("Quantidade de filas inválida.");

            if (seatsPerRow <= 0)
                throw new ArgumentException("Quantidade de assentos por fila inválida.");

            CinemaId = cinemaId;
            Name = name;
            TotalRows = totalRows;
            SeatsPerRow = seatsPerRow;

            TotalSeats = totalRows * seatsPerRow;
        }
        public void ValidateCapacity(int seatsRequested)
        {
            if (seatsRequested > TotalSeats)
                throw new InvalidOperationException("Capacidade excedida");
        }
    }
}
