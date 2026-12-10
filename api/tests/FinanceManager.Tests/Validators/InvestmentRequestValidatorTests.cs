using api.Requests.Investment;
using api.Validators.Investment;
using FinanceManager.Domain.Investments;
using FinanceManager.Tests.Application.Fakes;
using FluentValidation.TestHelper;
using Microsoft.AspNetCore.Http;

namespace api.Tests.Validators;

public class InvestmentRequestValidatorTests
{
  private static readonly FixedTimeProvider Clock =
    new(new DateTimeOffset(2026, 12, 9, 12, 0, 0, TimeSpan.Zero));

  private static CreateInvestmentRequest SpecExample() => new()
  {
    Type = InvestmentType.Fii,
    Name = "Example Real Estate Fund",
    Ticker = "ABCD11",
    Institution = "Nubank",
    MaturityDate = null,
    LiquidityDays = 2,
    Position = new InvestmentPositionRequest
    {
      Date = new DateTime(2026, 12, 8),
      Quantity = 10m,
      InvestedAmount = null,
      GrossBalance = 95.40m,
      IncomeTax = 0m,
      Iof = 0m,
      Fees = 0m
    }
  };

  private static TestValidationResult<CreateInvestmentRequest> Validate(CreateInvestmentRequest request) =>
    new CreateInvestmentRequestValidator(Clock).TestValidate(request);

  [Fact]
  public void Create_accepts_the_spec_example()
  {
    Validate(SpecExample()).ShouldNotHaveAnyValidationErrors();
  }

  [Fact]
  public void Create_accepts_a_crypto_holding_with_eight_decimal_quantity()
  {
    var request = SpecExample();
    request.Type = InvestmentType.Crypto;
    request.Name = "Bitcoin";
    request.Ticker = "BTC";
    request.Institution = "Mercado Bitcoin";
    request.LiquidityDays = 0;
    request.Position!.Quantity = 0.00557591m;
    request.Position.GrossBalance = 1533.48m;

    Validate(request).ShouldNotHaveAnyValidationErrors();
  }

  [Fact]
  public void Create_rejects_negative_amounts()
  {
    var gross = SpecExample();
    gross.Position!.GrossBalance = -0.01m;
    var quantity = SpecExample();
    quantity.Position!.Quantity = -1m;

    Validate(gross).ShouldHaveValidationErrorFor("Position.GrossBalance");
    Validate(quantity).ShouldHaveValidationErrorFor("Position.Quantity");
  }

  [Fact]
  public void Create_rejects_blank_name()
  {
    var request = SpecExample();
    request.Name = "";

    Validate(request).ShouldHaveValidationErrorFor(item => item.Name);
  }

  [Fact]
  public void Create_rejects_long_ticker()
  {
    var request = SpecExample();
    request.Ticker = new string('A', 13);

    Validate(request).ShouldHaveValidationErrorFor(item => item.Ticker);
  }

  [Fact]
  public void Create_rejects_undefined_type()
  {
    var request = SpecExample();
    request.Type = (InvestmentType)99;

    Validate(request).ShouldHaveValidationErrorFor(item => item.Type);
  }

  [Fact]
  public void Create_rejects_future_balance_date()
  {
    var future = SpecExample();
    future.Position!.Date = new DateTime(2026, 12, 10);
    var today = SpecExample();
    today.Position!.Date = new DateTime(2026, 12, 9);

    Validate(future).ShouldHaveValidationErrorFor("Position.Date");
    Validate(today).ShouldNotHaveValidationErrorFor("Position.Date");
  }

  [Fact]
  public void Create_rejects_liquidity_outside_range()
  {
    var high = SpecExample();
    high.LiquidityDays = 366;
    var low = SpecExample();
    low.LiquidityDays = -1;

    Validate(high).ShouldHaveValidationErrorFor(item => item.LiquidityDays);
    Validate(low).ShouldHaveValidationErrorFor(item => item.LiquidityDays);
  }

  [Fact]
  public void Record_position_requires_a_date()
  {
    var request = new InvestmentPositionRequest { GrossBalance = 1m };

    new InvestmentPositionRequestValidator(Clock).TestValidate(request)
      .ShouldHaveValidationErrorFor(item => item.Date);
  }

  [Fact]
  public void Update_applies_the_same_field_rules()
  {
    var request = new UpdateInvestmentRequest
    {
      Type = null,
      Name = "Fund",
      Ticker = null,
      Institution = new string('x', 121),
      LiquidityDays = 0
    };

    var result = new UpdateInvestmentRequestValidator().TestValidate(request);

    result.ShouldHaveValidationErrorFor(item => item.Type);
    result.ShouldHaveValidationErrorFor(item => item.Institution);
  }

  [Fact]
  public void Preview_requires_a_pdf()
  {
    var validator = new PreviewStatementRequestValidator();

    validator.TestValidate(new PreviewStatementRequest { File = CreateFile([1], "statement.csv") })
      .ShouldHaveValidationErrorFor(item => item.File);
    validator.TestValidate(new PreviewStatementRequest { File = CreateFile([], "statement.pdf") })
      .ShouldHaveValidationErrorFor(item => item.File);
    validator.TestValidate(new PreviewStatementRequest { File = CreateFile([1], "statement.PDF") })
      .ShouldNotHaveAnyValidationErrors();
  }

  [Fact]
  public void Import_rejects_empty_rows_and_empty_file_id()
  {
    var result = new ImportStatementRequestValidator(Clock).TestValidate(new ImportStatementRequest
    {
      FileId = Guid.Empty,
      Date = new DateTime(2026, 12, 8),
      Rows = []
    });

    result.ShouldHaveValidationErrorFor(item => item.FileId);
    result.ShouldHaveValidationErrorFor(item => item.Rows);
  }

  [Fact]
  public void Import_validates_each_row_and_the_date()
  {
    var result = new ImportStatementRequestValidator(Clock).TestValidate(new ImportStatementRequest
    {
      FileId = Guid.NewGuid(),
      Date = new DateTime(2026, 12, 10),
      Rows =
      [
        new ImportStatementRowRequest
        {
          MatchedInvestmentId = Guid.Empty,
          Type = InvestmentType.Cdb,
          Name = "",
          Institution = "Nubank",
          LiquidityDays = 0,
          Position = new PositionValuesRequest { GrossBalance = -1m }
        }
      ]
    });

    result.ShouldHaveValidationErrorFor(item => item.Date);
    result.ShouldHaveValidationErrorFor("Rows[0].MatchedInvestmentId");
    result.ShouldHaveValidationErrorFor("Rows[0].Name");
    result.ShouldHaveValidationErrorFor("Rows[0].Position.GrossBalance");
  }

  private static FormFile CreateFile(byte[] data, string fileName) =>
    new(new MemoryStream(data), 0, data.Length, "File", fileName);
}
