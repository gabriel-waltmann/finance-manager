using api.Requests.Common;
using api.Responses.Transaction;
using api.Responses.TransactionPerson;
using FinanceManager.Application.TransactionPersons.List;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.TransactionPerson;

[ApiController]
[Tags("TransactionPerson")]
[Route("/transaction-persons")]
public class ListTransactionPersonController(
    ILogger<ListTransactionPersonController> logger,
    ListTransactionPersonsHandler handler
) : ControllerBase
{
    private readonly ILogger<ListTransactionPersonController> _logger = logger;
    private readonly ListTransactionPersonsHandler _handler = handler;

    [HttpGet]
    public async Task<ActionResult<ListTransactionPersonResponse>> ExecuteAsync(
        [FromQuery] WithDeletedRequest request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var transactionPersons = await _handler.ExecuteAsync(
                request.WithDeleted,
                cancellationToken
            );
            var response = TransactionResponseMapper.Map(transactionPersons);

            return StatusCode(200, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[ListTransactionPersonController]");

            return StatusCode(500, new { error = "Internal server error"} );
        }
    }
}
