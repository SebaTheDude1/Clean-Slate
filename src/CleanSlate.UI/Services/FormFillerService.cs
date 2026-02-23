using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Playwright;
using CleanSlate.UI.Models;

namespace CleanSlate.UI.Services
{
    public class FormAction
    {
        public string? Action { get; set; } // "type", "fill", "click"
        public string? Selector { get; set; }
        public string? Value { get; set; }
        public int PauseMs { get; set; } = 250;
        public int CharDelayMs { get; set; } = 25;
    }

    public class FormFillerService
    {
        private readonly LaunchService _launcher;

        public FormFillerService(LaunchService launcher)
        {
            _launcher = launcher;
        }

        public async Task<bool> RunFormFillAsync(IdentityProfile profile, string url, IEnumerable<FormAction> actions)
        {
            if (profile == null) return false;

            var ctx = await _launcher.GetOrCreateContextAsync(profile);
            if (ctx == null) return false;

            IPage page = ctx.Pages.FirstOrDefault() ?? await ctx.NewPageAsync();

            try
            {
                await page.GotoAsync(url);

                foreach (var a in actions)
                {
                    var act = (a.Action ?? string.Empty).ToLowerInvariant();
                    if (act == "type")
                    {
                        try { await page.TypeAsync(a.Selector ?? string.Empty, a.Value ?? string.Empty, new PageTypeOptions { Delay = a.CharDelayMs }); } catch { }
                    }
                    else if (act == "fill")
                    {
                        try { await page.FillAsync(a.Selector ?? string.Empty, a.Value ?? string.Empty); } catch { }
                    }
                    else if (act == "click")
                    {
                        try { await page.ClickAsync(a.Selector ?? string.Empty); } catch { }
                    }

                    await Task.Delay(Math.Max(0, a.PauseMs));
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
