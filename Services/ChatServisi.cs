using System.Net.Http.Json;
using System.Text.Json;
using Ymh219Chatbot.Models;

namespace Ymh219Chatbot.Services;

/// <summary>Render üzerindeki Gemini backend'i ile iletişim kurar; API anahtarı masaüstü uygulamasına gömülmez.</summary>
public sealed class ChatServisi : IDisposable
{
    private const string VarsayilanEndpoint = "https://lumen-chatbot-api.onrender.com/api/chat";
    private readonly HttpClient _httpClient;
    private readonly List<ChatMessage> _history = [];
    private readonly string _endpoint;

    public IReadOnlyList<ChatMessage> History => _history;

    public ChatServisi(string? endpoint = null)
    {
        _endpoint = endpoint ?? Environment.GetEnvironmentVariable("LUMEN_API_ENDPOINT") ?? VarsayilanEndpoint;
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(90) };
        _history.Add(new(MessageRole.System, "Sen Lumen adında, YMH219 Nesne Tabanlı Programlama dersi için yardımcı olan bir asistansın. Türkçe, açık ve öğretici cevaplar ver. C# ve nesne yönelimli programlama sorularında kısa örnekler ve uygulanabilir adımlar kullan. Cevapları okunabilir Markdown ile düzenle.", DateTime.Now));
    }

    public async Task<string> MesajGonderAsync(string message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(message)) throw new ArgumentException("Mesaj boş bırakılamaz.", nameof(message));
        _history.Add(ChatMessage.User(message.Trim()));
        var payload = new
        {
            messages = _history.Select(x => new
            {
                role = x.Role switch { MessageRole.User => "user", MessageRole.System => "system", _ => "assistant" },
                content = x.Content
            })
        };

        try
        {
            using var response = await _httpClient.PostAsJsonAsync(_endpoint, payload, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode) throw new InvalidOperationException($"Gemini backend'i hata döndürdü ({(int)response.StatusCode}).");
            using var json = JsonDocument.Parse(body);
            var answer = json.RootElement.GetProperty("message").GetString()?.Trim();
            if (string.IsNullOrWhiteSpace(answer)) throw new InvalidOperationException("Gemini boş bir yanıt döndürdü.");
            _history.Add(ChatMessage.Assistant(answer));
            return answer;
        }
        catch (HttpRequestException ex)
        {
            _history.RemoveAt(_history.Count - 1);
            throw new InvalidOperationException("Gemini backend'ine bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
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
