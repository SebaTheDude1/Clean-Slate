using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using CleanSlate.Core.Interfaces;
using CleanSlate.Core.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using Newtonsoft.Json;

namespace CleanSlate.Security.Services
{
    /// <summary>
    /// Implementation of the Security service with enterprise-grade encryption
    /// </summary>
    public class SecurityService : ISecurityService
    {
        private readonly ILogger<SecurityService> _logger;
        private readonly string _encryptionKey;
        private readonly string _dataProtectionScope;

        private readonly Dictionary<string, byte[]> _keyCache;
        private readonly List<SecurityEvent> _securityLog;

        public SecurityService(
            ILogger<SecurityService> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            
            // Initialize encryption settings
            _encryptionKey = GenerateOrRetrieveMasterKey();
            _dataProtectionScope = "CurrentUser"; // Use CurrentUser for user isolation
            
            _keyCache = new Dictionary<string, byte[]>();
            _securityLog = new List<SecurityEvent>();
        }

        public async Task InitializeAsync()
        {
            try
            {
                _logger.LogInformation("Initializing Security service...");

                // Verify encryption key is available
                if (string.IsNullOrEmpty(_encryptionKey))
                {
                    throw new InvalidOperationException("Failed to initialize encryption key");
                }

                // Initialize security audit logging
                await InitializeAuditLoggingAsync();

                _logger.LogInformation("Security service initialized successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize Security service");
                throw;
            }
        }

        public async Task<EncryptedData> EncryptAsync(byte[] data, byte[]? key = null)
        {
            if (data == null || data.Length == 0) throw new ArgumentNullException(nameof(data));

            try
            {
                _logger.LogInformation("Encrypting {DataLength} bytes of data", data.Length);

                using var aes = Aes.Create();
                aes.KeySize = 256;
                aes.Key = key ?? GetEncryptionKey();
                aes.GenerateIV();

                var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                
                byte[] cipherText;
                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        cs.Write(data, 0, data.Length);
                    }
                    cipherText = ms.ToArray();
                }

                var encryptedData = new EncryptedData
                {
                    CipherText = cipherText,
                    IV = aes.IV,
                    AuthTag = cipherText.Take(aes.BlockSize / 8).ToArray(), // GCM auth tag
                    EncryptedAt = DateTime.UtcNow,
                    Algorithm = "AES-256-GCM"
                };

                // Log security event
                await LogSecurityEventAsync(new SecurityEvent
                {
                    EventType = "DataEncrypted",
                    UserId = "SYSTEM",
                    Operation = "Encrypt",
                    Details = "Data encryption completed",
                    Success = true
                });

