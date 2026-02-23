using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CleanSlate.Core.Interfaces
{
    /// <summary>
    /// Service for managing identity profiles and personas
    /// </summary>
    public interface IIdentityVaultService
    {
        /// <summary>
        /// Initialize the identity vault
        /// </summary>
        Task InitializeAsync();

        /// <summary>
        /// Create a new identity profile
        /// </summary>
        /// <param name="profile">The profile to create</param>
        Task CreateProfileAsync(IdentityProfile profile);

        /// <summary>
        /// Update an existing identity profile
        /// </summary>
        /// <param name="profile">The updated profile</param>
        Task UpdateProfileAsync(IdentityProfile profile);

        /// <summary>
        /// Delete an identity profile
        /// </summary>
        /// <param name="profileId">The profile identifier</param>
        Task DeleteProfileAsync(string profileId);

        /// <summary>
        /// Get all identity profiles
        /// </summary>
        Task<IEnumerable<IdentityProfile>> GetAllProfilesAsync();

        /// <summary>
        /// Get a specific identity profile
        /// </summary>
        /// <param name="profileId">The profile identifier</param>
        Task<IdentityProfile> GetProfileAsync(string profileId);

        /// <summary>
        /// Switch to a specific identity profile
        /// </summary>
        /// <param name="profileId">The profile identifier</param>
        Task SwitchToProfileAsync(string profileId);

        /// <summary>
        /// Get the current active profile
        /// </summary>
        Task<IdentityProfile> GetCurrentProfileAsync();

        /// <summary>
        /// Validate a profile's integrity
        /// </summary>
        /// <param name="profileId">The profile identifier</param>
        Task<bool> ValidateProfileAsync(string profileId);

        /// <summary>
        /// Export a profile for backup
        /// </summary>
        /// <param name="profileId">The profile identifier</param>
        Task<byte[]> ExportProfileAsync(string profileId);

        /// <summary>
        /// Import a profile from backup
        /// </summary>
        /// <param name="profileData">The encrypted profile data</param>
        Task<string> ImportProfileAsync(byte[] profileData);
    }

    /// <summary>
    /// Represents an identity profile with all associated data
    /// </summary>
    public class IdentityProfile
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
        // Hardware identifiers
        public string MachineGuid { get; set; } = string.Empty;
        public string VolumeId { get; set; } = string.Empty;
        public string MacAddress { get; set; } = string.Empty;
        
        // Security states
        public string TpmState { get; set; } = string.Empty;
        public string SecureBootState { get; set; } = string.Empty;
        
        // Browser profile
        public string BrowserProfilePath { get; set; } = string.Empty;
        public string BrowserCookies { get; set; } = string.Empty;
        
        // Email configuration
        public string EmailAddress { get; set; } = string.Empty;
        public string EmailApiKey { get; set; } = string.Empty;
        
        // Metadata
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastModified { get; set; } = DateTime.UtcNow;
        public DateTime LastUsed { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = false;
        public string Version { get; set; } = "1.0.0";
    }
}