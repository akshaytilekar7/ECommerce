param(
    [string]$MigrationName = ""
)

$root = Split-Path $PSScriptRoot -Parent   # ...\EC.Api
$project = Join-Path $root "EC.Persistance\EC.Persistance.csproj"
$startup = Join-Path $root "EC.Api\EC.Api\EC.Api.csproj"
$context = "EcDbContext"

if ([string]::IsNullOrWhiteSpace($MigrationName)) {
    dotnet ef database update `
      --project $project `
      --startup-project $startup `
      --context $context
}
else {
    dotnet ef database update $MigrationName `
      --project $project `
      --startup-project $startup `
      --context $context
}