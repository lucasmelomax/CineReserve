
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Order.Queries
{
    public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDTO>
    {
        private readonly IOrderService _orderService;

        public GetOrderByIdQueryHandler(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<OrderDTO> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            if (request == null) throw new ArgumentException("Dados invalidos.");

            var pedido = await _orderService.GetOrderById(request.id);

            if (pedido == null) throw new KeyNotFoundException("Erro ao procurar pedido.");

            return pedido;
        }
    }
}
