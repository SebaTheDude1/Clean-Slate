@echo off
cd /d "%~dp0"
:: Clean Slate Framework - Complete Setup and Testing Script
:: This script will guide you through the complete setup process

echo.
echo ╔══════════════════════════════════════════════════════════════╗
echo ║              Clean Slate Framework Setup                     ║
echo ║              ============================                    ║
echo ║                                                              ║
echo ║  This script will help you set up and run the Clean Slate    ║
echo ║  Framework. Please follow the instructions carefully.        ║
echo ║                                                              ║
echo ╚══════════════════════════════════════════════════════════════╝
echo.

:: Check if we're in the right directory
if not exist "CleanSlate.sln" (
    echo ERROR: CleanSlate.sln not found!
    echo Please run this script from the CleanSlate-Framework directory.
    echo Current directory: %CD%
    echo.
    echo Press any key to exit...
    pause >nul
    exit /b 1
)

echo ✓ Framework files found
echo.

:: Check for .NET SDK
echo Checking for .NET 8.0 SDK...
dotnet --version >nul 2>&1
if %errorlevel% equ 0 (
    echo ✓ .NET SDK found
    for /f "tokens=*" %%i in ('dotnet --version') do set DOTNET_VERSION=%%i
    echo   Version: %DOTNET_VERSION%
) else (
    echo ✗ .NET SDK not found
    echo.
    echo ╔══════════════════════════════════════════════════════════════╗
    echo ║                    INSTALL .NET 8.0 SDK                      ║
    echo ║                    ====================                      ║
    echo ║                                                              ║
    echo ║  Please download and install .NET 8.0 SDK from:              ║
    echo ║  https://dotnet.microsoft.com/download/dotnet/8.0            ║
    echo ║                                                              ║
    echo ║  After installation, restart this command prompt and run     ║
    echo ║  this script again.                                          ║
    echo ║                                                              ║
    echo ╚══════════════════════════════════════════════════════════════╝
    echo.
    echo Press any key to open the download page...
    pause >nul
    start "" "https://dotnet.microsoft.com/download/dotnet/8.0"
    exit /b 1
)

echo.
echo ╔══════════════════════════════════════════════════════════════╗
echo ║                    BUILDING FRAMEWORK                        ║
echo ║                    ================                          ║
echo ║                                                              ║
echo ║  Building all 10 projects in the Clean Slate Framework...    ║
echo ║                                                              ║
echo ╚══════════════════════════════════════════════════════════════╝
echo.

:: Build the solution
echo Building CleanSlate.sln...
dotnet build CleanSlate.sln --configuration Release --verbosity minimal
if %errorlevel% neq 0 (
    echo ✗ Build failed!
    echo.
    echo Please check the build errors above and fix any issues.
    echo.
    echo Press any key to exit...
    pause >nul
    exit /b 1
)

echo ✓ Build successful!
echo.

:: Run tests
echo ╔══════════════════════════════════════════════════════════════╗
echo ║                    RUNNING TESTS                             ║
echo ║                    =============                             ║
echo ║                                                              ║
echo ║  Running integration tests to verify framework integrity...  ║
echo ║                                                              ║
echo ╚══════════════════════════════════════════════════════════════╝
echo.

dotnet test CleanSlate.sln --configuration Release --verbosity normal
if %errorlevel% neq 0 (
    echo ⚠ Some tests failed, but the framework may still work.
    echo   Please review the test results above.
    echo.
) else (
    echo ✓ All tests passed!
    echo.
)

:: Run the application
echo ╔══════════════════════════════════════════════════════════════╗
echo ║                    STARTING FRAMEWORK                        ║
echo ║                    ================                          ║
echo ║                                                              ║
echo ║  Starting Clean Slate Framework in testing mode...           ║
echo ║                                                              ║
echo ║  The application will open in a new window.                  ║
echo ║  Close the window to stop the framework.                     ║
echo ║                                                              ║
echo ╚══════════════════════════════════════════════════════════════╝
echo.

echo Press any key to start the Clean Slate Framework...
pause >nul
echo.

:: Start the application
cd src\CleanSlate.UI
dotnet run --configuration Release

echo.
echo ╔══════════════════════════════════════════════════════════════╗
echo ║                    FRAMEWORK STOPPED                         ║
echo ║                    ===============                           ║
echo ║                                                              ║
echo ║  The Clean Slate Framework has been stopped.                 ║
echo ║                                                              ║
echo ║  To run it again, you can:                                   ║
echo ║  1. Use this script: SETUP_AND_RUN.bat                       ║
echo ║  2. Or run: dotnet run --project src\CleanSlate.UI           ║
echo ║                                                              ║
echo ║  Thank you for using Clean Slate Framework!                  ║
echo ║                                                              ║
echo ╚══════════════════════════════════════════════════════════════╝
echo.

echo Press any key to exit...
pause >nul