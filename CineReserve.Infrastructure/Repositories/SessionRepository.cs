
using CineReserve.Domain.Models;
using CineReserve.Domain.Repositories;
using CineReserve.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Infrastructure.Repositories
{
    internal class SessionRepository : ISessionRepository
    {
        private readonly AppDbContext _context;

        public SessionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task Add(Session session)
        {
            await _context.AddAsync(session);
        }

        public async Task<IEnumerable<Session>> GetAllByCinema(Guid id)
        {
            return await _context.Sessions
            .Where(s => s.Room.CinemaId == id)
            .ToListAsync();
        }

        public async Task<Session> GetById(Guid id)
        {
            var session = await _context.Sessions.FirstOrDefaultAsync(c => c.Id == id);

            return session;
        }
        public async Task Delete(Guid id)
        {
            var session = await _context.Sessions.FirstOrDefaultAsync(c => c.Id == id);

            _context.Sessions.Remove(session);
        }

    }
}
