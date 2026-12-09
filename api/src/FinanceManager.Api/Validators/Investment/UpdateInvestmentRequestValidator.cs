using api.Requests.Investment;
using FluentValidation;

namespace api.Validators.Investment;

public class UpdateInvestmentRequestValidator : AbstractValidator<UpdateInvestmentRequest>
{
  public UpdateInvestmentRequestValidator()
  {
    InvestmentFieldRules.Apply(
      this,
      request => request.Type,
      request => request.Name,
      request => request.Ticker,
      request => request.Institution,
      request => request.LiquidityDays
    );
  }
}
