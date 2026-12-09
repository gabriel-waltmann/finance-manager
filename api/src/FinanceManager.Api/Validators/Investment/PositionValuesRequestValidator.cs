using api.Requests.Investment;
using FluentValidation;

namespace api.Validators.Investment;

public class PositionValuesRequestValidator : AbstractValidator<PositionValuesRequest>
{
  public PositionValuesRequestValidator()
  {
    RuleFor(request => request.GrossBalance).GreaterThanOrEqualTo(0);
    RuleFor(request => request.IncomeTax).GreaterThanOrEqualTo(0);
    RuleFor(request => request.Iof).GreaterThanOrEqualTo(0);
    RuleFor(request => request.Fees).GreaterThanOrEqualTo(0);
    RuleFor(request => request.Quantity)
      .GreaterThanOrEqualTo(0)
      .When(request => request.Quantity is not null);
    RuleFor(request => request.InvestedAmount)
      .GreaterThanOrEqualTo(0)
      .When(request => request.InvestedAmount is not null);
  }
}
