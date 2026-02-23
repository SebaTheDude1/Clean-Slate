@echo off
echo ╔══════════════════════════════════════════════════════════════╗
echo ║              Clean Slate Framework - Diagnostics             ║
echo ║              ================================                ║
echo ║                                                              ║
echo ║  This script will diagnose why the CleanSlate application    ║
echo ║  is not launching properly.                                  ║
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
echo ║  Building with detailed output to check for issues...        ║
echo ║                                                              ║
echo ╚══════════════════════════════════════════════════════════════╝
echo.

:: Build with detailed output
echo Building CleanSlate.sln with detailed output...
dotnet build CleanSlate.sln --configuration Release --verbosity normal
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
echo ║                    TESTING APPLICATION LAUNCH                ║
echo ║                    ========================                  ║
echo ║                                                              ║
echo ║  Testing different launch methods to identify the issue...   ║
echo ║                                                              ║
echo ╚══════════════════════════════════════════════════════════════╝
echo.

:: Test 1: Direct launch from CleanSlate.UI directory
echo Test 1: Direct launch from CleanSlate.UI directory
echo ---------------------------------------------------
cd src\CleanSlate.UI
echo Current directory: %CD%
echo Running: dotnet run --configuration Release
dotnet run --configuration Release
echo.
echo Exit code: %errorlevel%
echo.

:: Test 2: Launch with project file specification
echo Test 2: Launch with project file specification
echo -----------------------------------------------
cd ..
cd ..
echo Current directory: %CD%
echo Running: dotnet run --project src\CleanSlate.UI --configuration Release
dotnet run --project src\CleanSlate.UI --configuration Release
echo.
echo Exit code: %errorlevel%
echo.

:: Test 3: Launch with verbose output
echo Test 3: Launch with verbose output
echo -----------------------------------
echo Running: dotnet run --project src\CleanSlate.UI --configuration Release --verbosity diagnostic
dotnet run --project src\CleanSlate.UI --configuration Release --verbosity diagnostic
echo.
echo Exit code: %errorlevel%
echo.

:: Test 4: Check if executable exists
echo Test 4: Check if executable exists
echo -----------------------------------
if exist "src\CleanSlate.UI\bin\Release\net8.0\CleanSlate.UI.exe" (
    echo ✓ CleanSlate.UI.exe found
    echo   Path: src\CleanSlate.UI\bin\Release\net8.0\CleanSlate.UI.exe
    echo.
    echo Attempting to run executable directly...
    src\CleanSlate.UI\bin\Release\net8.0\CleanSlate.UI.exe
    echo.
    echo Exit code: %errorlevel%
) else (
    echo ✗ CleanSlate.UI.exe not found
    echo   Expected path: src\CleanSlate.UI\bin\Release\net8.0\CleanSlate.UI.exe
    echo.
    echo Checking what files exist in the output directory...
    if exist "src\CleanSlate.UI\bin\Release\net8.0\" (
        echo Files in src\CleanSlate.UI\bin\Release\net8.0\:
        dir src\CleanSlate.UI\bin\Release\net8.0\ /b
    ) else (
        echo Directory src\CleanSlate.UI\bin\Release\net8.0\ does not exist
    )
)

echo.
echo ╔══════════════════════════════════════════════════════════════╗
echo ║                    DIAGNOSTICS COMPLETE                      ║
echo ║                    ==================                        ║
echo ║                                                              ║
echo ║  Please review the output above to identify the issue.       ║
echo ║  Common problems:                                            ║
echo ║  - Missing dependencies (MaterialDesignThemes, etc.)         ║
echo ║  - Missing resource files (icons, manifest)                  ║
echo ║  - WPF application crashes on startup                        ║
echo ║  - .NET runtime issues                                       ║
echo ║                                                              ║
echo ║  If the application launches but no window appears,          ║
echo ║  it may be crashing silently. Check Windows Event Viewer     ║
echo ║  for application errors.                                     ║
echo ║                                                              ║
echo ╚══════════════════════════════════════════════════════════════╝
echo.

echo Press any key to exit...
pause >nul