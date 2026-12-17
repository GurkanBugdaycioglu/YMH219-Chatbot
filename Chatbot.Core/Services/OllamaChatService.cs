using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Chatbot.Core.Exceptions;
using Chatbot.Core.Models;

namespace Chatbot.Core.Services;

public sealed class OllamaChatService : IChatService
{
    private const string DefaultEndpoint = "http://localhost:11434/api/chat";

    private readonly HttpClient _httpClient;
    private readonly string _endpoint;
    private readonly string? _systemPrompt;
    private readonly List<ChatMessage> _history = [];

    public string ModelName { get; }

    public OllamaChatService(
        string modelName = "llama3.2",
        string? systemPrompt = null,
        string endpoint = DefaultEndpoint,
        HttpClient? httpClient = null)
    {
        if (string.IsNullOrWhiteSpace(modelName))
            throw new ArgumentException("Model adı boş olamaz.", nameof(modelName));

        ModelName = modelName.Trim();
        _systemPrompt = string.IsNullOrWhiteSpace(systemPrompt) ? null : systemPrompt.Trim();
        _endpoint = string.IsNullOrWhiteSpace(endpoint) ? DefaultEndpoint : endpoint.Trim();
        _httpClient = httpClient ?? CreateDefaultHttpClient();

        InitializeSystemPrompt();
    }

    private static HttpClient CreateDefaultHttpClient()
    {
        return new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(2)
        };
    }

    private void InitializeSystemPrompt()
    {
        if (_systemPrompt is not null)
        {
            _history.Add(new ChatMessage(ChatRole.System, _systemPrompt));
        }
    }

    public IReadOnlyList<ChatMessage> GetHistory() => _history.AsReadOnly();

    public void ClearHistory()
    {
        _history.Clear();
        InitializeSystemPrompt();
    }

    public async Task<ChatMessage> SendMessageAsync(
        string userMessage,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userMessage))
            throw new ChatServiceException("Lütfen göndermek için bir mesaj yazın.");

        var userEntry = new ChatMessage(ChatRole.User, userMessage);
        _history.Add(userEntry);

        var requestPayload = new OllamaChatRequest
        {
            Model = ModelName,
            Stream = false,
            Messages = _history.Select(m => new OllamaMessageDto
            {
                Role = m.ToApiRole(),
                Content = m.Content
            }).ToList()
        };

        try
        {
            using HttpResponseMessage response = await _httpClient.PostAsJsonAsync(
                _endpoint,
                requestPayload,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _history.Remove(userEntry);
                string errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
                string detail = string.IsNullOrWhiteSpace(errorBody)
                    ? response.ReasonPhrase ?? "Bilinmeyen hata."
                    : errorBody;

                throw new ChatServiceException(
                    $"LLM servisi HTTP {(int)response.StatusCode} hatası döndürdü: {detail}");
            }

            await using Stream responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            OllamaChatResponse? apiResponse = await JsonSerializer.DeserializeAsync<OllamaChatResponse>(
                responseStream,
                cancellationToken: cancellationToken);

            string? replyContent = apiResponse?.Message?.Content;
            if (string.IsNullOrWhiteSpace(replyContent))
            {
                _history.Remove(userEntry);
                throw new ChatServiceException("LLM servisinden boş veya geçersiz bir yanıt alındı.");
            }

            var assistantEntry = new ChatMessage(ChatRole.Assistant, replyContent);
            _history.Add(assistantEntry);
            return assistantEntry;
        }
        catch (ChatServiceException)
        {
            throw;
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _history.Remove(userEntry);
            throw new ChatServiceException("Model yanıtı zaman aşımına uğradı. Lütfen tekrar deneyin.", ex);
        }
        catch (HttpRequestException ex)
        {
            _history.Remove(userEntry);
            throw new ChatServiceException(
                "Yerel LLM servisine (Ollama) ulaşılamadı. Ollama'nın çalışır durumda olduğundan emin olun.",
                ex);
        }
        catch (JsonException ex)
        {
            _history.Remove(userEntry);
            throw new ChatServiceException("LLM servisinden dönen JSON verisi çözümlenemedi.", ex);
        }
    }

    private sealed class OllamaChatRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("stream")]
        public bool Stream { get; set; }

        [JsonPropertyName("messages")]
        public List<OllamaMessageDto> Messages { get; set; } = [];
    }

    private sealed class OllamaChatResponse
    {
        [JsonPropertyName("message")]
        public OllamaMessageDto? Message { get; set; }
    }

    private sealed class OllamaMessageDto
    {
        [JsonPropertyName("role")]
        public string Role { get; set; } = string.Empty;

        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;
    }
}