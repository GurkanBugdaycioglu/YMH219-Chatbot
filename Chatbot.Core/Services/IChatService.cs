using Chatbot.Core.Models;

namespace Chatbot.Core.Services;

public interface IChatService
{
    string ModelName { get; }
    IReadOnlyList<ChatMessage> GetHistory();
    Task<ChatMessage> SendMessageAsync(string userMessage, CancellationToken cancellationToken = default);
    void ClearHistory();
}