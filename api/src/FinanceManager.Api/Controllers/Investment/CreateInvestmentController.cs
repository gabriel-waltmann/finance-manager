using api.Requests.Investment;
using api.Responses.Investment;
using FinanceManager.Application.Investments.Contracts;
using FinanceManager.Application.Investments.Create;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.Investment;

[ApiController]
[Tags("Investment")]
[Route("/investment")]
public class CreateInvestmentController(
    ILogger<CreateInvestmentController> logger,
    CreateInvestmentHandler handler
) : ControllerBase
{
    private readonly ILogger<CreateInvestmentController> _logger = logger;
    private readonly CreateInvestmentHandler _handler = handler;

    [HttpPost]
    public async Task<ActionResult<WalletItemResponse>> ExecuteAsync(
        [FromBody] CreateInvestmentRequest request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var position = request.Position is null
                ? null
                : new PositionEntry(
                    request.Position.Date!.Value,
                    InvestmentResponseMapper.ToValues(request.Position)
                );
            var result = await _handler.ExecuteAsync(
                new CreateInvestmentCommand(
                    request.Type!.Value,
                    request.Name,
                    request.Ticker,
                    request.Institution,
                    request.MaturityDate,
                    request.LiquidityDays,
                    position
                ),
                cancellationToken
            );

            return StatusCode(201, InvestmentResponseMapper.Map(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[CreateInvestmentController]");

            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}
