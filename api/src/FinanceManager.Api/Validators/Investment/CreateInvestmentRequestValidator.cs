using api.Requests.Investment;
using FluentValidation;

namespace api.Validators.Investment;

public class CreateInvestmentRequestValidator : AbstractValidator<CreateInvestmentRequest>
{
  public CreateInvestmentRequestValidator(TimeProvider timeProvider)
  {
    InvestmentFieldRules.Apply(
      this,
      request => request.Type,
      request => request.Name,
      request => request.Ticker,
      request => request.Institution,
      request => request.LiquidityDays
    );

    RuleFor(request => request.Position)
      .SetValidator(new InvestmentPositionRequestValidator(timeProvider)!)
      .When(request => request.Position is not null);
  }
}
