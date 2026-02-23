using System;
using Bogus;
using CleanSlate.UI.Models;

namespace CleanSlate.UI.Services
{
    public static class PersonaGenerator
    {
        private static readonly string[] Devices = new[] { "Windows PC", "MacBook Pro", "Linux Desktop", "Chromebook" };
        private static readonly (int w, int h)[] Resolutions = new[] { (1920,1080), (1440,900), (1366,768), (1536,864), (1280,800) };

        public static IdentityProfile Generate()
        {
            var f = new Faker();
            var name = f.Name.FirstName();
            var last = f.Name.LastName();
            var full = $"{name} {last}";
            var email = f.Internet.Email(name, last).ToLowerInvariant();
            var device = f.PickRandom(Devices);
            var res = f.PickRandom(Resolutions);
            var ua = BuildUserAgent(device);
            var id = Guid.NewGuid().ToString("N");

            var profile = new IdentityProfile
            {
                Id = Guid.NewGuid().ToString("D"),
                Name = full,
                Email = email,
                DeviceId = id,
                UserAgent = ua,
                ScreenWidth = res.w,
                ScreenHeight = res.h,
                CreatedAt = DateTime.UtcNow
            };

            // DNA: a simple fingerprint string
            profile.DNA = BuildDNA(profile);
            return profile;
        }

        private static string BuildUserAgent(string device)
        {
            // Lightweight UA builder for testing — not intended to emulate or obfuscate real browsers
            if (device.Contains("Mac"))
                return "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/117.0.0.0 Safari/537.36";
            if (device.Contains("Linux"))
                return "Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/117.0.0.0 Safari/537.36";
            return "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/117.0.0.0 Safari/537.36";
        }

        private static string BuildDNA(IdentityProfile p)
        {
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{p.UserAgent}|{p.ScreenWidth}x{p.ScreenHeight}|{p.DeviceId}"));
        }
    }
}
