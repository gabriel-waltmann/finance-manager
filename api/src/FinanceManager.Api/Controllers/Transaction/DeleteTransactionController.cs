using api.Requests.Common;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Transactions.Delete;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.Transaction;

[ApiController]
[Tags("Transaction")]
[Route("/transaction/{id}")]
public class DeleteTransactionController(
    ILogger<DeleteTransactionController> logger,
    DeleteTransactionHandler handler
) : ControllerBase
{
    private readonly ILogger<DeleteTransactionController> _logger = logger;
    private readonly DeleteTransactionHandler _handler = handler;

    [HttpDelete]
    public async Task<ActionResult> ExecuteAsync(
        [FromRoute] RouteIdRequest route,
        CancellationToken cancellationToken
    )
    {
        try
        {
            await _handler.ExecuteAsync(route.Id, cancellationToken);
            
            return StatusCode(200);
        }
        catch (TransactionNotFoundException)
        {
            return StatusCode(200);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[DeleteTransactionController]");

            return StatusCode(500, new { error = "Internal server error"} );
        }
    }
}
