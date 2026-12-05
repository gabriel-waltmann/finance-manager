using api.Requests.TransactionPerson;
using api.Responses.Transaction;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.TransactionPersons.Create;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.TransactionPerson;

[ApiController]
[Tags("TransactionPerson")]
[Route("/transaction-person")]
public class CreateTransactionPersonController(
    ILogger<CreateTransactionPersonController> logger,
    CreateTransactionPersonHandler handler
) : ControllerBase
{
    private readonly ILogger<CreateTransactionPersonController> _logger = logger;
    private readonly CreateTransactionPersonHandler _handler = handler;

    [HttpPost]
    public async Task<ActionResult> ExecuteAsync(
        [FromBody] CreateTransactionPersonRequest request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var transactionPerson = await _handler.ExecuteAsync(
                new CreateTransactionPersonCommand(request.PersonId, request.TransactionId),
                cancellationToken
            );

            return StatusCode(201, TransactionResponseMapper.Map(transactionPerson));
        }
        catch (TransactionPersonAlreadyExistsException ex)
        {
            return StatusCode(409, new { Error = ex.Message });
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
            _logger.LogError(ex, "[CreateTransactionPersonController]");

            return StatusCode(500, new { error = "Internal server error"} );
        }
    }
}
