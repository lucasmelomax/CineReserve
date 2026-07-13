using CineReserve.Application.Feature.Order.Commands;
using CineReserve.Application.Feature.Order.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineReserve.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrderController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{OrderId:guid}", Name = "ObterOrder")]
        public async Task<IActionResult> GetOrderById(Guid OrderId, CancellationToken ct)
        {
            var pedido = await _mediator.Send(new GetOrderByIdQuery(OrderId), ct);

            if (pedido == null) return NotFound("Erro ao encontrar pedido.");

            return Ok(pedido);
        }

        [HttpGet("pedidos/user")]
        public async Task<IActionResult> GetOrdersByUser(CancellationToken ct)
        {
            var pedidos = await _mediator.Send(new GetOrderByUsersQuery(), ct);

            if (pedidos == null) return NotFound("Erro ao encontrar pedidos.");

            return Ok(pedidos);
        }

        [HttpPost]
        public async Task<IActionResult> PostOrder([FromBody] CreateOrderCommand command, CancellationToken ct)
        {
            var criado = await _mediator.Send(command, ct);

            if (criado == null) return NotFound("Erro ao criar pedido.");

            return CreatedAtRoute("ObterOrder", new { OrderId = criado.Id }, criado);
        }

        [HttpPatch("{orderId:guid}/payment")]
        public async Task<IActionResult> ConfirmPayment(Guid orderId, CancellationToken ct)
        {
            await _mediator.Send(new ConfirmPaymentOrderCommand(orderId), ct);

            return NoContent();
        }
    }
    }
