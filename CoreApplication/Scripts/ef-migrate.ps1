param(
    [Parameter(Mandatory = $true)]
    [string]$MigrationName
)

$root = Split-Path $PSScriptRoot -Parent   

$project = Join-Path $root "EC.Persistance\EC.Persistance.csproj"
$startup = Join-Path $root "EC.Api\EC.Api\EC.Api.csproj"
$context = "EcDbContext"

dotnet ef migrations add $MigrationName `
  --project $project `
  --startup-project $startup `
  --context $context `
  --output-dir Migrations

dotnet ef database update `
  --project $project `
  --startup-project $startup `
  --context $context