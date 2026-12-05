using api.Mappings;
using api.Requests.Transaction;
using api.Responses.Transaction;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Transactions.AutoAssign;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.Transaction;

[ApiController]
[Tags("Transaction")]
[Route("/transactions/auto-assign")]
public class AutoAssignTransactionsController(
  ILogger<AutoAssignTransactionsController> logger,
  AutoAssignTransactionsHandler handler
) : ControllerBase
{
  [HttpPost]
  public async Task<ActionResult<AutoAssignTransactionsResponse>> ExecuteAsync(
    [FromBody] AutoAssignTransactionsRequest request,
    CancellationToken cancellationToken
  )
  {
    try
    {
      var result = await handler.ExecuteAsync(
        TransactionRequestMapper.Map(request),
        cancellationToken
      );
      return StatusCode(200, TransactionResponseMapper.Map(result));
    }
    catch (PersonNotFoundException ex)
    {
      return StatusCode(404, new { Error = ex.Message });
    }
    catch (CategoryNotFoundException ex)
    {
      return StatusCode(404, new { Error = ex.Message });
    }
    catch (Exception ex)
    {
      logger.LogError(ex, "[AutoAssignTransactionsController]");
      return StatusCode(500, new { error = "Internal server error" });
    }
  }
}
