$ErrorActionPreference = "Stop"

$catalogPath = Join-Path $PSScriptRoot "..\MW4Trainer\Data\ArsenalCatalog.json"
if (-not (Test-Path -LiteralPath $catalogPath -PathType Leaf)) {
    throw "Arsenal catalogue not found: $catalogPath"
}

try {
    $catalog = Get-Content -LiteralPath $catalogPath -Raw | ConvertFrom-Json
} catch {
    throw "ArsenalCatalog.json is not valid JSON: $($_.Exception.Message)"
}

if ([string]::IsNullOrWhiteSpace([string]$catalog.game)) {
    throw "Catalogue is missing the game field."
}
if ([string]::IsNullOrWhiteSpace([string]$catalog.executable)) {
    throw "Catalogue is missing the executable field."
}
if (-not ($catalog.weapons -is [array]) -or $catalog.weapons.Count -eq 0) {
    throw "Catalogue must contain a non-empty weapons array."
}
if (-not ($catalog.attachmentTypes -is [array]) -or $catalog.attachmentTypes.Count -eq 0) {
    throw "Catalogue must contain a non-empty attachmentTypes array."
}

$ids = @{}
$names = @{}
foreach ($weapon in $catalog.weapons) {
    foreach ($field in @("id", "name", "category")) {
        if ([string]::IsNullOrWhiteSpace([string]$weapon.$field)) {
            throw "Weapon entry is missing required field '$field'."
        }
    }

    $id = [string]$weapon.id
    $name = [string]$weapon.name
    if ($ids.ContainsKey($id)) { throw "Duplicate weapon id: $id" }
    if ($names.ContainsKey($name)) { throw "Duplicate weapon name: $name" }
    $ids[$id] = $true
    $names[$name] = $true
}

$slotNames = @{}
foreach ($slot in $catalog.attachmentTypes) {
    if ([string]::IsNullOrWhiteSpace([string]$slot)) {
        throw "Attachment slot names cannot be empty."
    }
    if ($slotNames.ContainsKey([string]$slot)) {
        throw "Duplicate attachment slot: $slot"
    }
    $slotNames[[string]$slot] = $true
}

Write-Host "Catalogue validation passed: $($catalog.weapons.Count) weapons, $($catalog.attachmentTypes.Count) attachment slot types."
Write-Host "Note: validation checks data structure only; it does not verify campaign availability or in-game asset identifiers."
