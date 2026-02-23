# Clean Slate Framework - Launch Guide

This guide provides multiple methods to launch the CleanSlate Framework application.

## Quick Start

### Method 1: Using the Launch Script (Recommended)
```batch
cd CleanSlate-Framework
launch_app.bat
```

### Method 2: Using PowerShell
```powershell
cd CleanSlate-Framework
.\launch_app.ps1
```

### Method 3: Direct dotnet run
```batch
cd CleanSlate-Framework
cd src\CleanSlate.UI
dotnet run --configuration Release
```

## Available Launch Scripts

### 1. `launch_app.bat` - Standard Batch Script
- **Purpose**: Simple batch script that builds and launches the application
- **Features**: 
  - Checks for .NET SDK
  - Builds the solution
  - Launches the application
  - User-friendly interface
- **Usage**: `launch_app.bat`

### 2. `launch_app.ps1` - PowerShell Script
- **Purpose**: Enhanced PowerShell script with better error handling
- **Features**:
  - Color-coded output
  - Better error handling
  - More detailed diagnostics
- **Usage**: `.\launch_app.ps1`
- **Note**: May require PowerShell execution policy changes

### 3. `run_executable.bat` - Direct Executable Launcher
- **Purpose**: Tries to run the compiled executable directly
- **Features**:
  - Checks for .exe and .dll files
  - Runs the appropriate executable
  - Fallback to dotnet run if needed
- **Usage**: `run_executable.bat`

### 4. `diagnose_launch.bat` - Diagnostic Tool
- **Purpose**: Diagnoses why the application isn't launching
- **Features**:
  - Tests multiple launch methods
  - Checks for missing files
  - Provides detailed error information
- **Usage**: `diagnose_launch.bat`
- **Note**: Use this if the other methods don't work

## Manual Launch Instructions

If the scripts don't work, you can launch manually:

1. **Open Command Prompt** in the CleanSlate-Framework directory
2. **Build the solution**:
   ```batch
   dotnet build CleanSlate.sln --configuration Release
   ```
3. **Navigate to UI project**:
   ```batch
   cd src\CleanSlate.UI
   ```
4. **Run the application**:
   ```batch
   dotnet run --configuration Release
   ```

## Troubleshooting

### Common Issues

#### 1. .NET SDK Not Found
**Error**: "✗ .NET SDK not found"
**Solution**: Install .NET 8.0 SDK from https://dotnet.microsoft.com/download/dotnet/8.0

#### 2. Build Failures
**Error**: "✗ Build failed!"
**Solution**: 
- Check the build output for specific errors
- Ensure all dependencies are installed
- Verify the project files are not corrupted

#### 3. Application Doesn't Launch
**Symptoms**: Script runs but no window appears
**Solutions**:
- Run `diagnose_launch.bat` to identify the issue
- Check Windows Event Viewer for application crashes
- Try running with verbose output: `dotnet run --verbosity diagnostic`

#### 4. Missing Dependencies
**Error**: "Could not load file or assembly"
**Solution**: 
- Ensure all NuGet packages are restored: `dotnet restore`
- Check that MaterialDesignThemes and other dependencies are installed

#### 5. PowerShell Execution Policy
**Error**: "Execution of scripts is disabled"
**Solution**: Run PowerShell as Administrator and execute:
```powershell
Set-ExecutionPolicy RemoteSigned -Scope CurrentUser
```

### Advanced Troubleshooting

#### Check Application Output
Run the application with verbose logging:
```batch
cd src\CleanSlate.UI
dotnet run --configuration Release --verbosity diagnostic
```

#### Check Compiled Files
Verify the application compiled correctly:
```batch
dir src\CleanSlate.UI\bin\Release\net8.0\
```

#### Run as DLL
If .exe is not created, try running as DLL:
```batch
dotnet src\CleanSlate.UI\bin\Release\net8.0\CleanSlate.UI.dll
```

## Application Features

Once launched, the CleanSlate Framework provides:

- **Email Automation**: Send emails, manage templates
- **Network Randomization**: Change MAC addresses, IP settings
- **Forensic Cleanup**: Secure file deletion, history clearing
- **Hardware Abstraction**: Hardware profile management
- **Identity Vault**: Secure credential storage
- **Local AI**: AI-powered features
- **Security**: Encryption, secure operations

## Support

If you continue to have issues:

1. Run `diagnose_launch.bat` and review the output
2. Check the Windows Event Viewer for application errors
3. Verify your .NET installation: `dotnet --info`
4. Ensure you have the latest version of the framework

## Notes

- The application requires .NET 8.0 Runtime
- WPF dependencies (MaterialDesignThemes) must be available
- Some features may require administrator privileges
- The application may take a moment to start due to WPF initialization