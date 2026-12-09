using api.Requests.Investment;
using FluentValidation;

namespace api.Validators.Investment;

public class ImportStatementRequestValidator : AbstractValidator<ImportStatementRequest>
{
  public ImportStatementRequestValidator(TimeProvider timeProvider)
  {
    RuleFor(request => request.FileId)
      .NotEqual(Guid.Empty)
      .WithMessage("FileId must be a non-empty GUID.");

    RuleFor(request => request.Date)
      .NotNull()
      .Must(date => date!.Value.Date <= timeProvider.GetUtcNow().UtcDateTime.Date)
      .WithMessage("Date must not be in the future.")
      .When(request => request.Date is not null, ApplyConditionTo.CurrentValidator);

    RuleFor(request => request.Rows)
      .NotEmpty();

    RuleForEach(request => request.Rows)
      .NotNull()
      .SetValidator(new ImportStatementRowRequestValidator());
  }
}
