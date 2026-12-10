using api.Services.Dashboard;
using api.Services.File;
using api.Services.FileProcessing;
using api.Services.Job;
using api.Services.Person;
using api.Services.TransactionImport;
using api.Services.Category;
using api.Settings;
using api.Normalization;
using api.Validators;
using api.Validators.Common;
using FinanceManager.Application.Investments.Create;
using FinanceManager.Application.Investments.Delete;
using FinanceManager.Application.Investments.ImportStatement;
using FinanceManager.Application.Investments.List;
using FinanceManager.Application.Investments.PreviewStatement;
using FinanceManager.Application.Investments.RecordPosition;
using FinanceManager.Application.Investments.Update;
using FinanceManager.Application.TransactionCategories.Set;
using FinanceManager.Application.TransactionPersons.Create;
using FinanceManager.Application.TransactionPersons.Delete;
using FinanceManager.Application.TransactionPersons.Get;
using FinanceManager.Application.TransactionPersons.List;
using FinanceManager.Application.TransactionPersons.Update;
using FinanceManager.Application.Transactions.AutoAssign;
using FinanceManager.Application.Transactions.Create;
using FinanceManager.Application.Transactions.Delete;
using FinanceManager.Application.Transactions.Get;
using FinanceManager.Application.Transactions.List;
using FinanceManager.Application.Transactions.Update;
using FinanceManager.Infrastructure.DependencyInjection;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

// TODO: create .Use<Service> file
// Redis
var redisSettingsSection = builder.Configuration.GetSection("Redis");
var redisSettings = redisSettingsSection.Get<RedisSettings>()
  ?? throw new InvalidOperationException("Redis settings not found.");
builder.Services.Configure<RedisSettings>(redisSettingsSection);
builder.Services.AddSingleton<IConnectionMultiplexer>(
  ConnectionMultiplexer.Connect($"{redisSettings.Host}:{redisSettings.Port}")
);

// RabbitMQ
var rabbitMqSettingsSection = builder.Configuration.GetSection("RabbitMq");
_ = rabbitMqSettingsSection.Get<RabbitMqSettings>()
  ?? throw new InvalidOperationException("RabbitMQ settings not found.");
builder.Services.Configure<RabbitMqSettings>(rabbitMqSettingsSection);
builder.Services.AddSingleton<RabbitMqConnection>();

// Services
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<PersonService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<FileService>();
builder.Services.AddScoped<FileProcessingService>();
builder.Services.AddScoped<TransactionImportService>();
builder.Services.AddSingleton<TransactionImportEventBroadcaster>();
builder.Services.AddScoped<JobService>();
builder.Services.AddHostedService<TransactionImportJob>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<CreateTransactionHandler>();
builder.Services.AddScoped<GetTransactionHandler>();
builder.Services.AddScoped<ListTransactionsHandler>();
builder.Services.AddScoped<UpdateTransactionHandler>();
builder.Services.AddScoped<DeleteTransactionHandler>();
builder.Services.AddScoped<AutoAssignTransactionsHandler>();
builder.Services.AddScoped<CreateTransactionPersonHandler>();
builder.Services.AddScoped<GetTransactionPersonHandler>();
builder.Services.AddScoped<ListTransactionPersonsHandler>();
builder.Services.AddScoped<UpdateTransactionPersonHandler>();
builder.Services.AddScoped<DeleteTransactionPersonHandler>();
builder.Services.AddScoped<SetTransactionCategoriesHandler>();
builder.Services.AddScoped<ListInvestmentsHandler>();
builder.Services.AddScoped<CreateInvestmentHandler>();
builder.Services.AddScoped<UpdateInvestmentHandler>();
builder.Services.AddScoped<DeleteInvestmentHandler>();
builder.Services.AddScoped<RecordInvestmentPositionHandler>();
builder.Services.AddScoped<PreviewStatementHandler>();
builder.Services.AddScoped<ImportStatementHandler>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o => o.CustomSchemaIds(type => type.ToString()));
builder.Services.AddValidatorsFromAssemblyContaining<ValidatorAssemblyMarker>();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = ValidationProblemDetailsFactory.Create;
});
builder.Services.AddControllers().AddRequestNormalization();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

await app.RunAsync();
