using api.Requests.Common;
using api.Responses.Transaction;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Transactions.Get;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.Transaction;

[ApiController]
[Tags("Transaction")]
[Route("/transaction/{id}")]
public class GetTransactionController(
    ILogger<GetTransactionController> logger,
    GetTransactionHandler handler
) : ControllerBase
{
    private readonly ILogger<GetTransactionController> _logger = logger;
    private readonly GetTransactionHandler _handler = handler;

    [HttpGet]
    public async Task<ActionResult<GetTransactionResponse>> ExecuteAsync(
        [FromRoute] RouteIdRequest route,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var transaction = await _handler.ExecuteAsync(route.Id, cancellationToken);
            
            return StatusCode(200, TransactionResponseMapper.Map(transaction));
        }
        catch (TransactionNotFoundException ex)
        {
            return StatusCode(404, new { Error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[GetTransactionController]");

            return StatusCode(500, new { error = "Internal server error"} );
        }
    }
}
