

using CineReserve.Domain.Models;
using CineReserve.Domain.Repositories;
using CineReserve.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Infrastructure.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly AppDbContext _context;

        public MovieRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task Add(Movie movie)
        {
            await _context.AddAsync(movie);
        }

        public async Task<IEnumerable<Movie>> GetAll()
        {
            return await _context.Movies.ToListAsync();
        }

        public async Task<Movie> GetByExternalId(int externalId)
        {
            var movie = await _context.Movies.FirstOrDefaultAsync(c => c.ExternalId == externalId);

            return movie;
        }
    }
}
