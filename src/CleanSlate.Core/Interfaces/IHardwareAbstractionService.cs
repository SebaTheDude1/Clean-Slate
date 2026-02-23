using System;
using System.Threading.Tasks;
using CleanSlate.Core.Models;

namespace CleanSlate.Core.Interfaces
{
    /// <summary>
    /// Service for kernel-level hardware abstraction and spoofing
    /// </summary>
    public interface IHardwareAbstractionService
    {
        /// <summary>
        /// Initialize the hardware abstraction layer
        /// </summary>
        Task InitializeAsync();

        /// <summary>
        /// Generate spoofed hardware identifiers for a persona
        /// </summary>
        /// <param name="personaId">The persona identifier</param>
        Task GenerateSpoofedIdsAsync(string personaId);

        /// <summary>
        /// Apply hardware spoofing for the current persona
        /// </summary>
        Task ApplyHardwareSpoofingAsync();

        /// <summary>
        /// Restore original hardware identifiers
        /// </summary>
        Task RestoreOriginalIdsAsync();

        /// <summary>
        /// Check if hardware abstraction is active
        /// </summary>
        bool IsAbstractionActive { get; }

        /// <summary>
        /// Get current spoofed hardware state
        /// </summary>
        HardwareState GetCurrentState();
    }
}
