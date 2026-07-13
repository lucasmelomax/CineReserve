

using CineReserve.Application.DTOs;
using CineReserve.Domain.Models;

namespace CineReserve.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDTO> CriarOrder(CreateOrderDTO createOrderDTO);
        Task ConfirmPayment(Guid orderId);
        Task<IEnumerable<OrderDTO>> GetOrdersByUser();
        Task<OrderDTO?> GetOrderById(Guid orderId);
    }
}
