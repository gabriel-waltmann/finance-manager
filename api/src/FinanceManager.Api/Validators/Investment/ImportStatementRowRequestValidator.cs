using api.Requests.Investment;
using FluentValidation;

namespace api.Validators.Investment;

public class ImportStatementRowRequestValidator : AbstractValidator<ImportStatementRowRequest>
{
  public ImportStatementRowRequestValidator()
  {
    InvestmentFieldRules.Apply(
      this,
      request => request.Type,
      request => request.Name,
      request => request.Ticker,
      request => request.Institution,
      request => request.LiquidityDays
    );

    RuleFor(request => request.MatchedInvestmentId)
      .NotEqual(Guid.Empty)
      .When(request => request.MatchedInvestmentId is not null)
      .WithMessage("MatchedInvestmentId must be a non-empty GUID.");

    RuleFor(request => request.Position)
      .NotNull()
      .SetValidator(new PositionValuesRequestValidator());
  }
}
