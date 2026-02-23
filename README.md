# Clean Slate Framework

A comprehensive Windows System State Orchestrator for Security Researchers and Software QA Engineers. This tool simulates a "Factory-New" hardware environment on a single physical machine, ensuring total isolation between testing sessions.

## Features

### 🛡️ **Core Modules**

1. **Kernel-Level Hardware Abstraction ("Ghost" Layer)**
   - Custom .sys driver for hardware-level data masking
   - IRP hooking for Disk, SMBIOS, and GPU buses
   - TPM 2.0 and Secure Boot state spoofing
   - Statistically plausible serial number generation

2. **UEFI-Level Environment Initialization ("Pre-Boot" Shift)**
   - Boot-time SMBIOS table modification
   - RAM-based hardware identifier patching
   - Early boot sequence hardware fingerprint prevention

3. **Low-Level Network Stack Randomizer**
   - MAC address rotation at registry and driver level
   - Global DNS flush and IP-lease renewal
   - Hardware re-enumeration triggers

4. **Forensic Breadcrumb Sanitization Engine**
   - MFT (Master File Table) deep cleaning
   - USN Journal (Update Sequence Number) purging
   - Volume Shadow Copy removal
   - Application-specific metadata deletion

5. **"Janus" Identity Vault (Profile Manager)**
   - Encrypted SQLite database for profile storage
   - AES-256 encryption with Windows DPAPI integration
   - One-click persona switching
   - Hardware-software profile mapping

6. **"Infinite Email" Module (Identity Orchestration)**
   - Catch-all email architecture with private domain
   - Automated verification code handling
   - REST API integration (MailSlurp, EmailEngine)
   - Closed-loop email verification system

7. **Local AI Inference Engine**
   - LLamaSharp integration with quantized models
   - Phi-3.5 or Llama 3.2 1B/3B models
   - Function calling for service layer integration
   - Sandboxed operation with zero internet access

## Architecture

### Project Structure

```
CleanSlate-Framework/
├── src/
│   ├── CleanSlate.Core/           # Core interfaces and models
│   ├── CleanSlate.UI/            # WPF application with Material Design
│   ├── CleanSlate.Infrastructure/ # Database and utilities
│   ├── CleanSlate.HardwareAbstraction/ # Kernel driver components
│   ├── CleanSlate.NetworkRandomizer/   # Network identity management
│   ├── CleanSlate.ForensicCleanup/     # System sanitization
│   ├── CleanSlate.IdentityVault/       # Profile management
│   ├── CleanSlate.EmailAutomation/     # Email lifecycle management
│   ├── CleanSlate.LocalAI/             # AI inference engine
│   └── CleanSlate.Security/            # Encryption and security
├── drivers/                          # Kernel driver source code
├── tools/                           # UEFI utilities and tools
├── docs/                           # Documentation and guides
└── tests/                          # Unit and integration tests
```

### Technology Stack

- **Frontend**: WPF with Material Design Toolkit, Prism MVVM
- **Backend**: .NET 8 with layered architecture
- **Database**: SQLite with AES-256 encryption
- **Security**: Windows DPAPI, custom encryption, role-based access
- **AI**: LLamaSharp with quantized small-language models
- **Deployment**: WiX Toolset for MSI installer with digital signing

## Installation

### Prerequisites

- Windows 10/11 (64-bit)
- .NET 8.0 SDK
- Visual Studio 2022 (recommended)
- Administrator privileges for driver installation

### Building from Source

1. **Clone the repository:**
   ```bash
   git clone <repository-url>
   cd CleanSlate-Framework
   ```

2. **Restore NuGet packages:**
   ```bash
   dotnet restore
   ```

3. **Build the solution:**
   ```bash
   dotnet build
   ```

4. **Run the application:**
   ```bash
   dotnet run --project src/CleanSlate.UI/CleanSlate.UI.csproj
   ```

### Development Setup

1. **Install required tools:**
   - Windows Driver Kit (WDK) for kernel driver development
   - Visual Studio 2022 with C++ and .NET development tools
   - WiX Toolset for installer creation

2. **Configure signing:**
   - Generate or obtain code signing certificates
   - Configure driver signing for development

## Usage

### Quick Start

