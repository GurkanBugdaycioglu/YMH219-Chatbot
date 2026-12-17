namespace Chatbot.Core.Models;

public sealed class ChatMessage
{
    public ChatRole Role { get; }
    public string Content { get; }
    public DateTime Timestamp { get; }

    public ChatMessage(ChatRole role, string content, DateTime? timestamp = null)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Mesaj içeriği boş olamaz.", nameof(content));

        Role = role;
        Content = content.Trim();
        Timestamp = timestamp ?? DateTime.Now;
    }

    public string ToApiRole() => Role switch
    {
        ChatRole.System => "system",
        ChatRole.User => "user",
        ChatRole.Assistant => "assistant",
        _ => "user"
    };
}