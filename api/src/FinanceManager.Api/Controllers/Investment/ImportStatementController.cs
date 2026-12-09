using api.Requests.Investment;
using api.Responses.Investment;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Investments.ImportStatement;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.Investment;

[ApiController]
[Tags("Investment")]
[Route("/investments/statement")]
public class ImportStatementController(
    ILogger<ImportStatementController> logger,
    ImportStatementHandler handler
) : ControllerBase
{
    private readonly ILogger<ImportStatementController> _logger = logger;
    private readonly ImportStatementHandler _handler = handler;

    [HttpPost]
    public async Task<ActionResult> ExecuteAsync(
        [FromBody] ImportStatementRequest request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            await _handler.ExecuteAsync(InvestmentResponseMapper.ToCommand(request), cancellationToken);

            return StatusCode(200);
        }
        catch (InvestmentNotFoundException ex)
        {
            return StatusCode(404, new { error = ex.Message });
        }
        catch (StatementFileNotFoundException ex)
        {
            return StatusCode(404, new { error = ex.Message });
        }
        catch (DuplicateStatementRowException ex)
        {
            return StatusCode(422, new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[ImportStatementController]");

            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}
