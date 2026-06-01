Write-Host "Updating database..." -ForegroundColor Green

Set-Location "DisabilityServices.Infrastructure"

dotnet ef database update --project ../DisabilityServices.Infrastructure --startup-project ../DisabilityServices.API

if ($LASTEXITCODE -eq 0) {
    Write-Host "Database updated successfully!" -ForegroundColor Green
} else {
    Write-Host "Database update failed!" -ForegroundColor Red
}
