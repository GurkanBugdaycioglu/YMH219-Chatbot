namespace Chatbot.Core.Exceptions;

public sealed class ChatServiceException : Exception
{
    public ChatServiceException(string message) : base(message){}

    public ChatServiceException(string message, Exception innerException)
        : base(message, innerException){}
}