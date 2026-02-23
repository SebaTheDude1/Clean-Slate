# Clean Slate Framework - Deployment Guide

## Overview

The Clean Slate Framework is a comprehensive identity morphing and system sanitization platform built on .NET 8.0. This guide provides detailed instructions for deploying and running the framework.

## System Requirements

### Minimum Requirements
- **Operating System**: Windows 10/11 (64-bit)
- **.NET Runtime**: .NET 8.0 Runtime
- **RAM**: 8 GB
- **Storage**: 2 GB free space
- **Administrator Privileges**: Required for hardware spoofing operations

### Recommended Requirements
- **Operating System**: Windows 11 (64-bit)
- **.NET SDK**: .NET 8.0 SDK
- **RAM**: 16 GB or more
- **Storage**: 10 GB free space (for AI models)
- **GPU**: NVIDIA/AMD with CUDA/OpenCL support (for AI inference)

## Installation

### 1. Prerequisites

Install the following prerequisites:

1. **.NET 8.0 SDK**
   ```bash
   # Download from: https://dotnet.microsoft.com/download/dotnet/8.0
   ```

2. **Windows SDK** (for hardware operations)
   ```bash
   # Install via Visual Studio Installer or Windows SDK standalone
   ```

3. **Optional: LLamaSharp Dependencies**
   ```bash
   # For GPU acceleration, install CUDA/cuDNN if using NVIDIA GPU
   ```

### 2. Clone and Build

```bash
# Clone the repository
git clone <repository-url>
cd CleanSlate-Framework

# Build the solution
dotnet build CleanSlate.sln

# Run tests
dotnet test CleanSlate.sln
```

### 3. Configuration

#### Application Configuration
Create a `appsettings.json` file in the UI project:

```json
{
  "CleanSlate": {
    "Security": {
      "EncryptionKey": "your-encryption-key-here",
      "DataProtectionScope": "CurrentUser"
    },
    "AI": {
      "ModelPath": "path/to/llama/model",
      "ContextSize": 4096,
      "GpuLayers": 20
    },
    "Network": {
      "AutoRandomize": true,
      "PreserveConnections": false
    },
    "Forensic": {
      "DeepClean": true,
      "SecureDeletePasses": 3
    }
  }
}
```

#### Security Configuration
1. **Code Signing**: The framework includes code signing configuration
2. **Registry Access**: Ensure the application has registry write permissions
3. **File System**: Grant access to temporary directories and browser data folders

### 4. Deployment Options

#### Option A: Development Deployment
```bash
# Run the UI application
cd src/CleanSlate.UI
dotnet run

# Or build and run
dotnet build --configuration Release
dotnet run --configuration Release
```

#### Option B: Production Deployment
```bash
# Publish the application
dotnet publish CleanSlate.sln --configuration Release --self-contained -r win-x64

# The published files will be in: bin/Release/net8.0/win-x64/publish/
```

#### Option C: MSI Installer (Recommended)
```bash
# Create installer using WiX Toolset or similar
# Include all dependencies and configuration files
# Set appropriate permissions and registry entries
```

## Usage

### 1. Initial Setup

1. **Run the Application**
   ```bash
   # Launch the CleanSlate.UI.exe
   ```

2. **Initialize Framework**
   - The application will automatically initialize all services
   - First-time setup may take 1-2 minutes

3. **Create Identity Profile**
   - Navigate to Identity Vault section
   - Create a new profile with desired settings
   - Set as active profile

### 2. Basic Operations

#### Morph to New Identity
```csharp
// Via UI: Click "Morph" button
// Via AI: Say "CleanSlate, morph to new identity"
// Via API:
await cleanSlateService.MorphToNewIdentityAsync();
```

#### System Sanitization
```csharp
// Via UI: Click "Sanitize" button
// Via AI: Say "CleanSlate, sanitize the system"
// Via API:
await cleanSlateService.SanitizeSystemAsync();
```

#### Email Verification
```csharp
// Create catch-all provider
var provider = await emailService.CreateCatchAllProviderAsync("ProviderName", "domain.com", "api-key");

// Verify email
var result = await emailService.VerifyEmailAsync("user@domain.com", "ProviderName");
```

### 3. Advanced Features

#### AI-Powered Commands
The framework supports natural language commands:

