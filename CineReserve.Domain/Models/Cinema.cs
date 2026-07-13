
namespace CineReserve.Domain.Models
{
    public class Cinema
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Name { get; private set; } = string.Empty;
        public string City { get; private set; } = string.Empty;

        public List<Room> Rooms { get; set; } = null!;

        protected Cinema() { }

        public Cinema(string name, string city)
        {
            Name = name;
            City = city;
        }
    }
}
