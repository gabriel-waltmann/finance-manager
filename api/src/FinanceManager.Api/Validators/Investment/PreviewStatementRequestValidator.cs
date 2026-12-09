using api.Normalization;
using api.Requests.Investment;
using api.Validators.Common;
using FluentValidation;

namespace api.Validators.Investment;

public class PreviewStatementRequestValidator : AbstractValidator<PreviewStatementRequest>
{
  private const long MaximumFileSize = 10 * 1024 * 1024;
  private const int MaximumFileNameLength = 255;

  public PreviewStatementRequestValidator()
  {
    RuleFor(request => request.File)
      .Cascade(CascadeMode.Stop)
      .NotNull()
      .Must(file => file.Length > 0)
      .WithMessage("File must not be empty.")
      .Must(file => file.Length <= MaximumFileSize)
      .WithMessage("File must not exceed 10 MB.")
      .Must(file => HasValidFileName(file.FileName))
      .WithMessage("File name must be between 1 and 255 characters and must not contain control characters.")
      .Must(file => Path.GetExtension(RequestTextNormalizer.NormalizeFileName(file.FileName))
        .Equals(".pdf", StringComparison.OrdinalIgnoreCase))
      .WithMessage("File must have a .pdf extension.");
  }

  private static bool HasValidFileName(string fileName)
  {
    var normalizedInput = RequestTextNormalizer.NormalizeRequired(fileName);

    if (!RequestTextValidationExtensions.IsSafeSingleLine(normalizedInput))
    {
      return false;
    }

    var basename = RequestTextNormalizer.NormalizeFileName(normalizedInput);
    return basename.Length is > 0 and <= MaximumFileNameLength;
  }
}
