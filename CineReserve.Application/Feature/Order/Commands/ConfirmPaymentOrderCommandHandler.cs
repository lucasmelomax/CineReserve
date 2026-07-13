
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using CineReserve.Application.Interfaces.Messaging;
using MediatR;

namespace CineReserve.Application.Feature.Order.Commands
{
    public class ConfirmPaymentOrderCommandHandler : IRequestHandler<ConfirmPaymentOrderCommand, Unit>
    {
        private readonly IUnitOfWork _uow;
        private readonly IOrderService _orderService;
        private readonly IRabbitMqProducer _producer;

        public ConfirmPaymentOrderCommandHandler(IUnitOfWork uow, IOrderService orderService, IRabbitMqProducer producer)
        {
            _uow = uow;
            _orderService = orderService;
            _producer = producer;
        }

        public async Task<Unit> Handle(ConfirmPaymentOrderCommand request, CancellationToken ct)
        {
            if (request.OrderId == Guid.Empty) throw new ArgumentException("Id do pedido inválido.");

            await _orderService.ConfirmPayment(request.OrderId);

            await _uow.SaveChangesAsync(ct);

            await _producer.PublishAsync(
                    "cinema.events",
                    "payment.approved",
                    new PaymentApprovedEvent(request.OrderId));

            return Unit.Value;
        }
    }
}
