
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Order.Queries
{
    public class GetOrderByUsersQueryHandler : IRequestHandler<GetOrderByUsersQuery, IEnumerable<OrderDTO>>
    {
        private readonly IOrderService _orderService;
        public GetOrderByUsersQueryHandler(IOrderService orderService)
        {
            _orderService = orderService;
        }
        public async Task<IEnumerable<OrderDTO>> Handle(GetOrderByUsersQuery request, CancellationToken cancellationToken)
        {

            var pedido = await _orderService.GetOrdersByUser();

            if (pedido == null) throw new KeyNotFoundException("Erro ao procurar pedido.");

            return pedido;
        }
    }
}
