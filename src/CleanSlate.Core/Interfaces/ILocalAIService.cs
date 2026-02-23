using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CleanSlate.Core.Models;

namespace CleanSlate.Core.Interfaces
{
    /// <summary>
    /// Service for local AI inference and natural language command processing
    /// </summary>
    public interface ILocalAIService
    {
        /// <summary>
        /// Initialize the local AI service
        /// </summary>
        Task InitializeAsync();

        /// <summary>
        /// Configure the AI model
        /// </summary>
        /// <param name="modelPath">Path to the quantized model file</param>
        /// <param name="modelType">Type of model (Phi-3.5, Llama-3.2, etc.)</param>
        Task ConfigureModelAsync(string modelPath, string modelType);

        /// <summary>
        /// Process natural language command
        /// </summary>
        /// <param name="command">The natural language command</param>
        /// <returns>AI response with function calls if applicable</returns>
        Task<AIResponse> ProcessCommandAsync(string command);

        /// <summary>
        /// Get AI service status
        /// </summary>
        AIStatus GetStatus();

        /// <summary>
        /// Get command suggestions based on context
        /// </summary>
        /// <param name="context">Current application context</param>
        Task<IEnumerable<string>> GetCommandSuggestionsAsync(string context);

        /// <summary>
        /// Train AI with user feedback
        /// </summary>
        /// <param name="command">The original command</param>
        /// <param name="feedback">User feedback on the result</param>
        Task TrainWithFeedbackAsync(string command, string feedback);

        /// <summary>
        /// Get conversation history
        /// </summary>
        /// <param name="limit">Maximum number of entries to return</param>
        Task<IEnumerable<ConversationEntry>> GetConversationHistoryAsync(int limit = 50);

        /// <summary>
        /// Clear conversation history
        /// </summary>
        Task ClearHistoryAsync();

        /// <summary>
        /// Validate AI model compatibility
        /// </summary>
        /// <param name="modelPath">Path to the model file</param>
        Task<ModelValidationResult> ValidateModelAsync(string modelPath);
    }
}
