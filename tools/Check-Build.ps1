param(
    [Parameter(Mandatory = $false)]
    [string]$GameExe = "C:\Games\Call of Duty Modern Warfare 4\sp26\sp26-cod.exe"
)

$ErrorActionPreference = "Stop"
$SupportedToolkitHash = "b658c6b3096841240a12ccd820f65a6517fe3be63b5489ed9ee55628d4eb3475"
$ObservedHash = "69BCA6D6E9DD874D0E9B194A300F1DDF9FFC264B1081F78E0E4E7D7FF4C0408E"

if (-not (Test-Path -LiteralPath $GameExe -PathType Leaf)) {
    Write-Error "Executable not found: $GameExe"
    exit 2
}

$actual = (Get-FileHash -LiteralPath $GameExe -Algorithm SHA256).Hash.ToLowerInvariant()
Write-Host ""
Write-Host "MW4 executable fingerprint" -ForegroundColor Cyan
Write-Host "Path:     $GameExe"
Write-Host "SHA-256:  $actual"
Write-Host ""

if ($actual -eq $SupportedToolkitHash) {
    Write-Host "Fingerprint matches the public Campaign Toolkit supported hash." -ForegroundColor Green
    exit 0
}

if ($actual -eq $ObservedHash.ToLowerInvariant()) {
    Write-Host "This is the previously observed build. Public Toolkit reports Game build mismatch for this hash." -ForegroundColor Yellow
} else {
    Write-Host "This fingerprint differs from the public Toolkit supported build." -ForegroundColor Yellow
}

Write-Host "No game modifications were made. Do not reuse offsets or hooks from another build."
exit 1
