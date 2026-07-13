
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using MediatR;

namespace CineReserve.Application.Feature.Order.Commands
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDTO>
    {
        private readonly IUnitOfWork _uow;
        private readonly IOrderService _orderService;
        public CreateOrderCommandHandler(IUnitOfWork unitOfWork, IOrderService orderService)
        {
            _uow = unitOfWork;
            _orderService = orderService;
        }
        public async Task<OrderDTO> Handle(CreateOrderCommand request, CancellationToken ct)
        {

            if (request == null) throw new ArgumentException("Dados invalidos.");

            var criado = await _orderService.CriarOrder(request.createOrderDTO);

            if (criado == null) throw new KeyNotFoundException("Erro ao criar pedido.");

            await _uow.SaveChangesAsync(ct);

            return criado;
        }
    }
}