1. **Launch the application** with administrator privileges
2. **Initialize the framework** - this sets up all services
3. **Create your first identity profile** in the Identity Vault
4. **Use the "One-Click Morph"** button to apply a complete system transformation
5. **Monitor the status** in the dashboard to verify all changes

### Command Line Interface

The application supports natural language commands through the AI interface:

```
> Wipe Adobe
> Reset network identity  
> Create new persona
> Switch to work profile
> Clean all traces
```

### Profile Management

1. **Create Profiles**: Save complete hardware-software configurations
2. **Switch Profiles**: Instantly transform your system identity
3. **Export/Import**: Backup and restore profiles across systems
4. **Validate**: Check profile integrity and system state

## Security Features

### Enterprise-Grade Security

- **AES-256 Encryption**: All sensitive data encrypted at rest
- **Windows DPAPI Integration**: Secure credential storage
- **Role-Based Access Control**: Admin vs Standard user permissions
- **Audit Logging**: Comprehensive activity tracking
- **Sandboxed AI**: Local inference with zero network access
- **Code Signing**: All executables digitally signed

### Privacy Protection

- **No Data Exfiltration**: All processing happens locally
- **Memory Isolation**: AI cannot access other application memory
- **Permission Boundaries**: Strict functional boundaries
- **Secure Erasure**: Sensitive data securely erased from memory

## Advanced Features

### Hardware Abstraction

The kernel driver provides complete hardware identity masking:

- **Disk Serial Numbers**: Spoofed with statistically plausible values
- **BIOS/UEFI Information**: Custom SMBIOS data injection
- **GPU Identifiers**: Graphics card ID masking
- **TPM States**: Consistent fake TPM 2.0 reporting
- **Secure Boot**: Fake Secure Boot status reporting

### Forensic Cleanup

Comprehensive system sanitization:

- **Registry Cleaning**: Remove application traces and identifiers
- **File System Metadata**: Clean timestamps and metadata
- **MFT Cleaning**: Master File Table sanitization
- **USN Journal**: Update Sequence Number purging
- **Volume Shadow Copies**: Complete history removal

### Network Randomization

Complete network identity transformation:

- **MAC Address Rotation**: Registry-level modification
- **DNS Cache Flushing**: Complete DNS cache clearing
- **IP Lease Renewal**: Fresh IP address acquisition
- **Adapter Management**: Enable/disable network interfaces

## Troubleshooting

### Common Issues

1. **Driver Installation Failures**
   - Ensure administrator privileges
   - Check Windows Driver Signing enforcement
   - Verify WDK installation

2. **Permission Errors**
   - Run application as administrator
   - Check UAC settings
   - Verify file system permissions

3. **AI Model Loading Issues**
   - Ensure sufficient RAM (500MB+ recommended)
   - Check model file integrity
   - Verify model path configuration

### Logs and Diagnostics

- **Application Logs**: `%LocalAppData%\CleanSlate\Logs\`
- **Error Reports**: Automatic generation on crashes
- **System State**: Dashboard provides real-time status
- **Validation Reports**: Integrity checking results

## Contributing

We welcome contributions! Please see our [Contributing Guide](CONTRIBUTING.md) for details.

### Development Guidelines

1. **Code Style**: Follow established patterns and naming conventions
2. **Testing**: Include unit tests for new features
3. **Documentation**: Update documentation for API changes
4. **Security**: Follow security best practices
5. **Performance**: Consider performance implications

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Support

For support and questions:

- **Documentation**: [docs/](docs/) directory
- **Issues**: GitHub Issues for bug reports
- **Discussions**: GitHub Discussions for questions
- **Email**: [support@cleanslate.example.com](mailto:support@cleanslate.example.com)

## Disclaimer

This tool is intended for legitimate security research and software testing purposes only. Users are responsible for ensuring compliance with all applicable laws and regulations. The developers are not responsible for any misuse of this software.

## Changelog

### v1.0.0 (Current)
- Initial release with all core modules
- Enterprise-grade security implementation
- Complete WPF interface with Material Design
- Local AI inference engine integration
- Comprehensive documentation

---

**⚠️ Warning**: This is a powerful system-level tool. Use with caution and ensure you understand the implications of hardware and system modifications.