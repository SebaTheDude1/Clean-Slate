@echo off
echo ╔══════════════════════════════════════════════════════════════╗
echo ║              Clean Slate Framework - Launch                  ║
echo ║              ============================                    ║
echo ║                                                              ║
echo ║  This script will launch the CleanSlate application.         ║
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
    echo Please install .NET 8.0 SDK from: https://dotnet.microsoft.com/download/dotnet/8.0
    echo.
    echo Press any key to exit...
    pause >nul
    exit /b 1
)

echo.
echo ╔══════════════════════════════════════════════════════════════╗
echo ║                    BUILDING FRAMEWORK                        ║
echo ║                    ================                          ║
echo ║                                                              ║
echo ║  Building the CleanSlate Framework...                        ║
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

echo ╔══════════════════════════════════════════════════════════════╗
echo ║                    LAUNCHING APPLICATION                     ║
echo ║                    ====================                      ║
echo ║                                                              ║
echo ║  Starting Clean Slate Framework...                           ║
echo ║                                                              ║
echo ║  The application will open in a new window.                  ║
echo ║  Close the window to stop the framework.                     ║
echo ║                                                              ║
echo ╚══════════════════════════════════════════════════════════════╝
echo.

echo Press any key to start the Clean Slate Framework...
pause >nul
echo.

:: Launch the application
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
echo ║  1. Use this script: launch_app.bat                          ║
echo ║  2. Or run: dotnet run --project src\CleanSlate.UI           ║
echo ║                                                              ║
echo ║  Thank you for using Clean Slate Framework!                  ║
echo ║                                                              ║
echo ╚══════════════════════════════════════════════════════════════╝
echo.

echo Press any key to exit...
pause >nul