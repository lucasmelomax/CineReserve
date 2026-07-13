
using System.Net.Http.Json;
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace CineReserve.Application.Services
{
    public class MovieProvider : IMovieProvider
    {

        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public MovieProvider(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["Tmdb:ApiKey"]!;
        }
        public async Task<MovieDTO?> GetMovieByIdAsync(int movieId)
        {
            var movie = await _httpClient.GetFromJsonAsync<TmdbMovieDTO>(
                $"movie/{movieId}?api_key={_apiKey}&language=pt-BR");

            if (movie is null)
                return null;

            return new MovieDTO
            {
                ExternalId = movie.Id,
                Title = movie.Title,
                Overview = movie.Overview,
                PosterUrl = $"https://image.tmdb.org/t/p/w500{movie.PosterPath}"
            };
        }

        public async Task<IEnumerable<MovieDTO>> GetPopularMoviesAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<TmdbMovieResponse>(
                $"movie/popular?api_key={_apiKey}&language=pt-BR");

            if (response is null)
                return [];

            return response.Results.Select(m => new MovieDTO
            {
                ExternalId = m.Id,
                Title = m.Title,
                Overview = m.Overview,
                PosterUrl = $"https://image.tmdb.org/t/p/w500{m.PosterPath}"
            });
        }

        public async Task<IEnumerable<MovieDTO>> SearchMoviesAsync(string title)
        {
            var response = await _httpClient.GetFromJsonAsync<TmdbMovieResponse>(
            $"search/movie?api_key={_apiKey}&query={Uri.EscapeDataString(title)}&language=pt-BR");

            if (response is null)
                return [];

            return response.Results.Select(m => new MovieDTO
            {
                ExternalId = m.Id,
                Title = m.Title,
                Overview = m.Overview,
                PosterUrl = $"https://image.tmdb.org/t/p/w500{m.PosterPath}"
            });
        }
    }
}
