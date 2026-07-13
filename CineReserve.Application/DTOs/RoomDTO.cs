

namespace CineReserve.Application.DTOs
{
    public class RoomDTO
    {
        public Guid Id { get; set; }
        public Guid CinemaId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int TotalRows { get; set; }
        public int SeatsPerRow { get; set; }
        public int TotalSeats { get; set; }
    }
}
