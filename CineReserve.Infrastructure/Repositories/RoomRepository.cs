
using CineReserve.Domain.Models;
using CineReserve.Domain.Repositories;
using CineReserve.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Infrastructure.Repositories
{
    internal class RoomRepository : IRoomRepository
    {

        private readonly AppDbContext _context;

        public RoomRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task Add(Room room)
        {
            await _context.AddAsync(room);
        }

        public async Task<IEnumerable<Room>> GetAllRoomsByCinema(Guid id)
        {
            return await _context.Rooms
                .Include(r => r.Sessions)
                .Where(r => r.CinemaId == id)
                .ToListAsync();
        }

        public async Task<Room> GetById(Guid id)
        {
            var room = await _context.Rooms.FirstOrDefaultAsync(c => c.Id == id);

            return room;
        }
        public async Task Delete(Guid id)
        {
            var room = await _context.Rooms.FirstOrDefaultAsync(c => c.Id == id);

            _context.Rooms.Remove(room);
        }
    }
}
