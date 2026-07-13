using CineReserve.Application.DTOs.Auth;
using CineReserve.Application.Feature.User.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CineReserve.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDTO request, CancellationToken ct)
        {
            var command = new RegisterUserCommand(request);
            var result = await _mediator.Send(command, ct);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDTO request, CancellationToken ct)
        {
            var command = new LoginUserCommand(request);
            var result = await _mediator.Send(command, ct);
            return Ok(result);
        }
    }
}
