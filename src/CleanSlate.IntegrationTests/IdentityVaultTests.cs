using System;
using Xunit;
using CleanSlate.UI.Services;
using CleanSlate.UI.Models;

namespace CleanSlate.IntegrationTests
{
    public class IdentityVaultTests : IDisposable
    {
        private readonly IdentityVaultService _vault;

        public IdentityVaultTests()
        {
            _vault = new IdentityVaultService();
        }

        [Fact]
        public void CreateListDelete_ProfileLifecycle_Works()
        {
            // Generate a persona
            var p = CleanSlate.UI.Services.PersonaGenerator.Generate();

            // Ensure create succeeds
            var created = _vault.CreateProfile(p);
            Assert.False(string.IsNullOrEmpty(created.Id));
            Assert.False(string.IsNullOrEmpty(created.ProfilePath));

            // List contains the profile
            var list = _vault.ListProfiles();
            Assert.Contains(list, x => x.Id == created.Id);

            // Save cookies and load
            _vault.SaveProfileCookies(created.Id, "{\"cookie\":\"test\"}");
            var cookies = _vault.LoadProfileCookies(created.Id);
            Assert.NotNull(cookies);
            Assert.Contains("test", cookies);

            // Delete profile
            _vault.DeleteProfile(created.Id);
            var after = _vault.ListProfiles();
            Assert.DoesNotContain(after, x => x.Id == created.Id);
        }

        public void Dispose()
        {
            // noop - IdentityVaultService cleans up per-delete
        }
    }
}
