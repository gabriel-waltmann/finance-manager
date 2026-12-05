using api.Requests.Transaction;
using api.Responses.Transaction;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Transactions.Create;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.Transaction;

[ApiController]
[Tags("Transaction")]
[Route("/transaction")]
public class CreateTransactionController(
    ILogger<CreateTransactionController> logger,
    CreateTransactionHandler handler
) : ControllerBase
{
    private readonly ILogger<CreateTransactionController> _logger = logger;
    private readonly CreateTransactionHandler _handler = handler;
    
    [HttpPost]
    public async Task<ActionResult<TransactionResponse>> ExecuteAsync(
        [FromBody] CreateTransactionRequest request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var transaction = await _handler.ExecuteAsync(
                new CreateTransactionCommand(request.Date, request.Title, request.Amount),
                cancellationToken
            );

            return StatusCode(201, TransactionResponseMapper.Map(transaction));
        }
        catch (TransactionAlreadyExistsException ex)
        {
            return StatusCode(409, new { Error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[CreateTransactionController]");

            return StatusCode(500, new { error = "Internal server error"} );
        }
    }
}
