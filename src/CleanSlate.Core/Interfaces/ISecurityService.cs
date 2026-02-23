using System;
using System.Threading.Tasks;
using CleanSlate.Core.Models;

namespace CleanSlate.Core.Interfaces
{
    /// <summary>
    /// Service for enterprise-grade security and encryption
    /// </summary>
    public interface ISecurityService
    {
        /// <summary>
        /// Initialize the security service
        /// </summary>
        Task InitializeAsync();

        /// <summary>
        /// Encrypt data using AES-256
        /// </summary>
        /// <param name="data">The data to encrypt</param>
        /// <param name="key">Optional encryption key, auto-generated if null</param>
        Task<EncryptedData> EncryptAsync(byte[] data, byte[]? key = null);

        /// <summary>
        /// Decrypt data using AES-256
        /// </summary>
        /// <param name="encryptedData">The encrypted data</param>
        Task<byte[]> DecryptAsync(EncryptedData encryptedData);

        /// <summary>
        /// Hash data using SHA-256
        /// </summary>
        /// <param name="data">The data to hash</param>
        Task<string> HashAsync(byte[] data);

        /// <summary>
        /// Generate cryptographically secure random bytes
        /// </summary>
        /// <param name="length">The number of bytes to generate</param>
        byte[] GenerateRandomBytes(int length);

        /// <summary>
        /// Validate data integrity using HMAC
        /// </summary>
        /// <param name="data">The data to validate</param>
        /// <param name="signature">The HMAC signature</param>
        /// <param name="key">The secret key</param>
        bool ValidateHmac(byte[] data, byte[] signature, byte[] key);

        /// <summary>
        /// Securely erase sensitive data from memory
        /// </summary>
        /// <param name="data">The data to erase</param>
        void SecureErase(byte[] data);

        /// <summary>
        /// Get security audit log
        /// </summary>
        /// <param name="startTime">Start time for the audit</param>
        /// <param name="endTime">End time for the audit</param>
        Task<IEnumerable<SecurityEvent>> GetAuditLogAsync(DateTime startTime, DateTime endTime);

        /// <summary>
        /// Log security event
        /// </summary>
        /// <param name="event">The security event to log</param>
        Task LogSecurityEventAsync(SecurityEvent @event);

        /// <summary>
        /// Validate user permissions
        /// </summary>
        /// <param name="operation">The operation to validate</param>
        /// <param name="userId">The user identifier</param>
        Task<bool> ValidatePermissionsAsync(string operation, string userId);

        /// <summary>
        /// Generate secure session token
        /// </summary>
        /// <param name="userId">The user identifier</param>
        /// <param name="expiration">Token expiration time</param>
        Task<string> GenerateSessionTokenAsync(string userId, TimeSpan expiration);

        /// <summary>
        /// Validate session token
        /// </summary>
        /// <param name="token">The session token</param>
        Task<bool> ValidateSessionTokenAsync(string token);
    }
}
