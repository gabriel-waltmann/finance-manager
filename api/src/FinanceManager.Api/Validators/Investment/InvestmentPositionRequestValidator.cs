using api.Requests.Investment;
using FluentValidation;

namespace api.Validators.Investment;

public class InvestmentPositionRequestValidator : AbstractValidator<InvestmentPositionRequest>
{
  public InvestmentPositionRequestValidator(TimeProvider timeProvider)
  {
    Include(new PositionValuesRequestValidator());

    RuleFor(request => request.Date)
      .NotNull()
      .Must(date => date!.Value.Date <= timeProvider.GetUtcNow().UtcDateTime.Date)
      .WithMessage("Date must not be in the future.")
      .When(request => request.Date is not null, ApplyConditionTo.CurrentValidator);
  }
}
