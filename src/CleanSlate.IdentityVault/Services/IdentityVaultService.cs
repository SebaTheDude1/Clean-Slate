using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CleanSlate.Core.Interfaces;
using CleanSlate.Core.Models;
using CleanSlate.Infrastructure.Database;
using Microsoft.Extensions.Logging;

namespace CleanSlate.IdentityVault.Services
{
    /// <summary>
    /// Implementation of the Identity Vault service
    /// </summary>
    public class IdentityVaultService : IIdentityVaultService
    {
        private readonly IProfileDatabase _profileDatabase;
        private readonly ISecurityService _securityService;
        private readonly ILogger<IdentityVaultService> _logger;

        private IdentityProfile _currentProfile = new();
        private readonly List<IdentityProfile> _profileCache;

        public IdentityVaultService(
            IProfileDatabase profileDatabase,
            ISecurityService securityService,
            ILogger<IdentityVaultService> logger)
        {
            _profileDatabase = profileDatabase ?? throw new ArgumentNullException(nameof(profileDatabase));
            _securityService = securityService ?? throw new ArgumentNullException(nameof(securityService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            _profileCache = new List<IdentityProfile>();
            _currentProfile = null!;
        }

        public async Task InitializeAsync()
        {
            try
            {
                _logger.LogInformation("Initializing Identity Vault service...");
                
                // Load existing profiles into cache
                var profiles = await _profileDatabase.GetAllProfilesAsync();
                _profileCache.Clear();
                _profileCache.AddRange(profiles);

                _logger.LogInformation("Identity Vault service initialized with {ProfileCount} profiles", _profileCache.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize Identity Vault service");
                throw;
            }
        }

        public async Task CreateProfileAsync(IdentityProfile profile)
        {
            if (profile == null) throw new ArgumentNullException(nameof(profile));

            try
            {
                // Validate profile data
                ValidateProfile(profile);

                // Set metadata
                profile.CreatedAt = DateTime.UtcNow;
                profile.LastModified = DateTime.UtcNow;
                profile.LastUsed = DateTime.UtcNow;

                // Create the profile in database
                await _profileDatabase.CreateProfileAsync(profile);

                // Add to cache
                _profileCache.Add(profile);

                _logger.LogInformation("Profile created: {ProfileName}", profile.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create profile: {ProfileName}", profile.Name);
                throw;
            }
        }

        public async Task UpdateProfileAsync(IdentityProfile profile)
        {
            if (profile == null) throw new ArgumentNullException(nameof(profile));

            try
            {
                // Validate profile data
                ValidateProfile(profile);

                // Update metadata
                profile.LastModified = DateTime.UtcNow;

                // Update in database
                await _profileDatabase.UpdateProfileAsync(profile);

                // Update cache
                var existingIndex = _profileCache.FindIndex(p => p.Id == profile.Id);
                if (existingIndex >= 0)
                {
                    _profileCache[existingIndex] = profile;
                }

                _logger.LogInformation("Profile updated: {ProfileName}", profile.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update profile: {ProfileName}", profile.Name);
                throw;
            }
        }

        public async Task DeleteProfileAsync(string profileId)
        {
            if (string.IsNullOrEmpty(profileId)) throw new ArgumentNullException(nameof(profileId));

            try
            {
                // Remove from database
                await _profileDatabase.DeleteProfileAsync(profileId);

                // Remove from cache
                var profile = _profileCache.FirstOrDefault(p => p.Id == profileId);
                if (profile != null)
                {
                    _profileCache.Remove(profile);
                }

                // If current profile was deleted, clear current profile
                if (_currentProfile?.Id == profileId)
                {
                    _currentProfile = null!;
                }

                _logger.LogInformation("Profile deleted: {ProfileId}", profileId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete profile: {ProfileId}", profileId);
                throw;
            }
        }

        public async Task<IEnumerable<IdentityProfile>> GetAllProfilesAsync()
        {
            try
            {
                // Try to get from cache first
                if (_profileCache.Count > 0)
                {
                    return _profileCache.ToList();
                }

                // Load from database if cache is empty
                var profiles = await _profileDatabase.GetAllProfilesAsync();
                _profileCache.Clear();
                _profileCache.AddRange(profiles);

                return profiles;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get all profiles");
                throw;
            }
        }

        public async Task<IdentityProfile> GetProfileAsync(string profileId)
        {
            if (string.IsNullOrEmpty(profileId)) throw new ArgumentNullException(nameof(profileId));

            try
            {
                // Try cache first
                var cachedProfile = _profileCache.FirstOrDefault(p => p.Id == profileId);
                if (cachedProfile != null)
                {
                    return cachedProfile;
                }

                // Load from database
                var profile = await _profileDatabase.GetProfileAsync(profileId);
                if (profile != null)
                {
                    _profileCache.Add(profile);
                }

                return profile!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get profile: {ProfileId}", profileId);
                throw;
            }
        }

        public async Task SwitchToProfileAsync(string profileId)
        {
            if (string.IsNullOrEmpty(profileId)) throw new ArgumentNullException(nameof(profileId));

            try
            {
                var profile = await GetProfileAsync(profileId);
                if (profile == null)
                {
                    throw new ArgumentException($"Profile not found: {profileId}");
                }

                // Update last used timestamp
                profile.LastUsed = DateTime.UtcNow;
                await UpdateProfileAsync(profile);

                // Set as current profile
                _currentProfile = profile;

                _logger.LogInformation("Switched to profile: {ProfileName}", profile.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to switch to profile: {ProfileId}", profileId);
                throw;
            }
        }

        public async Task<IdentityProfile> GetCurrentProfileAsync()
        {
            try
            {
                if (_currentProfile != null)
                {
                    return _currentProfile;
                }

                // Try to find the most recently used profile
                var profiles = await GetAllProfilesAsync();
                _currentProfile = profiles.OrderByDescending(p => p.LastUsed).FirstOrDefault();

                return _currentProfile!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get current profile");
                throw;
            }
        }

        public async Task<bool> ValidateProfileAsync(string profileId)
        {
            if (string.IsNullOrEmpty(profileId)) throw new ArgumentNullException(nameof(profileId));

            try
            {
                return await _profileDatabase.ValidateProfileAsync(profileId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to validate profile: {ProfileId}", profileId);
                return false;
            }
        }

        public async Task<byte[]> ExportProfileAsync(string profileId)
        {
            if (string.IsNullOrEmpty(profileId)) throw new ArgumentNullException(nameof(profileId));

            try
            {
                return await _profileDatabase.ExportProfileAsync(profileId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to export profile: {ProfileId}", profileId);
                throw;
            }
        }

        public async Task<string> ImportProfileAsync(byte[] profileData)
        {
            if (profileData == null || profileData.Length == 0) throw new ArgumentNullException(nameof(profileData));

            try
            {
                var newProfileId = await _profileDatabase.ImportProfileAsync(profileData);
                
                // Clear cache to force reload
                _profileCache.Clear();

                _logger.LogInformation("Profile imported successfully: {ProfileId}", newProfileId);
                return newProfileId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to import profile");
                throw;
            }
        }

        private void ValidateProfile(IdentityProfile profile)
        {
            if (string.IsNullOrEmpty(profile.Name))
            {
                throw new ArgumentException("Profile name cannot be empty", nameof(profile));
            }

            if (profile.CreatedAt == default)
            {
                profile.CreatedAt = DateTime.UtcNow;
            }

            if (profile.LastModified == default)
            {
                profile.LastModified = DateTime.UtcNow;
            }

            if (profile.LastUsed == default)
            {
                profile.LastUsed = DateTime.UtcNow;
            }
        }
    }
}