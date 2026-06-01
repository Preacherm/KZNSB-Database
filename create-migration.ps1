param(
    [Parameter(Mandatory=$true)]
    [string]$MigrationName
)

Write-Host "Creating migration: $MigrationName" -ForegroundColor Green

Set-Location "DisabilityServices.Infrastructure"

dotnet ef migrations add $MigrationName --project ../DisabilityServices.Infrastructure --startup-project ../DisabilityServices.API

Write-Host "Migration created successfully!" -ForegroundColor Green
Write-Host "To apply the migration, run: dotnet ef database update --project ../DisabilityServices.Infrastructure --startup-project ../DisabilityServices.API" -ForegroundColor Yellow