```text
"CleanSlate, morph to new identity and sanitize the system"
"CleanSlate, verify my email address"
"CleanSlate, randomize my network configuration"
"CleanSlate, create a new identity profile"
```

#### Hardware Spoofing
```csharp
// Enable hardware abstraction
await hardwareService.ApplyHardwareSpoofingAsync();

// Check spoofing status
var isActive = await hardwareService.IsSpoofingActiveAsync();

// Restore original hardware
await hardwareService.RestoreOriginalIdsAsync();
```

#### Network Randomization
```csharp
// Randomize MAC address
await networkService.RotateMacAddressAsync("Ethernet", "00:11:22:33:44:55");

// Flush DNS
await networkService.FlushDnsAsync();

// Renew IP lease
await networkService.RenewIpLeaseAsync();
```

## Security Considerations

### 1. Encryption
- All sensitive data is encrypted using AES-256
- Encryption keys are stored in Windows Registry with user isolation
- Database files are encrypted with SQLite encryption

### 2. Permissions
- **Administrator Rights**: Required for hardware spoofing and system operations
- **Registry Access**: Needed for hardware identifier changes
- **File System**: Required for browser data cleanup and temporary file removal

### 3. Audit Logging
- All operations are logged with timestamps and user information
- Security events are tracked for compliance
- Logs can be exported for analysis

### 4. Data Protection
- Profile data is isolated per user
- Sensitive operations require confirmation
- Automatic cleanup of temporary files and traces

## Troubleshooting

### Common Issues

#### 1. Permission Errors
```text
Error: Access to registry key denied
Solution: Run application as administrator
```

#### 2. .NET Runtime Issues
```text
Error: Could not load file or assembly
Solution: Install .NET 8.0 Runtime
```

#### 3. Hardware Spoofing Failures
```text
Error: Failed to spoof hardware identifiers
Solution: Check UAC settings and run as administrator
```

#### 4. AI Model Loading Issues
```text
Error: Model file not found or invalid
Solution: Verify model path and file permissions
```

### Performance Optimization

#### 1. Memory Usage
- Close unnecessary applications before running
- Allocate sufficient RAM for AI model loading
- Consider using SSD for faster I/O operations

#### 2. Network Operations
- Disable firewall temporarily for testing
- Ensure stable internet connection for email verification
- Use wired connection for better reliability

#### 3. Hardware Operations
- Disable antivirus temporarily for hardware spoofing
- Ensure sufficient disk space for temporary operations
- Use administrator account for full functionality

### Logs and Diagnostics

#### Application Logs
Logs are stored in:
```
%APPDATA%\CleanSlate\Logs\
```

#### Event Viewer
Check Windows Event Viewer for system-level issues:
```
Applications and Services Logs > CleanSlate
```

#### Debug Mode
Enable debug logging in configuration:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug"
    }
  }
}
```

## Maintenance

### 1. Regular Updates
- Update .NET runtime regularly
- Keep AI models updated for better performance
- Apply security patches for Windows

### 2. Profile Management
- Regularly backup important profiles
- Clean up unused profiles to save space
- Validate profile integrity periodically

### 3. System Health
- Monitor disk space usage
- Check for conflicting security software
- Verify hardware spoofing effectiveness

### 4. Security Audits
- Review security logs regularly
- Validate encryption key integrity
- Check for unauthorized access attempts

## Support

### Documentation
- [API Documentation](docs/api.md)
- [Configuration Guide](docs/configuration.md)
- [Security Best Practices](docs/security.md)

### Community
- [GitHub Issues](https://github.com/your-repo/issues)
- [Discussions](https://github.com/your-repo/discussions)
- [Wiki](https://github.com/your-repo/wiki)

### Professional Support
For enterprise deployments and professional support:
- Contact: support@cleanslate.framework
- SLA: 24/7 enterprise support available
- Training: Custom training programs available

## Legal and Compliance

### License
This framework is provided under the terms of the [LICENSE](LICENSE) file.

### Compliance
- GDPR compliant data handling
- HIPAA ready (with proper configuration)
- SOX compliant audit logging
- ISO 27001 compatible security controls

### Disclaimer
This framework is intended for legitimate security and privacy purposes only. Users are responsible for compliance with all applicable laws and regulations.