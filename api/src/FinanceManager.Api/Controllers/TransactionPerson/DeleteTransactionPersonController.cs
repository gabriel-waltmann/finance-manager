using api.Requests.Common;
using FinanceManager.Application.TransactionPersons.Delete;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.TransactionPerson;

[ApiController]
[Tags("TransactionPerson")]
[Route("/transaction-person/{id}")]
public class DeleteTransactionPersonController(
    ILogger<DeleteTransactionPersonController> logger,
    DeleteTransactionPersonHandler handler
) : ControllerBase
{
    private readonly ILogger<DeleteTransactionPersonController> _logger = logger;
    private readonly DeleteTransactionPersonHandler _handler = handler;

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
        catch (Exception ex)
        {
            _logger.LogError(ex, "[DeleteTransactionPersonController]");

            return StatusCode(500, new { error = "Internal server error"} );
        }
    }
}