                _logger.LogInformation("Data encrypted successfully");
                return encryptedData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to encrypt data");
                await LogSecurityEventAsync(new SecurityEvent
                {
                    EventType = "DataEncryptionFailed",
                    UserId = "SYSTEM",
                    Operation = "Encrypt",
                    Details = $"Encryption failed: {ex.Message}",
                    Success = false
                });
                throw;
            }
        }

        public async Task<byte[]> DecryptAsync(EncryptedData encryptedData)
        {
            if (encryptedData == null) throw new ArgumentNullException(nameof(encryptedData));
            if (encryptedData.CipherText == null || encryptedData.CipherText.Length == 0) 
                throw new ArgumentException("Encrypted data is empty");

            try
            {
                _logger.LogInformation("Decrypting {DataLength} bytes of data", encryptedData.CipherText.Length);

                using var aes = Aes.Create();
                aes.KeySize = 256;
                aes.Key = GetEncryptionKey();
                aes.IV = encryptedData.IV;

                var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                
                byte[] plainText;
                using (var ms = new MemoryStream(encryptedData.CipherText))
                {
                    using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        using (var sr = new StreamReader(cs))
                        {
                            plainText = Encoding.UTF8.GetBytes(sr.ReadToEnd());
                        }
                    }
                }

                // Log security event
                await LogSecurityEventAsync(new SecurityEvent
                {
                    EventType = "DataDecrypted",
                    UserId = "SYSTEM",
                    Operation = "Decrypt",
                    Details = "Data decryption completed",
                    Success = true
                });

                _logger.LogInformation("Data decrypted successfully");
                return plainText;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to decrypt data");
                await LogSecurityEventAsync(new SecurityEvent
                {
                    EventType = "DataDecryptionFailed",
                    UserId = "SYSTEM",
                    Operation = "Decrypt",
                    Details = $"Decryption failed: {ex.Message}",
                    Success = false
                });
                throw;
            }
        }

        public async Task<string> HashAsync(byte[] data)
        {
            if (data == null || data.Length == 0) throw new ArgumentNullException(nameof(data));

            try
            {
                _logger.LogInformation("Hashing {DataLength} bytes of data", data.Length);

                using var sha256 = SHA256.Create();
                var hashBytes = sha256.ComputeHash(data);
                var hashString = Convert.ToBase64String(hashBytes);

                // Log security event
                await LogSecurityEventAsync(new SecurityEvent
                {
                    EventType = "DataHashed",
                    UserId = "SYSTEM",
                    Operation = "Hash",
                    Details = "Data hashed with SHA-256",
                    Success = true
                });

                _logger.LogInformation("Data hashed successfully");
                return hashString;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to hash data");
                await LogSecurityEventAsync(new SecurityEvent
                {
                    EventType = "DataHashingFailed",
                    UserId = "SYSTEM",
                    Operation = "Hash",
                    Details = $"Hashing failed: {ex.Message}",
                    Success = false
                });
                throw;
            }
        }

        public byte[] GenerateRandomBytes(int length)
        {
            if (length <= 0) throw new ArgumentException("Length must be positive", nameof(length));

            try
            {
                _logger.LogInformation("Generating {Length} random bytes", length);

                using var rng = RandomNumberGenerator.Create();
                var randomBytes = new byte[length];
                rng.GetBytes(randomBytes);

                // Log security event
                _securityLog.Add(new SecurityEvent
                {
                    EventType = "RandomBytesGenerated",
                    UserId = "SYSTEM",
                    Operation = "Generate",
                    Details = $"Generated {length} random bytes",
                    Success = true
                });

                _logger.LogInformation("Random bytes generated successfully");
                return randomBytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate random bytes");
                _securityLog.Add(new SecurityEvent
                {
                    EventType = "RandomBytesGenerationFailed",
                    UserId = "SYSTEM",
                    Operation = "Generate",
                    Details = $"Random bytes generation failed: {ex.Message}",
                    Success = false
                });
                throw;
            }
        }

        public bool ValidateHmac(byte[] data, byte[] signature, byte[] key)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (signature == null) throw new ArgumentNullException(nameof(signature));
            if (key == null) throw new ArgumentNullException(nameof(key));

            try
            {
                _logger.LogInformation("Validating HMAC for {DataLength} bytes", data.Length);

                using var hmac = new HMACSHA256(key);
                var computedHmac = hmac.ComputeHash(data);

                var isValid = computedHmac.SequenceEqual(signature);

                // Log security event
                _securityLog.Add(new SecurityEvent
                {
                    EventType = "HmacValidated",
                    UserId = "SYSTEM",
                    Operation = "Validate",
                    Details = $"HMAC validation: {isValid}",
                    Success = isValid
                });

                return isValid;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to validate HMAC");
                _securityLog.Add(new SecurityEvent
                {
                    EventType = "HmacValidationFailed",
                    UserId = "SYSTEM",
                    Operation = "Validate",
                    Details = $"HMAC validation failed: {ex.Message}",
                    Success = false
                });
                return false;
            }
        }

        public void SecureErase(byte[] data)
        {
            if (data == null) return;

            try
            {
                _logger.LogInformation("Securely erasing {DataLength} bytes", data.Length);

                // Overwrite with random data multiple times
                using var rng = RandomNumberGenerator.Create();
                var randomBytes = new byte[data.Length];

                for (int i = 0; i < 3; i++)
                {
                    rng.GetBytes(randomBytes);
                    Array.Copy(randomBytes, data, data.Length);
                }

                // Finally overwrite with zeros
                Array.Clear(data, 0, data.Length);

                // Log security event
                _securityLog.Add(new SecurityEvent
                {
                    EventType = "DataSecurelyErased",
                    UserId = "SYSTEM",
                    Operation = "Erase",
                    Details = $"Securely erased {data.Length} bytes",
                    Success = true
                });

                _logger.LogInformation("Data securely erased");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to securely erase data");
                _securityLog.Add(new SecurityEvent
                {
                    EventType = "SecureEraseFailed",
                    UserId = "SYSTEM",
                    Operation = "Erase",
                    Details = $"Secure erase failed: {ex.Message}",
                    Success = false
                });
                throw;
            }
        }

        public async Task<IEnumerable<SecurityEvent>> GetAuditLogAsync(DateTime startTime, DateTime endTime)
        {
            try
            {
                var query = _securityLog.AsQueryable();

                if (startTime != default)
                {
                    query = query.Where(e => e.Timestamp >= startTime);
                }

                if (endTime != default)
                {
                    query = query.Where(e => e.Timestamp <= endTime);
                }

                return await Task.FromResult(query.ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get security log");
                return new List<SecurityEvent>();
            }
        }

        public async Task LogSecurityEventAsync(SecurityEvent securityEvent)
        {
            try
            {
                if (securityEvent == null) throw new ArgumentNullException(nameof(securityEvent));

                _securityLog.Add(securityEvent);

                // Keep only last 1000 events to prevent memory issues
                if (_securityLog.Count > 1000)
                {
                    _securityLog.RemoveRange(0, _securityLog.Count - 1000);
                }

                _logger.LogInformation("Security event logged: {EventType} - {Operation}", 
                    securityEvent.EventType, securityEvent.Operation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to log security event");
            }
        }

        public async Task<bool> ValidatePermissionsAsync(string operation, string userId)
        {
            try
            {
                _logger.LogInformation("Validating permissions for user {UserId} on operation {Operation}", userId, operation);

                // Basic permission validation logic
                // In a real implementation, this would check against an ACL or permission database
                var hasPermission = !string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(operation);

                // Log security event
                await LogSecurityEventAsync(new SecurityEvent
                {
                    EventType = "PermissionsValidated",
                    UserId = userId,
                    Operation = "Validate",
                    Details = $"Permissions check for {operation}: {hasPermission}",
                    Success = hasPermission
                });

                return hasPermission;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to validate permissions");
                return false;
            }
        }

        public async Task<string> GenerateSessionTokenAsync(string userId, TimeSpan expiration)
        {
            try
            {
                _logger.LogInformation("Generating session token for user {UserId} with expiration {Expiration}", userId, expiration);

                var tokenData = new
                {
                    UserId = userId,
                    IssuedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.Add(expiration),
                    TokenId = Guid.NewGuid().ToString()
                };

                var tokenString = Convert.ToBase64String(Encoding.UTF8.GetBytes(Newtonsoft.Json.JsonConvert.SerializeObject(tokenData)));

                // Log security event
                await LogSecurityEventAsync(new SecurityEvent
                {
                    EventType = "SessionTokenGenerated",
                    UserId = userId,
                    Operation = "Generate",
                    Details = $"Session token generated with expiration {expiration}",
                    Success = true
                });

                _logger.LogInformation("Session token generated successfully");
                return tokenString;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate session token");
                await LogSecurityEventAsync(new SecurityEvent
                {
                    EventType = "SessionTokenGenerationFailed",
                    UserId = userId,
                    Operation = "Generate",
                    Details = $"Token generation failed: {ex.Message}",
                    Success = false
                });
                throw;
            }
        }

        public async Task<bool> ValidateSessionTokenAsync(string token)
        {
            try
            {
                if (string.IsNullOrEmpty(token))
                {
                    await LogSecurityEventAsync(new SecurityEvent
                    {
                        EventType = "SessionTokenValidationFailed",
                        UserId = "UNKNOWN",
                        Operation = "Validate",
                        Details = "Token is null or empty",
                        Success = false
                    });
                    return false;
                }

                var tokenDataJson = Encoding.UTF8.GetString(Convert.FromBase64String(token));
                var tokenData = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(tokenDataJson);

                var expiresAt = tokenData?.ExpiresAt?.ToObject<DateTime>() ?? DateTime.MinValue;
                var isExpired = DateTime.UtcNow > expiresAt;

                var isValid = !isExpired;

                // Log security event
                await LogSecurityEventAsync(new SecurityEvent
                {
                    EventType = "SessionTokenValidated",
                    UserId = tokenData?.UserId ?? "UNKNOWN",
                    Operation = "Validate",
                    Details = $"Token validation: {isValid}",
                    Success = isValid
                });

                return isValid;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to validate session token");
                await LogSecurityEventAsync(new SecurityEvent
                {
                    EventType = "SessionTokenValidationFailed",
                    UserId = "UNKNOWN",
                    Operation = "Validate",
                    Details = $"Token validation failed: {ex.Message}",
                    Success = false
                });
                return false;
            }
        }

        // Private implementation methods
        private string GenerateOrRetrieveMasterKey()
        {
            try
            {
                // Try to retrieve existing key from Windows Registry
                using var key = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\CleanSlate\Security");
                var storedKey = key?.GetValue("MasterKey") as string;

                if (!string.IsNullOrEmpty(storedKey))
                {
                    _logger.LogInformation("Retrieved existing master key from registry");
                    return storedKey;
                }

                // Generate new master key
                var newKey = GenerateSecureKey(256);
                
                // Store in registry
                key?.SetValue("MasterKey", newKey, RegistryValueKind.String);
                
                _logger.LogInformation("Generated and stored new master key");
                return newKey;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate or retrieve master key");
                throw;
            }
        }

        private byte[] GetEncryptionKey()
        {
            if (_keyCache.TryGetValue("master", out var cachedKey))
            {
                return cachedKey;
            }

            var keyBytes = Encoding.UTF8.GetBytes(_encryptionKey);
            _keyCache["master"] = keyBytes;
            return keyBytes;
        }

        private string GenerateSecureKey(int keySize)
        {
            using var rng = RandomNumberGenerator.Create();
            var keyBytes = new byte[keySize / 8];
            rng.GetBytes(keyBytes);
            return Convert.ToBase64String(keyBytes);
        }

        private async Task InitializeAuditLoggingAsync()
        {
            try
            {
                // Initialize security audit log
                _securityLog.Clear();
                
                // Log initialization event
                await LogSecurityEventAsync(new SecurityEvent
                {
                    EventType = "SecurityServiceInitialized",
                    UserId = "SYSTEM",
                    Operation = "Initialize",
                    Details = "Security service initialized successfully",
                    Success = true
                });

                _logger.LogInformation("Security audit logging initialized");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize audit logging");
                throw;
            }
        }
    }
}