
using CineReserve.Domain.Models;
using CineReserve.Domain.Repositories;
using CineReserve.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Infrastructure.Repositories
{
    internal class CinemaRepository : ICinemaRepository
    {

        private readonly AppDbContext _context;

        public CinemaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task Add(Cinema cinema)
        {
            await _context.AddAsync(cinema);
        }

        public async Task<IEnumerable<Cinema>> GetAll()
        {
            return await _context.Cinemas.ToListAsync();
        }

        public async Task<Cinema> GetById(Guid id)
        {
            var cinema = await _context.Cinemas.FirstOrDefaultAsync(c => c.Id == id);

            return cinema;
        }
    }
}
