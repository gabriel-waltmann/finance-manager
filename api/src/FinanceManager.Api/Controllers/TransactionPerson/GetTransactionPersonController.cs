using api.Requests.Common;
using api.Responses.Transaction;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.TransactionPersons.Get;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.TransactionPerson;

// TODO: Document all routes in a Bruno workspace
[ApiController]
[Tags("TransactionPerson")]
[Route("/transaction-person/{id}")]
public class GetTransactionPersonController(
    ILogger<GetTransactionPersonController> logger,
    GetTransactionPersonHandler handler
) : ControllerBase
{
    private readonly ILogger<GetTransactionPersonController> _logger = logger;
    private readonly GetTransactionPersonHandler _handler = handler;

    [HttpGet]
    public async Task<ActionResult<TransactionPersonResponse>> ExecuteAsync(
        [FromRoute] RouteIdRequest route,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var transactionPerson = await _handler.ExecuteAsync(route.Id, cancellationToken);

            return StatusCode(200, TransactionResponseMapper.Map(transactionPerson));
        }
        catch (TransactionPersonNotFoundException ex)
        {
            return StatusCode(404, new { Error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[GetTransactionPersonController]");

            return StatusCode(500, new { error = "Internal server error"} );
        }
    }
}
