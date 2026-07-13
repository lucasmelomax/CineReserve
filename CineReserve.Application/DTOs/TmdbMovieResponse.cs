

using System.Text.Json.Serialization;

namespace CineReserve.Application.DTOs
{
    public class TmdbMovieResponse
    {
        [JsonPropertyName("results")]
        public IEnumerable<TmdbMovieDTO> Results { get; set; } = [];
    }
}
