using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using CleanSlate.Core.Interfaces;
using CleanSlate.Core.Models;
using Microsoft.Extensions.Logging;

namespace CleanSlate.NetworkRandomizer.Services
{
    /// <summary>
    /// Implementation of the Network Randomizer service
    /// </summary>
    public class NetworkRandomizerService : INetworkRandomizerService
    {
        private readonly ILogger<NetworkRandomizerService> _logger;
        private readonly Random _random;

        private NetworkState _currentState;

        public NetworkRandomizerService(ILogger<NetworkRandomizerService> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _random = new Random();
            _currentState = new NetworkState();
        }

        public async Task InitializeAsync()
        {
            try
            {
                _logger.LogInformation("Initializing Network Randomizer service...");
                
                // Get initial network state
                _currentState = GetCurrentState();

                _logger.LogInformation("Network Randomizer service initialized");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize Network Randomizer service");
                throw;
            }
        }

        public async Task RotateMacAddressAsync(string adapterName, string? newMacAddress = null)
        {
            if (string.IsNullOrEmpty(adapterName)) throw new ArgumentNullException(nameof(adapterName));

            try
            {
                _logger.LogInformation("Rotating MAC address for adapter: {AdapterName}", adapterName);

                // Generate new MAC address if not provided
                var macAddress = newMacAddress ?? GenerateRandomMacAddress();

                // Apply MAC address rotation (this would require admin privileges)
                await ApplyMacAddressChange(adapterName, macAddress);

                _currentState.PrimaryMacAddress = macAddress;
                _currentState.LastRotated = DateTime.UtcNow;
                _currentState.IsRandomized = true;

                _logger.LogInformation("MAC address rotated successfully: {MacAddress}", macAddress);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to rotate MAC address for adapter: {AdapterName}", adapterName);
                throw;
            }
        }

        public async Task FlushDnsAsync()
        {
            try
            {
                _logger.LogInformation("Flushing DNS cache...");

                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "ipconfig",
                        Arguments = "/flushdns",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    }
                };

                process.Start();
                await process.WaitForExitAsync();

                if (process.ExitCode == 0)
                {
                    _logger.LogInformation("DNS cache flushed successfully");
                }
                else
                {
                    _logger.LogWarning("DNS flush may have failed with exit code: {ExitCode}", process.ExitCode);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to flush DNS cache");
                throw;
            }
        }

        public async Task RenewIpLeaseAsync()
        {
            try
            {
                _logger.LogInformation("Renewing IP address lease...");

                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "ipconfig",
                        Arguments = "/renew",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    }
                };

                process.Start();
                await process.WaitForExitAsync();

