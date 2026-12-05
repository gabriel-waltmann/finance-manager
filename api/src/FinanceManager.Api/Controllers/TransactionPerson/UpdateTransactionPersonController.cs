using api.Requests.Common;
using api.Requests.TransactionPerson;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.TransactionPersons.Update;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.TransactionPerson;

[ApiController]
[Tags("TransactionPerson")]
[Route("/transaction-person/{id}")]
public class UpdateTransactionPersonController(
    ILogger<UpdateTransactionPersonController> logger,
    UpdateTransactionPersonHandler handler
) : ControllerBase
{
    private readonly ILogger<UpdateTransactionPersonController> _logger = logger;
    private readonly UpdateTransactionPersonHandler _handler = handler;

    [HttpPut]
    public async Task<ActionResult> ExecuteAsync(
        [FromRoute] RouteIdRequest route,
        [FromBody] UpdateTransactionPersonRequest request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            await _handler.ExecuteAsync(
                new UpdateTransactionPersonCommand(route.Id, request.PersonId, request.TransactionId),
                cancellationToken
            );

            return StatusCode(200);
        }
        catch (TransactionPersonAlreadyExistsException ex)
        {
            return StatusCode(409, new { Error = ex.Message });
        }
        catch (TransactionPersonNotFoundException ex)
        {
            return StatusCode(404, new { Error = ex.Message });
        }
        catch (PersonNotFoundException ex)
        {
            return StatusCode(404, new { Error = ex.Message });
        }
        catch (TransactionNotFoundException ex)
        {
            return StatusCode(404, new { Error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[UpdateTransactionPersonController]");

            return StatusCode(500, new { error = "Internal server error"} );
        }
    }
}
