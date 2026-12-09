using api.Exceptions.Database;
using api.Helpers.Database;
using api.Models.Database;
using api.Settings;
using FinanceManager.Application.Abstractions.Persistence;
using FinanceManager.Application.Abstractions.Statements;
using FinanceManager.Infrastructure.Persistence.Files;
using FinanceManager.Infrastructure.Persistence.Investments;
using FinanceManager.Infrastructure.Persistence.Transactions;
using FinanceManager.Infrastructure.Statements;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FinanceManager.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
  public static IServiceCollection AddInfrastructure(
    this IServiceCollection services,
    IConfiguration configuration
  )
  {
    var databaseSettingsSection = configuration.GetSection("Database");
    var databaseSettings = databaseSettingsSection.Get<DatabaseSettings>()
      ?? throw new NotFoundSettingsDatabaseException();
    var databaseUrl = BuildDatabaseHelper.BuildUrlString(databaseSettings);

    services.Configure<DatabaseSettings>(databaseSettingsSection);
    services.AddDbContext<DatabaseContext>(options => options.UseNpgsql(databaseUrl));
    services.AddScoped<ITransactionRepository, TransactionRepository>();
    services.AddScoped<ITransactionReadRepository, TransactionReadRepository>();
    services.AddScoped<ITransactionAssignmentRepository, TransactionAssignmentRepository>();
    services.AddScoped<IReferenceDataReader, ReferenceDataReader>();
    services.AddScoped<IInvestmentRepository, InvestmentRepository>();
    services.AddScoped<IInvestmentReadRepository, InvestmentReadRepository>();
    services.AddScoped<IFileStore, FileStore>();
    services.AddScoped<IUnitOfWork, EfUnitOfWork>();
    services.AddSingleton<IStatementParser, NubankCustodyStatementParser>();

    AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
    return services;
  }
}
