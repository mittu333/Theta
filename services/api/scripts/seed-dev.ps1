param(
    [int]$Count = 10000,
    [switch]$Reset
)

$env:ASPNETCORE_ENVIRONMENT = "Development"
$projectPath = Join-Path $PSScriptRoot "..\\Theta.API"
$resetArg = if ($Reset) { "--seed-reset" } else { "" }
dotnet run --project $projectPath -- --seed $Count $resetArg
