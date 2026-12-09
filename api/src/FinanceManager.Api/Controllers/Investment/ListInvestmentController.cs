using api.Responses.Investment;
using FinanceManager.Application.Investments.List;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.Investment;

[ApiController]
[Tags("Investment")]
[Route("/investments")]
public class ListInvestmentController(
    ILogger<ListInvestmentController> logger,
    ListInvestmentsHandler handler
) : ControllerBase
{
    private readonly ILogger<ListInvestmentController> _logger = logger;
    private readonly ListInvestmentsHandler _handler = handler;

    [HttpGet]
    public async Task<ActionResult<ListInvestmentResponse>> ExecuteAsync(
        CancellationToken cancellationToken
    )
    {
        try
        {
            var result = await _handler.ExecuteAsync(cancellationToken);
            return StatusCode(200, InvestmentResponseMapper.Map(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[ListInvestmentController]");

            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}
