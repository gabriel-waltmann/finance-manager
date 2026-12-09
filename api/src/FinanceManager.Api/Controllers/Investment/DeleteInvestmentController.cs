using api.Requests.Common;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Investments.Delete;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.Investment;

[ApiController]
[Tags("Investment")]
[Route("/investment/{id}")]
public class DeleteInvestmentController(
    ILogger<DeleteInvestmentController> logger,
    DeleteInvestmentHandler handler
) : ControllerBase
{
    private readonly ILogger<DeleteInvestmentController> _logger = logger;
    private readonly DeleteInvestmentHandler _handler = handler;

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
        catch (InvestmentNotFoundException)
        {
            return StatusCode(200);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[DeleteInvestmentController]");

            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}
