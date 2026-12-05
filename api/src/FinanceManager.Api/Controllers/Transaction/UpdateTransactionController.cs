using api.Requests.Transaction;
using api.Requests.Common;
using FinanceManager.Application.Transactions.Update;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.Transaction;

[ApiController]
[Tags("Transaction")]
[Route("/transaction/{id}")]
public class UpdateTransactionController(
    ILogger<UpdateTransactionController> logger,
    UpdateTransactionHandler handler
) : ControllerBase
{
    private readonly ILogger<UpdateTransactionController> _logger = logger;
    private readonly UpdateTransactionHandler _handler = handler;

    [HttpPut]
    public async Task<ActionResult> ExecuteAsync(
        [FromRoute] RouteIdRequest route,
        [FromBody] UpdateTransactionRequest dto,
        CancellationToken cancellationToken
    )
    {
        try
        {
            await _handler.ExecuteAsync(
                new UpdateTransactionCommand(route.Id, dto.Date, dto.Title, dto.Amount),
                cancellationToken
            );
            
            return StatusCode(200);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[UpdateTransactionController]");

            return StatusCode(500, new { error = "Internal server error"} );
        }
    }
}
