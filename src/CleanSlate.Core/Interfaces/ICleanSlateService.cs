using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CleanSlate.Core.Models;

namespace CleanSlate.Core.Interfaces
{
    /// <summary>
    /// Main orchestrator service for the Clean Slate Framework
    /// </summary>
    public interface ICleanSlateService
    {
        /// <summary>
        /// Initialize the Clean Slate Framework
        /// </summary>
        Task InitializeAsync();

        /// <summary>
        /// Perform complete system morphing to a new identity
        /// </summary>
        /// <param name="personaId">Optional persona ID, auto-generates if null</param>
        Task MorphToNewIdentityAsync(string? personaId = null);

        /// <summary>
        /// Switch to an existing identity profile
        /// </summary>
        /// <param name="profileId">The profile identifier</param>
        Task SwitchToProfileAsync(string profileId);

        /// <summary>
        /// Perform complete system sanitization
        /// </summary>
        Task SanitizeSystemAsync();

        /// <summary>
        /// Get current system state
        /// </summary>
        SystemState GetCurrentState();

        /// <summary>
        /// Get framework status
        /// </summary>
        FrameworkStatus GetStatus();

        /// <summary>
        /// Validate system integrity
        /// </summary>
        Task<SystemValidationResult> ValidateIntegrityAsync();

        /// <summary>
        /// Backup all profiles
        /// </summary>
        /// <param name="backupPath">Path to save the backup</param>
        Task BackupProfilesAsync(string backupPath);

        /// <summary>
        /// Restore profiles from backup
        /// </summary>
        /// <param name="backupPath">Path to the backup file</param>
        Task RestoreProfilesAsync(string backupPath);

        /// <summary>
        /// Process natural language command
        /// </summary>
        /// <param name="command">The natural language command</param>
        Task<AIResponse> ProcessCommandAsync(string command);

        /// <summary>
        /// Shutdown the framework gracefully
        /// </summary>
        Task ShutdownAsync();
    }

    /// <summary>
    /// Current system state information
    /// </summary>
    public class SystemState
    {
        public string CurrentProfileId { get; set; } = string.Empty;
        public string CurrentProfileName { get; set; } = string.Empty;
        public bool IsMorphed { get; set; }
        public DateTime LastMorphed { get; set; }
        public HardwareState HardwareState { get; set; } = new HardwareState();
        public NetworkState NetworkState { get; set; } = new NetworkState();
        public SystemValidationResult ValidationState { get; set; } = new SystemValidationResult();
        public DateTime StateTimestamp { get; set; }
    }

    /// <summary>
    /// Framework status information
    /// </summary>
    public class FrameworkStatus
    {
        public bool IsInitialized { get; set; }
        public bool IsOperational { get; set; }
        public string Version { get; set; } = "1.0.0";
        public DateTime Uptime { get; set; }
        public int ActiveServices { get; set; }
        public int TotalServices { get; set; }
        public string StatusMessage { get; set; } = string.Empty;
        public bool HasErrors { get; set; }
        public IEnumerable<string> ServiceStatuses { get; set; } = new List<string>();
    }

    /// <summary>
    /// System validation result
    /// </summary>
    public class SystemValidationResult
    {
        public bool IsValid { get; set; }
        public double IntegrityScore { get; set; } // 0.0 to 1.0
        public IEnumerable<string> Issues { get; set; } = new List<string>();
        public IEnumerable<string> Warnings { get; set; } = new List<string>();
        public DateTime ValidationTime { get; set; }
        public string ValidationMethod { get; set; } = string.Empty;
    }
}