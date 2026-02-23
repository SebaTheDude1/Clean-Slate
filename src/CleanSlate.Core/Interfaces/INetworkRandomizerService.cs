using System;
using System.Threading.Tasks;
using CleanSlate.Core.Models;

namespace CleanSlate.Core.Interfaces
{
    /// <summary>
    /// Service for network identity randomization and management
    /// </summary>
    public interface INetworkRandomizerService
    {
        /// <summary>
        /// Initialize the network randomizer
        /// </summary>
        Task InitializeAsync();

        /// <summary>
        /// Rotate MAC address for a specific network adapter
        /// </summary>
        /// <param name="adapterName">The network adapter name</param>
        /// <param name="newMacAddress">Optional new MAC address, auto-generated if null</param>
        Task RotateMacAddressAsync(string adapterName, string? newMacAddress = null);

        /// <summary>
        /// Flush DNS cache
        /// </summary>
        Task FlushDnsAsync();

        /// <summary>
        /// Renew IP address lease
        /// </summary>
        Task RenewIpLeaseAsync();

        /// <summary>
        /// Disable network adapter
        /// </summary>
        /// <param name="adapterName">The network adapter name</param>
        Task DisableAdapterAsync(string adapterName);

        /// <summary>
        /// Enable network adapter
        /// </summary>
        /// <param name="adapterName">The network adapter name</param>
        Task EnableAdapterAsync(string adapterName);

        /// <summary>
        /// Get list of available network adapters
        /// </summary>
        Task<IEnumerable<NetworkAdapterInfo>> GetAdaptersAsync();

        /// <summary>
        /// Get current network state
        /// </summary>
        NetworkState GetCurrentState();

        /// <summary>
        /// Apply network randomization for current persona
        /// </summary>
        Task ApplyNetworkRandomizationAsync();

        /// <summary>
        /// Restore original network configuration
        /// </summary>
        Task RestoreOriginalNetworkAsync();
    }
}
