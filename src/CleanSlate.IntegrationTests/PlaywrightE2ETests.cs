using System;
using System.IO;
using System.Threading.Tasks;
using Xunit;
using CleanSlate.UI.Services;
using CleanSlate.UI.Models;

namespace CleanSlate.IntegrationTests
{
    public class PlaywrightE2ETests
    {
        [Fact]
        public async Task Playwright_SaveLoad_PlaywrightState_EndToEnd()
        {
            // Guard: run only when explicitly enabled to avoid launching browsers in CI/local runs
            if (Environment.GetEnvironmentVariable("RUN_PLAYWRIGHT_E2E") != "1")
                return;

            var vault = new IdentityVaultService();
            var profile = PersonaGenerator.Generate();
            var created = vault.CreateProfile(profile);

            var launcher = new LaunchService();
            await launcher.LaunchProfileAsync(created);

            // allow browser to start and any page scripts to run
            await Task.Delay(2000);

            await launcher.SaveProfileStateAsync(created.Id);

            var statePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "CleanSlateVault", created.Id, "playwright_state.json");
            Assert.True(File.Exists(statePath), "Expected playwright_state.json to exist after saving state");

            var content = File.ReadAllText(statePath);
            Assert.False(string.IsNullOrWhiteSpace(content));

            await launcher.CloseProfileAsync(created.Id);
            vault.DeleteProfile(created.Id);
        }
    }
}
