

using CineReserve.Domain.Models;
using CineReserve.Domain.Repositories;
using CineReserve.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {

        private readonly AppDbContext _context;

        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task Add(Order order)
        {
            await _context.Orders.AddAsync(order);
        }

        public async Task<Order?> GetById(Guid id)
        {
            return await _context.Orders.Include(o => o.Tickets).ThenInclude(t => t.Session).ThenInclude(s => s.Movie)
            .Include(o => o.Tickets).ThenInclude(t => t.Session).ThenInclude(s => s.Room)
            .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IEnumerable<Order>> GetOrdersByUser(Guid id)
        {
            var orders = await _context.Orders.Where(x => x.UserId == id).ToListAsync();
            return orders;
        }
        public async Task<Order?> GetByIdAndUser(Guid orderId, Guid userId)
        {
            return await _context.Orders
                .Include(o => o.Tickets)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);
        }
    }
}
