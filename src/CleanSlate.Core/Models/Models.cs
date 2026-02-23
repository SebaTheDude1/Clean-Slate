using System;
using System.Collections.Generic;

namespace CleanSlate.Core.Models
{
    /// <summary>
    /// Represents the current hardware state
    /// </summary>
    public class HardwareState
    {
        public string MachineGuid { get; set; } = string.Empty;
        public string VolumeId { get; set; } = string.Empty;
        public string DiskSerial { get; set; } = string.Empty;
        public string BiosSerial { get; set; } = string.Empty;
        public string GpuId { get; set; } = string.Empty;
        public string TpmState { get; set; } = string.Empty;
        public string SecureBootState { get; set; } = string.Empty;
        public DateTime LastUpdated { get; set; }
    }

    /// <summary>
    /// Information about a network adapter
    /// </summary>
    public class NetworkAdapterInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string MacAddress { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public bool IsEnabled { get; set; }
        public bool IsVirtual { get; set; }
        public string AdapterType { get; set; } = string.Empty;
    }

    /// <summary>
    /// Current network state information
    /// </summary>
    public class NetworkState
    {
        public string PrimaryMacAddress { get; set; } = string.Empty;
        public string PrimaryIpAddress { get; set; } = string.Empty;
        public string DnsServers { get; set; } = string.Empty;
        public DateTime LastRotated { get; set; }
        public int AdapterCount { get; set; }
        public bool IsRandomized { get; set; }
        public DateTime StateTimestamp { get; set; }
    }

    /// <summary>
    /// Information about an application that can be cleaned
    /// </summary>
    public class ApplicationInfo
    {
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string InstallPath { get; set; } = string.Empty;
        public IEnumerable<string> DataPaths { get; set; } = new List<string>();
        public bool IsDetected { get; set; }
        public DateTime LastUsed { get; set; }
    }

    /// <summary>
    /// Cleanup progress information
    /// </summary>
    public class CleanupProgress
    {
        public double Percentage { get; set; }
        public string CurrentOperation { get; set; } = string.Empty;
        public long FilesProcessed { get; set; }
        public long FilesRemoved { get; set; }
        public long RegistryEntriesProcessed { get; set; }
        public long RegistryEntriesRemoved { get; set; }
        public bool IsComplete { get; set; }
        public bool HasErrors { get; set; }
        public IEnumerable<string> Errors { get; set; } = new List<string>();
    }

    /// <summary>
    /// Result of cleanup validation
    /// </summary>
    public class CleanupValidationResult
    {
        public bool IsValid { get; set; }
        public double CleanScore { get; set; } // 0.0 to 1.0
        public IEnumerable<string> RemainingTraces { get; set; } = new List<string>();
        public DateTime ValidationTime { get; set; }
        public string ValidationMethod { get; set; } = string.Empty;
    }

    /// <summary>
    /// Email service provider configuration
    /// </summary>
    public class EmailProvider
    {
        public string Name { get; set; } = string.Empty;
        public string ApiEndpoint { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public string Domain { get; set; } = string.Empty;
        public bool IsCatchAll { get; set; }
        public int RateLimit { get; set; } // requests per minute
        public TimeSpan Timeout { get; set; } = TimeSpan.FromMinutes(5);
    }

    /// <summary>
    /// Email verification result
    /// </summary>
    public class EmailVerificationResult
    {
        public bool IsVerified { get; set; }
        public string VerificationCode { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Sender { get; set; } = string.Empty;
        public DateTime ReceivedAt { get; set; }
        public string RawMessage { get; set; } = string.Empty;
        public bool HasErrors { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
    }

    /// <summary>
    /// Email service status
    /// </summary>
    public class EmailServiceStatus
    {
        public bool IsConnected { get; set; }
        public bool IsRateLimited { get; set; }
        public int RequestsPerMinute { get; set; }
        public int TotalRequests { get; set; }
        public DateTime LastActivity { get; set; }
        public string ProviderName { get; set; } = string.Empty;
        public string StatusMessage { get; set; } = string.Empty;
    }

    /// <summary>
    /// Email verification record for history
    /// </summary>
    public class EmailVerificationRecord
    {
        public string EmailAddress { get; set; } = string.Empty;
        public string VerificationCode { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public DateTime VerifiedAt { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
    }

    /// <summary>
    /// AI response containing text and function calls
    /// </summary>
    public class AIResponse
    {
        public string ResponseText { get; set; } = string.Empty;
        public IEnumerable<FunctionCall> FunctionCalls { get; set; } = new List<FunctionCall>();
        public bool RequiresConfirmation { get; set; }
        public string ConfidenceScore { get; set; } = string.Empty;
        public DateTime GeneratedAt { get; set; }
    }

    /// <summary>
    /// Function call from AI to system services
    /// </summary>
    public class FunctionCall
    {
        public string FunctionName { get; set; } = string.Empty;
        public Dictionary<string, object> Parameters { get; set; } = new Dictionary<string, object>();
        public string Description { get; set; } = string.Empty;
    }

    /// <summary>
    /// AI service status information
    /// </summary>
    public class AIStatus
    {
        public bool IsInitialized { get; set; }
        public bool IsModelLoaded { get; set; }
        public string CurrentModel { get; set; } = string.Empty;
        public long MemoryUsage { get; set; } // in bytes
        public double ResponseTime { get; set; } // in milliseconds
        public int TotalRequests { get; set; }
        public string StatusMessage { get; set; } = string.Empty;
        public bool IsSandboxed { get; set; }
    }

    /// <summary>
    /// Conversation history entry
    /// </summary>
    public class ConversationEntry
    {
        public string UserInput { get; set; } = string.Empty;
        public string AIResponse { get; set; } = string.Empty;
        public IEnumerable<FunctionCall> FunctionCalls { get; set; } = new List<FunctionCall>();
        public DateTime Timestamp { get; set; }
        public string Context { get; set; } = string.Empty;
    }

    /// <summary>
    /// Model validation result
    /// </summary>
    public class ModelValidationResult
    {
        public bool IsValid { get; set; }
        public string ModelType { get; set; } = string.Empty;
        public long ModelSize { get; set; } // in bytes
        public string Architecture { get; set; } = string.Empty;
        public string Quantization { get; set; } = string.Empty;
        public IEnumerable<string> SupportedFeatures { get; set; } = new List<string>();
        public IEnumerable<string> Warnings { get; set; } = new List<string>();
        public string ErrorMessage { get; set; } = string.Empty;
    }

    /// <summary>
    /// Encrypted data container
    /// </summary>
    public class EncryptedData
    {
        public byte[] CipherText { get; set; } = Array.Empty<byte>();
        public byte[] IV { get; set; } = Array.Empty<byte>();
        public byte[] AuthTag { get; set; } = Array.Empty<byte>();
        public DateTime EncryptedAt { get; set; }
        public string Algorithm { get; set; } = "AES-256-GCM";
    }

    /// <summary>
    /// Security event for audit logging
    /// </summary>
    public class SecurityEvent
    {
        public string EventId { get; set; } = Guid.NewGuid().ToString();
        public string EventType { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string Operation { get; set; } = string.Empty;
        public string Resource { get; set; } = string.Empty;
        public bool Success { get; set; }
        public string Details { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string SourceIp { get; set; } = string.Empty;
        public string UserAgent { get; set; } = string.Empty;
    }

}
