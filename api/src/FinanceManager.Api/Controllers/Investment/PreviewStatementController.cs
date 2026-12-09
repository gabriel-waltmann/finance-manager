using api.Normalization;
using api.Requests.Investment;
using api.Responses.Investment;
using FinanceManager.Application.Common.Exceptions;
using FinanceManager.Application.Investments.PreviewStatement;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.Investment;

[ApiController]
[Tags("Investment")]
[Route("/investments/statement/preview")]
public class PreviewStatementController(
    ILogger<PreviewStatementController> logger,
    PreviewStatementHandler handler
) : ControllerBase
{
    private readonly ILogger<PreviewStatementController> _logger = logger;
    private readonly PreviewStatementHandler _handler = handler;

    [HttpPost]
    public async Task<ActionResult<StatementPreviewResponse>> ExecuteAsync(
        [FromForm] PreviewStatementRequest request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            await using var stream = request.File.OpenReadStream();
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream, cancellationToken);

            var result = await _handler.ExecuteAsync(
                new PreviewStatementCommand(
                    RequestTextNormalizer.NormalizeFileName(request.File.FileName),
                    memoryStream.ToArray()
                ),
                cancellationToken
            );

            return StatusCode(200, InvestmentResponseMapper.Map(result));
        }
        catch (StatementNotRecognizedException ex)
        {
            // The statement's text holds personal data: log nothing from it.
            return StatusCode(422, new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[PreviewStatementController]");

            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}
