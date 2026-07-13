
using CineReserve.Domain.Models;

namespace CineReserve.Application.DTOs
{
    public class MovieDTO
    {
        public Guid Id { get; set; } 
        public int ExternalId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Overview { get; set; } = string.Empty;
        public string PosterUrl { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
    }
}
