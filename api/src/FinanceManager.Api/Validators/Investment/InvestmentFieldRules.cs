using api.Validators.Common;
using FinanceManager.Domain.Investments;
using FluentValidation;

namespace api.Validators.Investment;

// Shared rules for the investment fields that create, update, and import rows all carry.
internal static class InvestmentFieldRules
{
  public static void Apply<T>(
    AbstractValidator<T> validator,
    System.Linq.Expressions.Expression<Func<T, InvestmentType?>> type,
    System.Linq.Expressions.Expression<Func<T, string>> name,
    System.Linq.Expressions.Expression<Func<T, string?>> ticker,
    System.Linq.Expressions.Expression<Func<T, string>> institution,
    System.Linq.Expressions.Expression<Func<T, int>> liquidityDays
  )
  {
    validator.RuleFor(type).NotNull().IsInEnum();
    validator.RuleFor(name).NotEmpty().MaximumLength(120).SafeSingleLineText();
    validator.RuleFor(ticker).MaximumLength(12).SafeOptionalSingleLineText();
    validator.RuleFor(institution).NotEmpty().MaximumLength(120).SafeSingleLineText();
    validator.RuleFor(liquidityDays).InclusiveBetween(0, 365);
  }
}
