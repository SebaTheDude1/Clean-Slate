using System;
using System.Threading.Tasks;
using CleanSlate.UI.Models;
using Microsoft.Extensions.Logging;

namespace CleanSlate.UI.Services
{
    public class LaunchService
    {
        private readonly ILogger<LaunchService>? _logger;
        private readonly IdentityVaultService _vault;

        // keep active sessions alive so Playwright and contexts are not disposed immediately
        private readonly System.Collections.Concurrent.ConcurrentDictionary<string, (Microsoft.Playwright.IPlaywright playwright, Microsoft.Playwright.IBrowserContext context)> _sessions
            = new System.Collections.Concurrent.ConcurrentDictionary<string, (Microsoft.Playwright.IPlaywright, Microsoft.Playwright.IBrowserContext)>();

        public LaunchService(ILogger<LaunchService>? logger = null)
        {
            _logger = logger;
            try
            {
                _vault = Prism.Ioc.ContainerLocator.Container.Resolve(typeof(IdentityVaultService)) as IdentityVaultService ?? new IdentityVaultService();
            }
            catch
            {
                _vault = new IdentityVaultService();
            }
        }

        // Launch a headed browser using Playwright in a persistent context tied to the profile folder.
        // This method imports any saved cookies/localStorage for the profile after launching.
        public async Task LaunchProfileAsync(IdentityProfile profile, string? proxy = null)
        {
            try
            {
                try
                {
                    var playwright = await Microsoft.Playwright.Playwright.CreateAsync();
                    var options = new Microsoft.Playwright.BrowserTypeLaunchPersistentContextOptions
                    {
                        Headless = false,
                        UserAgent = profile.UserAgent,
                        ViewportSize = new Microsoft.Playwright.ViewportSize { Width = profile.ScreenWidth, Height = profile.ScreenHeight }
                    };
                    if (!string.IsNullOrEmpty(proxy))
                    {
                        options.Proxy = new Microsoft.Playwright.Proxy { Server = proxy };
                    }

                    var ctx = await playwright.Chromium.LaunchPersistentContextAsync(profile.ProfilePath, options);

                    // Try to import saved cookies/localStorage (best-effort)
                    try
                    {
                        await _vault.LoadPlaywrightStateAsync(profile.Id, ctx);
                    }
                    catch { }

                    _sessions[profile.Id] = (playwright, ctx);
                }
                catch (Exception px)
                {
                    _logger?.LogWarning(px, "Playwright launch failed; ensure Playwright is installed and browsers are available.");
                    System.Windows.MessageBox.Show($"Unable to launch browser: {px.Message}", "Launch Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Unhandled error in LaunchProfileAsync");
            }
        }

        public async Task SaveProfileStateAsync(string profileId)
        {
            if (_sessions.TryGetValue(profileId, out var entry))
            {
                try
                {
                    await _vault.SavePlaywrightStateAsync(profileId, entry.context);
                }
                catch { }
            }
        }

        public async Task<Microsoft.Playwright.IBrowserContext?> GetOrCreateContextAsync(IdentityProfile profile, string? proxy = null)
        {
            try
            {
                if (_sessions.TryGetValue(profile.Id, out var entry))
                    return entry.context;

                await LaunchProfileAsync(profile, proxy);

                if (_sessions.TryGetValue(profile.Id, out var entry2))
                    return entry2.context;

                return null;
            }
            catch
            {
                return null;
            }
        }

        public async Task CloseProfileAsync(string profileId)
        {
            if (_sessions.TryRemove(profileId, out var entry))
            {
                try
                {
                    // save state before closing
                    try { await _vault.SavePlaywrightStateAsync(profileId, entry.context); } catch { }
                    await entry.context.CloseAsync();
                }
                catch { }
                try { entry.playwright.Dispose(); } catch { }
            }
        }
    }
}
