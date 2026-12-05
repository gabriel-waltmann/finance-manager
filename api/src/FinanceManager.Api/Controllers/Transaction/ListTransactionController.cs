using api.Mappings;
using api.Requests.Transaction;
using api.Responses.Transaction;
using FinanceManager.Application.Transactions.List;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.Transaction;

[ApiController]
[Tags("Transaction")]
[Route("/transactions")]
public class ListTransactionController(
    ILogger<ListTransactionController> logger,
    ListTransactionsHandler handler
) : ControllerBase
{
    private readonly ILogger<ListTransactionController> _logger = logger;
    private readonly ListTransactionsHandler _handler = handler;

  
    [HttpGet]
    public async Task<ActionResult<ListTransactionResponse>> ExecuteAsync(
        [FromQuery] ListTransactionRequest request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var result = await _handler.ExecuteAsync(
                TransactionRequestMapper.Map(request),
                cancellationToken
            );
            return StatusCode(200, TransactionResponseMapper.Map(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[ListTransactionController]");

            return StatusCode(500, new { error = "Internal server error"} );
        }
    }
}
