# Create migrations
```bash
# Create migration
dotnet ef migrations add MigrationName --project api/src/FinanceManager.Infrastructure/FinanceManager.Infrastructure.csproj --startup-project api/src/FinanceManager.Api/FinanceManager.Api.csproj

# Apply migrations - development
dotnet ef database update --project api/src/FinanceManager.Infrastructure/FinanceManager.Infrastructure.csproj --startup-project api/src/FinanceManager.Api/FinanceManager.Api.csproj

# Apply migrations - production 
dotnet ef migrations script --idempotent -o migrations.sql --project api/src/FinanceManager.Infrastructure/FinanceManager.Infrastructure.csproj --startup-project api/src/FinanceManager.Api/FinanceManager.Api.csproj

# Verify a refactor did not change the database model
dotnet ef migrations has-pending-model-changes --project api/src/FinanceManager.Infrastructure/FinanceManager.Infrastructure.csproj --startup-project api/src/FinanceManager.Api/FinanceManager.Api.csproj
```
