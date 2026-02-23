using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CleanSlate.Core.Models;

namespace CleanSlate.Core.Interfaces
{
    /// <summary>
    /// Service for comprehensive forensic cleanup and metadata purging
    /// </summary>
    public interface IForensicCleanupService
    {
        /// <summary>
        /// Initialize the forensic cleanup service
        /// </summary>
        Task InitializeAsync();

        /// <summary>
        /// Perform complete system sanitization
        /// </summary>
        Task SanitizeSystemAsync();

        /// <summary>
        /// Clean specific application traces
        /// </summary>
        /// <param name="applicationName">The application name to clean</param>
        Task CleanApplicationAsync(string applicationName);

        /// <summary>
        /// Clean registry traces
        /// </summary>
        Task CleanRegistryAsync();

        /// <summary>
        /// Clean file system metadata
        /// </summary>
        Task CleanFileSystemMetadataAsync();

        /// <summary>
        /// Clean MFT (Master File Table)
        /// </summary>
        Task CleanMftAsync();

        /// <summary>
        /// Clean USN Journal (Update Sequence Number)
        /// </summary>
        Task CleanUsnJournalAsync();

        /// <summary>
        /// Clean Volume Shadow Copies
        /// </summary>
        Task CleanVolumeShadowCopiesAsync();

        /// <summary>
        /// Clean browser traces
        /// </summary>
        Task CleanBrowserTracesAsync();

        /// <summary>
        /// Clean temporary files
        /// </summary>
        Task CleanTemporaryFilesAsync();

        /// <summary>
        /// Get cleanup progress
        /// </summary>
        CleanupProgress GetProgress();

        /// <summary>
        /// Get list of applications that can be cleaned
        /// </summary>
        Task<IEnumerable<ApplicationInfo>> GetCleanableApplicationsAsync();

        /// <summary>
        /// Validate cleanup effectiveness
        /// </summary>
        Task<CleanupValidationResult> ValidateCleanupAsync();
    }
}
