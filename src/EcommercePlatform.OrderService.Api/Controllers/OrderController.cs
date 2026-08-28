using EcommercePlatform.OrderService.Application.Features.Orders.CreateOrder;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EcommercePlatform.OrderService.Api.Controllers
{
    [Route("api/order")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrderController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateOrderAsync(
            [FromBody] CreateOrderCommand command,
            CancellationToken cancellationToken)
        {
            var orderId = await _mediator.Send(command, cancellationToken);
            return Created(string.Empty, orderId);
        }
    }
}
