[CmdletBinding()]
param(
    [string]$Profile,
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",
    [switch]$Test,
    [switch]$NoOptions,
    [switch]$Deploy
)
$ErrorActionPreference = "Stop"
$solution = Join-Path $PSScriptRoot "InventoryEditor.sln"
$project = Join-Path $PSScriptRoot "src\InventoryEditor\InventoryEditor.csproj"
$properties = @()
if ($NoOptions) { $properties += "-p:EnableOptions=false" }

dotnet build $solution -c $Configuration @properties
if ($LASTEXITCODE) { exit $LASTEXITCODE }
if ($Test) {
    dotnet test $solution -c $Configuration --no-build @properties
    if ($LASTEXITCODE) { exit $LASTEXITCODE }
}
if ($Deploy) {
    if ($Profile) { $properties += "-p:Profile=$((Resolve-Path -LiteralPath $Profile).Path)" }
    $bep = dotnet msbuild $project -nologo -getProperty:BepInExDir @properties
    if ($LASTEXITCODE) { exit $LASTEXITCODE }
    $plugins = Join-Path $bep "plugins"
    $existing = @(Get-ChildItem -LiteralPath $plugins -Recurse -File | Where-Object { $_.Name -eq "InventoryEditor.dll" })
    if ($existing.Count -gt 1) { throw "Multiple copies of InventoryEditor.dll found in $plugins" }
    $destination = if ($existing.Count) { $existing[0].FullName } else {
        $folder = Join-Path $plugins "InventoryEditor"
        New-Item -ItemType Directory -Path $folder -Force | Out-Null
        Join-Path $folder "InventoryEditor.dll"
    }
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot "bin\InventoryEditor.dll") -Destination $destination -Force
    Write-Host "Deployed $destination"
}
