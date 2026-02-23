using System.Text.Json;
using Xunit;
using CleanSlate.UI.Services;

namespace CleanSlate.IntegrationTests
{
    public class FormFillerTests
    {
        [Fact]
        public void FormAction_Serialization_Roundtrip_Works()
        {
            var actions = new[]
            {
                new FormAction { Action = "fill", Selector = "#name", Value = "Alice" },
                new FormAction { Action = "type", Selector = "#bio", Value = "Hello", CharDelayMs = 10 }
            };

            var json = JsonSerializer.Serialize(actions);
            var parsed = JsonSerializer.Deserialize<FormAction[]>(json);

            Assert.NotNull(parsed);
            Assert.Equal(actions.Length, parsed.Length);
            Assert.Equal(actions[0].Action, parsed[0].Action);
            Assert.Equal(actions[0].Selector, parsed[0].Selector);
            Assert.Equal(actions[0].Value, parsed[0].Value);
            Assert.Equal(actions[1].CharDelayMs, parsed[1].CharDelayMs);
        }
    }
}
