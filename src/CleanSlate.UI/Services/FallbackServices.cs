using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CleanSlate.Core.Interfaces;
using CleanSlate.Core.Models;

namespace CleanSlate.UI.Services
{
    internal class DummyCleanSlateService : ICleanSlateService
    {
        public Task InitializeAsync() => Task.CompletedTask;
        public Task MorphToNewIdentityAsync(string? personaId = null) => Task.CompletedTask;
        public Task SwitchToProfileAsync(string profileId) => Task.CompletedTask;
        public Task SanitizeSystemAsync() => Task.CompletedTask;
        public SystemState GetCurrentState() => new SystemState { CurrentProfileId = "dummy", CurrentProfileName = "Fallback Profile", IsMorphed = false, StateTimestamp = DateTime.Now };
        public FrameworkStatus GetStatus() => new FrameworkStatus { IsInitialized = true, IsOperational = true, Uptime = DateTime.Now, ActiveServices = 0, TotalServices = 0 };
        public Task<SystemValidationResult> ValidateIntegrityAsync() => Task.FromResult(new SystemValidationResult { IsValid = true, IntegrityScore = 1.0, ValidationTime = DateTime.Now });
        public Task BackupProfilesAsync(string backupPath) => Task.CompletedTask;
        public Task RestoreProfilesAsync(string backupPath) => Task.CompletedTask;
        public Task<AIResponse> ProcessCommandAsync(string command) => Task.FromResult(new AIResponse { ResponseText = "(fallback) no AI available" });
        public Task ShutdownAsync() => Task.CompletedTask;
    }

    internal class DummyLocalAIService : ILocalAIService
    {
        public Task InitializeAsync() => Task.CompletedTask;
        public Task ConfigureModelAsync(string modelPath, string modelType) => Task.CompletedTask;
        public Task<AIResponse> ProcessCommandAsync(string command) => Task.FromResult(new AIResponse { ResponseText = "(fallback) AI not configured" });
        public AIStatus GetStatus() => new AIStatus { IsInitialized = false, IsModelLoaded = false, StatusMessage = "Fallback AI" };
        public Task<IEnumerable<string>> GetCommandSuggestionsAsync(string context) => Task.FromResult((IEnumerable<string>)new List<string>());
        public Task TrainWithFeedbackAsync(string command, string feedback) => Task.CompletedTask;
        public Task<IEnumerable<ConversationEntry>> GetConversationHistoryAsync(int limit = 50) => Task.FromResult((IEnumerable<ConversationEntry>)new List<ConversationEntry>());
        public Task ClearHistoryAsync() => Task.CompletedTask;
        public Task<ModelValidationResult> ValidateModelAsync(string modelPath) => Task.FromResult(new ModelValidationResult { IsValid = false, ErrorMessage = "Fallback: no model" });
    }
}
