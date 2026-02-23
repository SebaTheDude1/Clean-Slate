# Clean Slate Framework - PowerShell Launch Script
# This script provides better error handling and diagnostics

Write-Host "╔══════════════════════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║              Clean Slate Framework - Launch                  ║" -ForegroundColor Cyan
Write-Host "║              ============================                    ║" -ForegroundColor Cyan
Write-Host "║                                                              ║" -ForegroundColor Cyan
Write-Host "║  This script will launch the CleanSlate application.         ║" -ForegroundColor Cyan
Write-Host "║                                                              ║" -ForegroundColor Cyan
Write-Host "╚══════════════════════════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""

# Check if we're in the right directory
if (-not (Test-Path "CleanSlate.sln")) {
    Write-Host "ERROR: CleanSlate.sln not found!" -ForegroundColor Red
    Write-Host "Please run this script from the CleanSlate-Framework directory." -ForegroundColor Red
    Write-Host "Current directory: $PWD" -ForegroundColor Red
    Write-Host ""
    Write-Host "Press any key to exit..."
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
    exit 1
}

Write-Host "✓ Framework files found" -ForegroundColor Green
Write-Host ""

# Check for .NET SDK
Write-Host "Checking for .NET 8.0 SDK..."
$dotnetVersion = & dotnet --version 2>$null
if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ .NET SDK found" -ForegroundColor Green
    Write-Host "  Version: $dotnetVersion" -ForegroundColor Green
} else {
    Write-Host "✗ .NET SDK not found" -ForegroundColor Red
    Write-Host ""
    Write-Host "Please install .NET 8.0 SDK from: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Press any key to exit..."
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
    exit 1
}

Write-Host ""
Write-Host "╔══════════════════════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║                    BUILDING FRAMEWORK                        ║" -ForegroundColor Cyan
Write-Host "║                    ================                          ║" -ForegroundColor Cyan
Write-Host "║                                                              ║" -ForegroundColor Cyan
Write-Host "║  Building the CleanSlate Framework...                        ║" -ForegroundColor Cyan
Write-Host "║                                                              ║" -ForegroundColor Cyan
Write-Host "╚══════════════════════════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""

# Build the solution
Write-Host "Building CleanSlate.sln..."
$buildResult = & dotnet build CleanSlate.sln --configuration Release --verbosity minimal
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ Build failed!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Please check the build errors above and fix any issues." -ForegroundColor Red
    Write-Host ""
    Write-Host "Press any key to exit..."
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
    exit 1
}

Write-Host "✓ Build successful!" -ForegroundColor Green
Write-Host ""

Write-Host "╔══════════════════════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║                    LAUNCHING APPLICATION                     ║" -ForegroundColor Cyan
Write-Host "║                    ====================                      ║" -ForegroundColor Cyan
Write-Host "║                                                              ║" -ForegroundColor Cyan
Write-Host "║  Starting Clean Slate Framework...                           ║" -ForegroundColor Cyan
Write-Host "║                                                              ║" -ForegroundColor Cyan
Write-Host "║  The application will open in a new window.                  ║" -ForegroundColor Cyan
Write-Host "║  Close the window to stop the framework.                     ║" -ForegroundColor Cyan
Write-Host "║                                                              ║" -ForegroundColor Cyan
Write-Host "╚══════════════════════════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""

Write-Host "Press any key to start the Clean Slate Framework..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
Write-Host ""

# Launch the application
Set-Location "src\CleanSlate.UI"
Write-Host "Launching application from: $PWD"
Write-Host ""

try {
    & dotnet run --configuration Release
    $exitCode = $LASTEXITCODE
    Write-Host ""
    Write-Host "Application exited with code: $exitCode" -ForegroundColor Yellow
} catch {
    Write-Host "Error launching application: $_" -ForegroundColor Red
    $exitCode = 1
}

Write-Host ""
Write-Host "╔══════════════════════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║                    FRAMEWORK STOPPED                         ║" -ForegroundColor Cyan
Write-Host "║                    ===============                           ║" -ForegroundColor Cyan
Write-Host "║                                                              ║" -ForegroundColor Cyan
Write-Host "║  The Clean Slate Framework has been stopped.                 ║" -ForegroundColor Cyan
Write-Host "║                                                              ║" -ForegroundColor Cyan
Write-Host "║  To run it again, you can:                                   ║" -ForegroundColor Cyan
Write-Host "║  1. Use this script: .\launch_app.ps1                        ║" -ForegroundColor Cyan
Write-Host "║  2. Or run: dotnet run --project src\CleanSlate.UI           ║" -ForegroundColor Cyan
Write-Host "║                                                              ║" -ForegroundColor Cyan
Write-Host "║  Thank you for using Clean Slate Framework!                  ║" -ForegroundColor Cyan
Write-Host "║                                                              ║" -ForegroundColor Cyan
Write-Host "╚══════════════════════════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""

Write-Host "Press any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")