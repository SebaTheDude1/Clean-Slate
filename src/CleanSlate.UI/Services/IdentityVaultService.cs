using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.Playwright;
using CleanSlate.UI.Models;

namespace CleanSlate.UI.Services
{
    public class IdentityVaultService
    {
        private readonly string _vaultFolder;
        private readonly string _dbPath;

        public IdentityVaultService()
        {
            var baseFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "CleanSlateVault");
            Directory.CreateDirectory(baseFolder);
            _vaultFolder = baseFolder;
            _dbPath = Path.Combine(_vaultFolder, "vault.db");
            EnsureDatabase();
        }

        private void EnsureDatabase()
        {
            if (!File.Exists(_dbPath))
            {
                using var conn = new SqliteConnection($"Data Source={_dbPath}");
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Profiles (
                        Id TEXT PRIMARY KEY,
                        Name TEXT,
                        Email TEXT,
                        DeviceId TEXT,
                        UserAgent TEXT,
                        ScreenWidth INTEGER,
                        ScreenHeight INTEGER,
                        ProfilePath TEXT,
                        DNA TEXT,
                        CreatedAt TEXT
                    );";
                cmd.ExecuteNonQuery();
            }
        }

        public IEnumerable<IdentityProfile> ListProfiles()
        {
            var list = new List<IdentityProfile>();
            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id,Name,Email,DeviceId,UserAgent,ScreenWidth,ScreenHeight,ProfilePath,DNA,CreatedAt FROM Profiles ORDER BY CreatedAt DESC";
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                var p = new IdentityProfile
                {
                    Id = rdr.GetString(0),
                    Name = rdr.GetString(1),
                    Email = rdr.GetString(2),
                    DeviceId = rdr.GetString(3),
                    UserAgent = rdr.GetString(4),
                    ScreenWidth = rdr.GetInt32(5),
                    ScreenHeight = rdr.GetInt32(6),
                    ProfilePath = rdr.IsDBNull(7) ? string.Empty : rdr.GetString(7),
                    DNA = rdr.IsDBNull(8) ? string.Empty : rdr.GetString(8),
                    CreatedAt = DateTime.Parse(rdr.GetString(9))
                };
                list.Add(p);
            }
            return list;
        }

        public IdentityProfile CreateProfile(IdentityProfile profile)
        {
            // create per-profile folder
            var folder = Path.Combine(_vaultFolder, profile.Id);
            Directory.CreateDirectory(folder);
            profile.ProfilePath = folder;

            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Profiles (Id,Name,Email,DeviceId,UserAgent,ScreenWidth,ScreenHeight,ProfilePath,DNA,CreatedAt)
                                VALUES ($id,$name,$email,$deviceId,$ua,$w,$h,$path,$dna,$created)";
            cmd.Parameters.AddWithValue("$id", profile.Id);
            cmd.Parameters.AddWithValue("$name", profile.Name);
            cmd.Parameters.AddWithValue("$email", profile.Email);
            cmd.Parameters.AddWithValue("$deviceId", profile.DeviceId);
            cmd.Parameters.AddWithValue("$ua", profile.UserAgent);
            cmd.Parameters.AddWithValue("$w", profile.ScreenWidth);
            cmd.Parameters.AddWithValue("$h", profile.ScreenHeight);
            cmd.Parameters.AddWithValue("$path", profile.ProfilePath);
            cmd.Parameters.AddWithValue("$dna", profile.DNA);
            cmd.Parameters.AddWithValue("$created", profile.CreatedAt.ToString("o"));
            cmd.ExecuteNonQuery();

            return profile;
        }

        public void DeleteProfile(string id)
        {
            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Profiles WHERE Id = $id";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();

            var folder = Path.Combine(_vaultFolder, id);
            try { if (Directory.Exists(folder)) Directory.Delete(folder, true); } catch { }
        }

        // Cookie/session helpers — save and load Playwright context state (cookies + localStorage)
        public async Task SavePlaywrightStateAsync(string profileId, IBrowserContext context)
        {
            var folder = Path.Combine(_vaultFolder, profileId);
            Directory.CreateDirectory(folder);

            var cookies = await context.CookiesAsync();

            // Read localStorage from any open page, or create a temporary page
            IPage page = context.Pages.FirstOrDefault() ?? await context.NewPageAsync();
            string localJson = "{}";
            try
            {
                localJson = await page.EvaluateAsync<string>("() => JSON.stringify(Object.assign({}, window.localStorage))");
            }
            catch { }

            JsonElement localElement;
            try
            {
                if (string.IsNullOrWhiteSpace(localJson))
                {
                    localElement = JsonDocument.Parse("{}").RootElement;
                }
                else
                {
                    localElement = JsonSerializer.Deserialize<JsonElement>(localJson);
                }
            }
            catch
            {
                localElement = JsonDocument.Parse("{}").RootElement;
            }

            var state = new
            {
                cookies = cookies,
                localStorage = localElement
            };

            var outPath = Path.Combine(folder, "playwright_state.json");
            var opts = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(outPath, JsonSerializer.Serialize(state, opts));
        }

        public async Task LoadPlaywrightStateAsync(string profileId, IBrowserContext context)
        {
            var path = Path.Combine(_vaultFolder, profileId, "playwright_state.json");
            if (!File.Exists(path)) return;

            try
            {
                var text = File.ReadAllText(path);
                using var doc = JsonDocument.Parse(text);
                var root = doc.RootElement;

                // Load cookies
                if (root.TryGetProperty("cookies", out var cookiesElem))
                {
                    try
                    {
                        var cookiesJson = cookiesElem.GetRawText();
                        var cookies = JsonSerializer.Deserialize<Cookie[]>(cookiesJson);
                        if (cookies != null && cookies.Length > 0)
                        {
                            await context.AddCookiesAsync(cookies);
                        }
                    }
                    catch { }
                }

                // Load localStorage
                if (root.TryGetProperty("localStorage", out var lsElem) && lsElem.ValueKind == JsonValueKind.Object)
                {
                    var dict = new Dictionary<string, string>();
                    foreach (var prop in lsElem.EnumerateObject())
                    {
                        dict[prop.Name] = prop.Value.GetString() ?? string.Empty;
                    }

                    var page = context.Pages.FirstOrDefault() ?? await context.NewPageAsync();
                    try
                    {
                        // Set items in localStorage
                        foreach (var kv in dict)
                        {
                            await page.EvaluateAsync("(k,v) => localStorage.setItem(k,v)", new object[] { kv.Key, kv.Value });
                        }
                    }
                    catch { }
                }
            }
            catch { }
        }
    }
}
