using api.Requests.Common;
using api.Requests.Investment;
using api.Responses.Investment;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Investments.Contracts;
using FinanceManager.Application.Investments.RecordPosition;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.Investment;

[ApiController]
[Tags("Investment")]
[Route("/investment/{id}/position")]
public class RecordInvestmentPositionController(
    ILogger<RecordInvestmentPositionController> logger,
    RecordInvestmentPositionHandler handler
) : ControllerBase
{
    private readonly ILogger<RecordInvestmentPositionController> _logger = logger;
    private readonly RecordInvestmentPositionHandler _handler = handler;

    [HttpPost]
    public async Task<ActionResult<InvestmentPositionResponse>> ExecuteAsync(
        [FromRoute] RouteIdRequest route,
        [FromBody] InvestmentPositionRequest request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var result = await _handler.ExecuteAsync(
                new RecordInvestmentPositionCommand(
                    route.Id,
                    new PositionEntry(request.Date!.Value, InvestmentResponseMapper.ToValues(request))
                ),
                cancellationToken
            );

            return StatusCode(200, InvestmentResponseMapper.Map(result));
        }
        catch (InvestmentNotFoundException ex)
        {
            return StatusCode(404, new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[RecordInvestmentPositionController]");

            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}