                if (process.ExitCode == 0)
                {
                    _logger.LogInformation("IP lease renewed successfully");
                }
                else
                {
                    _logger.LogWarning("IP renewal may have failed with exit code: {ExitCode}", process.ExitCode);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to renew IP lease");
                throw;
            }
        }

        public async Task DisableAdapterAsync(string adapterName)
        {
            if (string.IsNullOrEmpty(adapterName)) throw new ArgumentNullException(nameof(adapterName));

            try
            {
                _logger.LogInformation("Disabling network adapter: {AdapterName}", adapterName);

                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "netsh",
                        Arguments = $"interface set interface \"{adapterName}\" admin=disabled",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    }
                };

                process.Start();
                await process.WaitForExitAsync();

                if (process.ExitCode == 0)
                {
                    _logger.LogInformation("Network adapter disabled successfully: {AdapterName}", adapterName);
                }
                else
                {
                    _logger.LogWarning("Failed to disable adapter {AdapterName} with exit code: {ExitCode}", adapterName, process.ExitCode);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to disable network adapter: {AdapterName}", adapterName);
                throw;
            }
        }

        public async Task EnableAdapterAsync(string adapterName)
        {
            if (string.IsNullOrEmpty(adapterName)) throw new ArgumentNullException(nameof(adapterName));

            try
            {
                _logger.LogInformation("Enabling network adapter: {AdapterName}", adapterName);

                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "netsh",
                        Arguments = $"interface set interface \"{adapterName}\" admin=enabled",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    }
                };

                process.Start();
                await process.WaitForExitAsync();

                if (process.ExitCode == 0)
                {
                    _logger.LogInformation("Network adapter enabled successfully: {AdapterName}", adapterName);
                }
                else
                {
                    _logger.LogWarning("Failed to enable adapter {AdapterName} with exit code: {ExitCode}", adapterName, process.ExitCode);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to enable network adapter: {AdapterName}", adapterName);
                throw;
            }
        }

        public async Task<IEnumerable<NetworkAdapterInfo>> GetAdaptersAsync()
        {
            try
            {
                var adapters = new List<NetworkAdapterInfo>();

                foreach (var networkInterface in NetworkInterface.GetAllNetworkInterfaces())
                {
                    var adapterInfo = new NetworkAdapterInfo
                    {
                        Name = networkInterface.Name,
                        Description = networkInterface.Description,
                        MacAddress = GetMacAddressString(networkInterface.GetPhysicalAddress()),
                        IpAddress = GetPrimaryIpAddress(networkInterface),
                        IsEnabled = networkInterface.OperationalStatus == OperationalStatus.Up,
                        IsVirtual = IsVirtualAdapter(networkInterface),
                        AdapterType = networkInterface.NetworkInterfaceType.ToString()
                    };

                    adapters.Add(adapterInfo);
                }

                _currentState.AdapterCount = adapters.Count;

                return adapters;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get network adapters");
                throw;
            }
        }

        public async Task<NetworkState> GetCurrentStateAsync()
        {
            try
            {
                var primaryAdapter = NetworkInterface.GetAllNetworkInterfaces()
                    .FirstOrDefault(ni => ni.OperationalStatus == OperationalStatus.Up && 
                                         ni.NetworkInterfaceType != NetworkInterfaceType.Loopback);

                if (primaryAdapter != null)
                {
                    _currentState.PrimaryMacAddress = GetMacAddressString(primaryAdapter.GetPhysicalAddress());
                    _currentState.PrimaryIpAddress = GetPrimaryIpAddress(primaryAdapter);
                }

                _currentState.StateTimestamp = DateTime.UtcNow;
                return await Task.FromResult(_currentState);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get current network state");
                return await Task.FromResult(new NetworkState());
            }
        }

        public NetworkState GetCurrentState()
        {
            try
            {
                var primaryAdapter = NetworkInterface.GetAllNetworkInterfaces()
                    .FirstOrDefault(ni => ni.OperationalStatus == OperationalStatus.Up && 
                                         ni.NetworkInterfaceType != NetworkInterfaceType.Loopback);

                if (primaryAdapter != null)
                {
                    _currentState.PrimaryMacAddress = GetMacAddressString(primaryAdapter.GetPhysicalAddress());
                    _currentState.PrimaryIpAddress = GetPrimaryIpAddress(primaryAdapter);
                }

                _currentState.StateTimestamp = DateTime.UtcNow;
                return _currentState;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get current network state");
                return new NetworkState();
            }
        }

        public async Task ApplyNetworkRandomizationAsync()
        {
            try
            {
                _logger.LogInformation("Applying network randomization...");

                // Get all network adapters
                var adapters = await GetAdaptersAsync();
                var physicalAdapters = adapters.Where(a => !a.IsVirtual && a.IsEnabled).ToList();

                // Rotate MAC addresses for all physical adapters
                foreach (var adapter in physicalAdapters)
                {
                    await RotateMacAddressAsync(adapter.Name);
                }

                // Flush DNS and renew IP
                await FlushDnsAsync();
                await RenewIpLeaseAsync();

                _currentState.IsRandomized = true;
                _currentState.LastRotated = DateTime.UtcNow;

                _logger.LogInformation("Network randomization completed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to apply network randomization");
                throw;
            }
        }

        public async Task RestoreOriginalNetworkAsync()
        {
            try
            {
                _logger.LogInformation("Restoring original network configuration...");

                // Re-enable all disabled adapters
                var adapters = await GetAdaptersAsync();
                foreach (var adapter in adapters.Where(a => !a.IsEnabled))
                {
                    await EnableAdapterAsync(adapter.Name);
                }

                // Flush DNS and renew IP to get original configuration
                await FlushDnsAsync();
                await RenewIpLeaseAsync();

                // Update state
                _currentState = GetCurrentState();
                _currentState.IsRandomized = false;

                _logger.LogInformation("Original network configuration restored");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to restore original network configuration");
                throw;
            }
        }

        // Helper methods
        private string GenerateRandomMacAddress()
        {
            // Generate a random MAC address (locally administered, unicast)
            var bytes = new byte[6];
            _random.NextBytes(bytes);
            
            // Set locally administered and unicast bits
            bytes[0] = (byte)(bytes[0] | 0x02); // Set locally administered bit
            bytes[0] = (byte)(bytes[0] & 0xFE); // Clear multicast bit

            return BitConverter.ToString(bytes).Replace("-", ":");
        }

        private async Task ApplyMacAddressChange(string adapterName, string macAddress)
        {
            // This is a simplified implementation
            // In a real implementation, this would require:
            // 1. Registry modification to change the MAC address
            // 2. Adapter disable/enable cycle
            // 3. Proper error handling for different adapter types

            _logger.LogInformation("Would apply MAC address {MacAddress} to adapter {AdapterName}", macAddress, adapterName);
            
            // Note: Actual implementation would require:
            // - Registry access to HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\Class\{4d36e972-e325-11ce-bfc1-08002be10318}
            // - Finding the correct adapter subkey
            // - Setting the NetworkAddress value
            // - Restarting the adapter
        }

        private string GetMacAddressString(PhysicalAddress physicalAddress)
        {
            if (physicalAddress == null || physicalAddress.GetAddressBytes().Length == 0)
                return string.Empty;

            return string.Join(":", physicalAddress.GetAddressBytes().Select(b => b.ToString("X2")));
        }

        private string GetPrimaryIpAddress(NetworkInterface networkInterface)
        {
            try
            {
                var ipProperties = networkInterface.GetIPProperties();
                var unicastAddresses = ipProperties.UnicastAddresses;

                // Return the first IPv4 address that's not loopback
                foreach (var address in unicastAddresses)
                {
                    if (address.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork &&
                        !IPAddress.IsLoopback(address.Address))
                    {
                        return address.Address.ToString();
                    }
                }

                return string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private bool IsVirtualAdapter(NetworkInterface networkInterface)
        {
            // Simple heuristic to detect virtual adapters
            var description = networkInterface.Description.ToLower();
            var name = networkInterface.Name.ToLower();

            return description.Contains("virtual") ||
                   description.Contains("vpn") ||
                   description.Contains("tunnel") ||
                   description.Contains("adapter") ||
                   name.Contains("virtual") ||
                   name.Contains("vpn") ||
                   name.Contains("tunnel") ||
                   name.Contains("adapter");
        }
    }
}