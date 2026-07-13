

using CineReserve.Domain.Models;

namespace CineReserve.Domain.Repositories
{
    public interface IOrderRepository
    {
        Task Add(Order order);
        Task<IEnumerable<Order>> GetOrdersByUser(Guid id);
        Task<Order?> GetByIdAndUser(Guid orderId, Guid userId);
        Task<Order?> GetById(Guid id);
    }
}
