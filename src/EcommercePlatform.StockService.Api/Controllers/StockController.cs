using EcommercePlatform.StockService.Application.Features.Stock.DecreaseStock;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EcommercePlatform.StockService.Api.Controllers;

[Route("api/stock")]
[ApiController]
public class StockController : ControllerBase
{
    private readonly IMediator _mediator;

    public StockController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPut("decrease")]
    public async Task<IActionResult> DecreaseAsync(
        [FromBody] DecreaseStockCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DecreaseStockCommand(request.OrderItemId, request.IdempotencyKey, request.ProductId, request.Quantity),
            cancellationToken);

        return result.Status switch
        {
            DecreaseStockStatus.Success => Ok(result),
            DecreaseStockStatus.InsufficientStock => UnprocessableEntity(result),
            _ => StatusCode((int)HttpStatusCode.InternalServerError, result)
        };
    }
}



