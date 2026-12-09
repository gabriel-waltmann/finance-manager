using api.Requests.Common;
using api.Requests.Investment;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Investments.Update;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.Investment;

[ApiController]
[Tags("Investment")]
[Route("/investment/{id}")]
public class UpdateInvestmentController(
    ILogger<UpdateInvestmentController> logger,
    UpdateInvestmentHandler handler
) : ControllerBase
{
    private readonly ILogger<UpdateInvestmentController> _logger = logger;
    private readonly UpdateInvestmentHandler _handler = handler;

    [HttpPut]
    public async Task<ActionResult> ExecuteAsync(
        [FromRoute] RouteIdRequest route,
        [FromBody] UpdateInvestmentRequest request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            await _handler.ExecuteAsync(
                new UpdateInvestmentCommand(
                    route.Id,
                    request.Type!.Value,
                    request.Name,
                    request.Ticker,
                    request.Institution,
                    request.MaturityDate,
                    request.LiquidityDays
                ),
                cancellationToken
            );

            return StatusCode(200);
        }
        catch (InvestmentNotFoundException ex)
        {
            return StatusCode(404, new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[UpdateInvestmentController]");

            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}
