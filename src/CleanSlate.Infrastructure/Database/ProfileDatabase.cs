using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using CleanSlate.Core.Interfaces;
using CleanSlate.Core.Models;
using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;

namespace CleanSlate.Infrastructure.Database
{
    /// <summary>
    /// Encrypted SQLite database for storing identity profiles
    /// </summary>
    public class ProfileDatabase : IProfileDatabase
    {
        private readonly string _connectionString;
        private readonly ILogger<ProfileDatabase> _logger;
        private readonly ISecurityService _securityService;

        public ProfileDatabase(string databasePath, ISecurityService securityService, ILogger<ProfileDatabase> logger)
        {
            _securityService = securityService ?? throw new ArgumentNullException(nameof(securityService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            
            // Create directory if it doesn't exist
            var directory = Path.GetDirectoryName(databasePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory!);
            }

            // Generate database encryption key using Windows DPAPI
            var dbKey = GenerateDatabaseKey();
            _connectionString = $"Data Source={databasePath};Mode=ReadWriteCreate;Cache=Shared;";

            InitializeDatabase();
        }

        private byte[] GenerateDatabaseKey()
        {
            // Use Windows DPAPI to protect the database key
            var key = Encoding.UTF8.GetBytes("CleanSlateProfileDBKey");
            return ProtectedData.Protect(key, null, DataProtectionScope.CurrentUser);
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            // Create profiles table
            var createProfilesTable = @"
                CREATE TABLE IF NOT EXISTS Profiles (
                    Id TEXT PRIMARY KEY,
                    Name TEXT NOT NULL,
                    Description TEXT,
                    EncryptedData BLOB NOT NULL,
                    CreatedAt TEXT NOT NULL,
                    LastModified TEXT NOT NULL,
                    LastUsed TEXT NOT NULL,
                    IsActive INTEGER NOT NULL,
                    Version TEXT NOT NULL,
                    Hash TEXT NOT NULL
                )";

            connection.Execute(createProfilesTable);
        }

        public async Task CreateProfileAsync(IdentityProfile profile)
        {
            if (profile == null) throw new ArgumentNullException(nameof(profile));

            try
            {
                // Serialize and encrypt the profile
                var profileJson = System.Text.Json.JsonSerializer.Serialize(profile);
                var profileBytes = Encoding.UTF8.GetBytes(profileJson);
                var encryptedData = await _securityService.EncryptAsync(profileBytes);

                // Calculate hash for integrity verification
                var hash = await _securityService.HashAsync(profileBytes);

                var profileData = new
                {
                    Id = profile.Id,
                    Name = profile.Name,
                    Description = profile.Description,
                    EncryptedData = encryptedData.CipherText,
                    CreatedAt = profile.CreatedAt.ToString("o"),
                    LastModified = profile.LastModified.ToString("o"),
                    LastUsed = profile.LastUsed.ToString("o"),
                    IsActive = profile.IsActive ? 1 : 0,
                    Version = profile.Version,
                    Hash = hash
                };

                using var connection = new SqliteConnection(_connectionString);
                await connection.ExecuteAsync(
                    "INSERT INTO Profiles (Id, Name, Description, EncryptedData, CreatedAt, LastModified, LastUsed, IsActive, Version, Hash) VALUES (@Id, @Name, @Description, @EncryptedData, @CreatedAt, @LastModified, @LastUsed, @IsActive, @Version, @Hash)",
                    profileData);

                _logger.LogInformation("Profile created: {ProfileId}", profile.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create profile: {ProfileId}", profile.Id);
                throw;
            }
        }

        public async Task UpdateProfileAsync(IdentityProfile profile)
        {
            if (profile == null) throw new ArgumentNullException(nameof(profile));

            try
            {
                // Serialize and encrypt the profile
                var profileJson = System.Text.Json.JsonSerializer.Serialize(profile);
                var profileBytes = Encoding.UTF8.GetBytes(profileJson);
                var encryptedData = await _securityService.EncryptAsync(profileBytes);

                // Calculate hash for integrity verification
                var hash = await _securityService.HashAsync(profileBytes);

                var profileData = new
                {
                    Id = profile.Id,
                    Name = profile.Name,
                    Description = profile.Description,
                    EncryptedData = encryptedData.CipherText,
                    LastModified = profile.LastModified.ToString("o"),
                    LastUsed = profile.LastUsed.ToString("o"),
                    IsActive = profile.IsActive ? 1 : 0,
                    Version = profile.Version,
                    Hash = hash
                };

                using var connection = new SqliteConnection(_connectionString);
                await connection.ExecuteAsync(
                    "UPDATE Profiles SET Name = @Name, Description = @Description, EncryptedData = @EncryptedData, LastModified = @LastModified, LastUsed = @LastUsed, IsActive = @IsActive, Version = @Version, Hash = @Hash WHERE Id = @Id",
                    profileData);

                _logger.LogInformation("Profile updated: {ProfileId}", profile.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update profile: {ProfileId}", profile.Id);
                throw;
            }
        }

        public async Task DeleteProfileAsync(string profileId)
        {
            if (string.IsNullOrEmpty(profileId)) throw new ArgumentNullException(nameof(profileId));

            try
            {
                using var connection = new SqliteConnection(_connectionString);
                await connection.ExecuteAsync("DELETE FROM Profiles WHERE Id = @Id", new { Id = profileId });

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
                using var connection = new SqliteConnection(_connectionString);
                var encryptedProfiles = await connection.QueryAsync<EncryptedProfileRecord>(
                    "SELECT Id, EncryptedData, Hash FROM Profiles ORDER BY LastUsed DESC");

                var profiles = new List<IdentityProfile>();

                foreach (var record in encryptedProfiles)
                {
                    try
                    {
                        var decryptedBytes = await _securityService.DecryptAsync(new EncryptedData
                        {
                            CipherText = record.EncryptedData,
                            Algorithm = "AES-256-GCM"
                        });

                        var profileJson = Encoding.UTF8.GetString(decryptedBytes);
                        var profile = System.Text.Json.JsonSerializer.Deserialize<IdentityProfile>(profileJson);

                        if (profile != null)
                        {
                            profiles.Add(profile);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to decrypt profile: {ProfileId}", record.Id);
                    }
                }

                return profiles;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve all profiles");
                throw;
            }
        }

        public async Task<IdentityProfile> GetProfileAsync(string profileId)
        {
            if (string.IsNullOrEmpty(profileId)) throw new ArgumentNullException(nameof(profileId));

            try
            {
                using var connection = new SqliteConnection(_connectionString);
                var record = await connection.QueryFirstOrDefaultAsync<EncryptedProfileRecord>(
                    "SELECT Id, EncryptedData, Hash FROM Profiles WHERE Id = @Id", new { Id = profileId });

                if (record == null)
                {
                    return null!;
                }

                var decryptedBytes = await _securityService.DecryptAsync(new EncryptedData
                {
                    CipherText = record.EncryptedData,
                    Algorithm = "AES-256-GCM"
                });

                var profileJson = Encoding.UTF8.GetString(decryptedBytes);
                var profile = System.Text.Json.JsonSerializer.Deserialize<IdentityProfile>(profileJson);

                return profile!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve profile: {ProfileId}", profileId);
                throw;
            }
        }

        public async Task<bool> ValidateProfileAsync(string profileId)
        {
            if (string.IsNullOrEmpty(profileId)) throw new ArgumentNullException(nameof(profileId));

            try
            {
                using var connection = new SqliteConnection(_connectionString);
                var record = await connection.QueryFirstOrDefaultAsync<EncryptedProfileRecord>(
                    "SELECT Id, EncryptedData, Hash FROM Profiles WHERE Id = @Id", new { Id = profileId });

                if (record == null)
                {
                    return false;
                }

                // Decrypt and verify integrity
                var decryptedBytes = await _securityService.DecryptAsync(new EncryptedData
                {
                    CipherText = record.EncryptedData,
                    Algorithm = "AES-256-GCM"
                });

                var calculatedHash = await _securityService.HashAsync(decryptedBytes);
                return calculatedHash == record.Hash;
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
                var profile = await GetProfileAsync(profileId);
                if (profile == null)
                {
                    throw new ArgumentException("Profile not found", nameof(profileId));
                }

                var profileJson = System.Text.Json.JsonSerializer.Serialize(profile);
                var profileBytes = Encoding.UTF8.GetBytes(profileJson);

                // Encrypt for export
                var encryptedData = await _securityService.EncryptAsync(profileBytes);
                return encryptedData.CipherText;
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
                // Decrypt imported data
                var decryptedBytes = await _securityService.DecryptAsync(new EncryptedData
                {
                    CipherText = profileData,
                    Algorithm = "AES-256-GCM"
                });

                var profileJson = Encoding.UTF8.GetString(decryptedBytes);
                var profile = System.Text.Json.JsonSerializer.Deserialize<IdentityProfile>(profileJson);

                if (profile == null)
                {
                    throw new InvalidOperationException("Invalid profile data");
                }

                // Generate new ID for imported profile
                profile.Id = Guid.NewGuid().ToString();
                profile.CreatedAt = DateTime.UtcNow;
                profile.LastModified = DateTime.UtcNow;
                profile.IsActive = false;

                await CreateProfileAsync(profile);
                return profile.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to import profile");
                throw;
            }
        }

        private class EncryptedProfileRecord
        {
            public string Id { get; set; } = string.Empty;
            public byte[] EncryptedData { get; set; } = Array.Empty<byte>();
            public string Hash { get; set; } = string.Empty;
        }
    }

    public interface IProfileDatabase
    {
        Task CreateProfileAsync(IdentityProfile profile);
        Task UpdateProfileAsync(IdentityProfile profile);
        Task DeleteProfileAsync(string profileId);
        Task<IEnumerable<IdentityProfile>> GetAllProfilesAsync();
        Task<IdentityProfile> GetProfileAsync(string profileId);
        Task<bool> ValidateProfileAsync(string profileId);
        Task<byte[]> ExportProfileAsync(string profileId);
        Task<string> ImportProfileAsync(byte[] profileData);
    }
}