using api.Requests.Common;
using api.Requests.TransactionCategory;
using api.Responses.TransactionCategory;
using api.Responses.Transaction;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.TransactionCategories.Set;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.TransactionCategory;

[ApiController]
[Tags("TransactionCategory")]
[Route("/transaction/{id}/categories")]
public class SetTransactionCategoriesController(
  ILogger<SetTransactionCategoriesController> logger,
  SetTransactionCategoriesHandler handler
) : ControllerBase
{
  [HttpPut]
  public async Task<ActionResult<SetTransactionCategoriesResponse>> ExecuteAsync(
    [FromRoute] RouteIdRequest route,
    [FromBody] SetTransactionCategoriesRequest request,
    CancellationToken cancellationToken
  )
  {
    try
    {
      var result = await handler.ExecuteAsync(
        new SetTransactionCategoriesCommand(route.Id, request.CategoryIds),
        cancellationToken
      );
      return StatusCode(200, TransactionResponseMapper.Map(result));
    }
    catch (TransactionNotFoundException ex)
    {
      return StatusCode(404, new { Error = ex.Message });
    }
    catch (CategoryNotFoundException ex)
    {
      return StatusCode(404, new { Error = ex.Message });
    }
    catch (TransactionCategoryAlreadyExistsException ex)
    {
      return StatusCode(409, new { Error = ex.Message });
    }
    catch (Exception ex)
    {
      logger.LogError(ex, "[SetTransactionCategoriesController]");
      return StatusCode(500, new { error = "Internal server error" });
    }
  }
}
