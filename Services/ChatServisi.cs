using System.Net.Http.Json;
using System.Text.Json;
using Ymh219Chatbot.Models;

namespace Ymh219Chatbot.Services;

/// <summary>Gemini iletişimini arayüzden ayırır; geçmişi her isteğe bağlam olarak ekler.</summary>
public sealed class ChatServisi : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly List<ChatMessage> _history = [];
    private readonly string _apiKey;
    private readonly string _model;

    public IReadOnlyList<ChatMessage> History => _history;

    public ChatServisi(string? apiKey = null, string? model = null)
    {
        _apiKey = apiKey ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? string.Empty;
        _model = model ?? Environment.GetEnvironmentVariable("GEMINI_MODEL") ?? "gemini-3.5-flash-lite";
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(90) };
        _history.Add(new(MessageRole.System, "Sen Lumen adında, YMH219 Nesne Tabanlı Programlama dersi için yardımcı olan bir asistansın. Türkçe, açık ve öğretici cevaplar ver. C# ve nesne yönelimli programlama sorularında kısa örnekler ve uygulanabilir adımlar kullan. Cevapları okunabilir Markdown ile düzenle.", DateTime.Now));
    }

    public async Task<string> MesajGonderAsync(string message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(message)) throw new ArgumentException("Mesaj boş bırakılamaz.", nameof(message));
        if (string.IsNullOrWhiteSpace(_apiKey)) throw new InvalidOperationException("GEMINI_API_KEY ortam değişkeni tanımlı değil.");

        _history.Add(ChatMessage.User(message.Trim()));
        var systemMessage = _history.First(x => x.Role == MessageRole.System);
        var payload = new
        {
            systemInstruction = new { parts = new[] { new { text = systemMessage.Content } } },
            contents = _history
                .Where(x => x.Role != MessageRole.System)
                .Select(x => new
                {
                    role = x.Role == MessageRole.Assistant ? "model" : "user",
                    parts = new[] { new { text = x.Content } }
                }),
            generationConfig = new { temperature = 0.55, maxOutputTokens = 1200 }
        };

        try
        {
            var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={Uri.EscapeDataString(_apiKey)}";
            using var response = await _httpClient.PostAsJsonAsync(endpoint, payload, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode) throw new InvalidOperationException($"Gemini yanıt vermedi ({(int)response.StatusCode}).");
            using var json = JsonDocument.Parse(body);
            var answer = json.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString()?.Trim();
            if (string.IsNullOrWhiteSpace(answer)) throw new InvalidOperationException("Gemini boş bir yanıt döndürdü.");
            _history.Add(ChatMessage.Assistant(answer));
            return answer;
        }
        catch (HttpRequestException ex)
        {
            _history.RemoveAt(_history.Count - 1);
            throw new InvalidOperationException("Gemini servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _history.RemoveAt(_history.Count - 1);
            throw new InvalidOperationException("Gemini yanıt süresi doldu. Lütfen daha kısa bir mesaj deneyin.", ex);
        }
    }

    public void Temizle() => _history.RemoveAll(x => x.Role != MessageRole.System);
    public void Dispose() => _httpClient.Dispose();
}
