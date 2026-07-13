

using CineReserve.Domain.Models;
using CineReserve.Domain.Repositories;
using CineReserve.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Infrastructure.Repositories
{
    internal class SeatRepository : ISeatRepository
    {

        private readonly AppDbContext _context;
        public SeatRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task Add(Seat seat)
        {
            await _context.AddAsync(seat);
        }
        public async Task<Seat?> GetById(Guid id)
        {
            var seat = await _context.Seats.FirstOrDefaultAsync(s => s.Id == id);

            return seat;
        }
        public async Task<IEnumerable<Seat>> GetSeatsBySession(Guid sessionId)
        {
            var seats = await _context.Seats.Where(s => s.SessionId == sessionId).ToListAsync();

            return seats;
        }

        public async Task<IEnumerable<Seat>> GetAvailableSeatsBySession(Guid sessionId)
        {
            var seats = await _context.Seats.Where(s => s.SessionId == sessionId && s.IsReserved == false).ToListAsync();

            return seats;
        }



        public async Task<IEnumerable<Seat>> GetReservedSeatsBySession(Guid sessionId)
        {
            var seats = await _context.Seats.Where(s => s.SessionId == sessionId && s.IsReserved == true).ToListAsync();

            return seats;
        }

    }
}
