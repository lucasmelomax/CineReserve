
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces;
using CineReserve.Application.Interfaces.Messaging;
using CineReserve.Application.Interfaces.Token;
using CineReserve.Domain.Models;
using CineReserve.Domain.Repositories;
using MediatR;

namespace CineReserve.Application.Services
{
    public class OrderService : IOrderService
    {   
        private readonly IOrderRepository _orderRepository;
        private readonly ISeatRepository _seatRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IUnitOfWork _uow;
        private readonly IRabbitMqProducer _producer;

        public OrderService(IOrderRepository orderRepository, ISeatRepository seatRepository, ISessionRepository sessionRepository, IUserRepository userRepository, ICurrentUserService currentUserService, IUnitOfWork uow, IRabbitMqProducer producer)
        {
            _orderRepository = orderRepository;
            _seatRepository = seatRepository;
            _sessionRepository = sessionRepository;
            _userRepository = userRepository;
            _currentUserService = currentUserService;
            _uow = uow;
            _producer = producer;
        }

        public async Task ConfirmPayment(Guid orderId)
        {
            if (orderId == Guid.Empty) throw new ArgumentException("Id inválido.");

            var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("Usuário não identificado.");

            var order = await _orderRepository.GetByIdAndUser(orderId, userId);

            if (order is null) throw new KeyNotFoundException("Pedido não encontrado.");

            order.ConfirmPayment();

            await _uow.SaveChangesAsync();

            await _producer.PublishAsync(
                "cinema.events",
                "payment.approved",
                 new PaymentApprovedEvent(orderId));
        }

        public async Task<OrderDTO> CriarOrder(CreateOrderDTO createOrderDTO)
        {
            var userId = _currentUserService.UserId
                ?? throw new UnauthorizedAccessException("Usuário não identificado.");

            if (!createOrderDTO.Tickets.Any())
                throw new ArgumentException("Selecione ao menos um ingresso.");

            var user = await _userRepository.GetUserById(userId);
            if (user is null)
                throw new KeyNotFoundException("Usuário não encontrado.");

            var order = new Order(userId);

            foreach (var ticket in createOrderDTO.Tickets)
            {
                var seat = await _seatRepository.GetById(ticket.SeatId);
                if (seat is null)
                    throw new KeyNotFoundException("Assento não encontrado.");

                var session = await _sessionRepository.GetById(seat.SessionId);
                if (session is null)
                    throw new KeyNotFoundException("Sessão não encontrada.");

                session.ValidateCanSell();

                if (seat.IsReserved)
                    throw new InvalidOperationException("Assento já reservado.");

                seat.Reserve();

                var ticketCriado = new Ticket(
                    order.Id,
                    session.Id,
                    seat.Id,
                    ticket.ticketType,
                    session.Price);

                order.AddTicket(ticketCriado);
            }

            await _orderRepository.Add(order);

            return new OrderDTO
            {
                Id = order.Id,
                UserId = order.UserId,
                CreatedAt = order.CreatedAt,
                TotalAmount = order.TotalAmount,
                Status = order.Status
            };
        }

        public async Task<OrderDTO?> GetOrderById(Guid orderId)
        {
            if (orderId == Guid.Empty)
                throw new ArgumentException("Id inválido.");

            var userId = _currentUserService.UserId
                ?? throw new UnauthorizedAccessException("Usuário não identificado.");

            var order = await _orderRepository.GetByIdAndUser(orderId, userId);

            if (order is null)
                throw new KeyNotFoundException("Pedido não encontrado.");

            return new OrderDTO
            {
                Id = order.Id,
                UserId = order.UserId,
                CreatedAt = order.CreatedAt,
                TotalAmount = order.TotalAmount,
                Status = order.Status
            };
        }

        public async Task<IEnumerable<OrderDTO>> GetOrdersByUser()
        {
            var userId = _currentUserService.UserId
                 ?? throw new UnauthorizedAccessException("Usuário não identificado.");

            var orders = await _orderRepository.GetOrdersByUser(userId);

            return orders.Select(x => new OrderDTO
            {
                Id = x.Id,
                UserId = x.UserId,
                CreatedAt = x.CreatedAt,
                TotalAmount = x.TotalAmount,
                Status = x.Status
            });
        }
    }
}
