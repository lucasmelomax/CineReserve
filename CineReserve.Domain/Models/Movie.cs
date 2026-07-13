
namespace CineReserve.Domain.Models
{
    public class Movie
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public int ExternalId { get; private set; } 
        public string Title { get; private set; } = string.Empty;
        public string Overview { get; private set; } = string.Empty;
        public string PosterUrl { get; private set; } = string.Empty;
        public int DurationMinutes { get; private set; }

        public List<Session> Sessions { get; set; } = null!;

        protected Movie() { }

        public Movie(int externalId, string title, string overview, string posterUrl, int durationMinutes)
        {
            ExternalId = externalId;
            Title = title;
            Overview = overview;
            PosterUrl = posterUrl;
            DurationMinutes = durationMinutes;
        }
    }
}
