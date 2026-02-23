@echo off
echo ╔══════════════════════════════════════════════════════════════╗
echo ║              Clean Slate Framework - Direct Run              ║
echo ║              ================================                ║
echo ║                                                              ║
echo ║  This script will try to run the compiled executable directly ║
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
echo ║                    CHECKING EXECUTABLE                        ║
echo ║                    =================                         ║
echo ║                                                              ║
echo ║  Looking for the compiled executable...                      ║
echo ║                                                              ║
echo ╚══════════════════════════════════════════════════════════════╝
echo.

:: Check if executable exists
if exist "src\CleanSlate.UI\bin\Release\net8.0\CleanSlate.UI.exe" (
    echo ✓ CleanSlate.UI.exe found
    echo   Path: src\CleanSlate.UI\bin\Release\net8.0\CleanSlate.UI.exe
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
    
    :: Launch the executable
    src\CleanSlate.UI\bin\Release\net8.0\CleanSlate.UI.exe
    
    echo.
    echo ╔══════════════════════════════════════════════════════════════╗
    echo ║                    FRAMEWORK STOPPED                         ║
    echo ║                    ===============                           ║
    echo ║                                                              ║
    echo ║  The Clean Slate Framework has been stopped.                 ║
    echo ║                                                              ║
    echo ║  To run it again, you can:                                   ║
    echo ║  1. Use this script: run_executable.bat                      ║
    echo ║  2. Or run the executable directly:                          ║
    echo ║     src\CleanSlate.UI\bin\Release\net8.0\CleanSlate.UI.exe   ║
    echo ║                                                              ║
    echo ║  Thank you for using Clean Slate Framework!                  ║
    echo ║                                                              ║
    echo ╚══════════════════════════════════════════════════════════════╝
    echo.
    
    echo Press any key to exit...
    pause >nul
) else (
    echo ✗ CleanSlate.UI.exe not found
    echo   Expected path: src\CleanSlate.UI\bin\Release\net8.0\CleanSlate.UI.exe
    echo.
    echo Checking what files exist in the output directory...
    if exist "src\CleanSlate.UI\bin\Release\net8.0\" (
        echo Files in src\CleanSlate.UI\bin\Release\net8.0\:
        dir src\CleanSlate.UI\bin\Release\net8.0\ /b
        echo.
        echo The application may be a .dll file instead of .exe
        echo Trying to run as .dll...
        if exist "src\CleanSlate.UI\bin\Release\net8.0\CleanSlate.UI.dll" (
            echo ✓ CleanSlate.UI.dll found
            echo Running: dotnet src\CleanSlate.UI\bin\Release\net8.0\CleanSlate.UI.dll
            dotnet src\CleanSlate.UI\bin\Release\net8.0\CleanSlate.UI.dll
            echo.
            echo ╔══════════════════════════════════════════════════════════════╗
            echo ║                    FRAMEWORK STOPPED                         ║
            echo ║                    ===============                           ║
            echo ║                                                              ║
            echo ║  The Clean Slate Framework has been stopped.                 ║
            echo ║                                                              ║
            echo ║  To run it again, you can:                                   ║
            echo ║  1. Use this script: run_executable.bat                      ║
            echo ║  2. Or run: dotnet src\CleanSlate.UI\bin\Release\net8.0\CleanSlate.UI.dll ║
            echo ║                                                              ║
            echo ║  Thank you for using Clean Slate Framework!                  ║
            echo ║                                                              ║
            echo ╚══════════════════════════════════════════════════════════════╝
            echo.
            
            echo Press any key to exit...
            pause >nul
        ) else (
            echo ✗ CleanSlate.UI.dll also not found
            echo.
            echo The application may not have been built correctly.
            echo Please check the build output above for errors.
            echo.
            echo Press any key to exit...
            pause >nul
        )
    ) else (
        echo Directory src\CleanSlate.UI\bin\Release\net8.0\ does not exist
        echo.
        echo The application may not have been built correctly.
        echo Please check the build output above for errors.
        echo.
        echo Press any key to exit...
        pause >nul
    )
)