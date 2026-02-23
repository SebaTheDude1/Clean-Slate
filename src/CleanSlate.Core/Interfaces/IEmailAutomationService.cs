using System;
using System.Threading.Tasks;
using CleanSlate.Core.Models;

namespace CleanSlate.Core.Interfaces
{
    /// <summary>
    /// Service for automated email lifecycle management and verification
    /// </summary>
    public interface IEmailAutomationService
    {
        /// <summary>
        /// Initialize the email automation service
        /// </summary>
        Task InitializeAsync();

        /// <summary>
        /// Configure email service provider
        /// </summary>
        /// <param name="provider">The email service provider configuration</param>
        Task ConfigureProviderAsync(EmailProvider provider);

        /// <summary>
        /// Generate a new catch-all email address
        /// </summary>
        /// <param name="domain">The catch-all domain</param>
        /// <returns>A new email address</returns>
        Task<string> GenerateEmailAsync(string domain);

        /// <summary>
        /// Monitor inbox for verification codes
        /// </summary>
        /// <param name="emailAddress">The email address to monitor</param>
        /// <param name="timeout">Optional timeout in milliseconds</param>
        Task<IEnumerable<EmailVerificationRecord>> MonitorInboxAsync(string emailAddress, int? timeout = null);

        /// <summary>
        /// Send test email
        /// </summary>
        /// <param name="to">Recipient email address</param>
        /// <param name="subject">Email subject</param>
        /// <param name="body">Email body</param>
        Task SendEmailAsync(string to, string subject, string body);

        /// <summary>
        /// Get email service status
        /// </summary>
        EmailServiceStatus GetStatus();

        /// <summary>
        /// Clean up email traces
        /// </summary>
        /// <param name="emailAddress">The email address to clean</param>
        Task CleanEmailTracesAsync(string emailAddress);

        /// <summary>
        /// Validate email address format
        /// </summary>
        /// <param name="emailAddress">The email address to validate</param>
        bool ValidateEmailFormat(string emailAddress);

        /// <summary>
        /// Get email verification history
        /// </summary>
        /// <param name="emailAddress">The email address</param>
        Task<IEnumerable<EmailVerificationRecord>> GetVerificationHistoryAsync(string emailAddress);
    }
}
