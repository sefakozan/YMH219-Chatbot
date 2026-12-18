using System.Net.Http.Json;
using System.Text.Json;
using Ymh219Chatbot.Models;

namespace Ymh219Chatbot.Services;

/// <summary>LLM iletişimini arayüzden ayırır; geçmişi her isteğe bağlam olarak ekler.</summary>
public sealed class ChatServisi : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly List<ChatMessage> _history = [];
    private readonly string _endpoint;
    private readonly string _model;

    public IReadOnlyList<ChatMessage> History => _history;

    public ChatServisi(string endpoint = "http://localhost:11434/api/chat", string model = "llama3.2")
    {
        _endpoint = endpoint;
        _model = model;
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(90) };
        _history.Add(new(MessageRole.System, "Sen YMH219 Nesne Tabanlı Programlama dersi için yardımcı olan, açık ve kısa cevaplar veren bir ders asistanısın.", DateTime.Now));
    }

    public async Task<string> MesajGonderAsync(string message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(message)) throw new ArgumentException("Mesaj boş bırakılamaz.", nameof(message));
        _history.Add(ChatMessage.User(message.Trim()));
        var payload = new
        {
            model = _model,
            stream = false,
            messages = _history.Select(x => new { role = x.Role switch { MessageRole.User => "user", MessageRole.System => "system", _ => "assistant" }, content = x.Content })
        };
        try
        {
            using var response = await _httpClient.PostAsJsonAsync(_endpoint, payload, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode) throw new InvalidOperationException($"Model servisi hata döndürdü ({(int)response.StatusCode}).");
            using var json = JsonDocument.Parse(body);
            var answer = json.RootElement.GetProperty("message").GetProperty("content").GetString()?.Trim();
            if (string.IsNullOrWhiteSpace(answer)) throw new InvalidOperationException("Model boş bir yanıt döndürdü.");
            _history.Add(ChatMessage.Assistant(answer));
            return answer;
        }
        catch (HttpRequestException ex)
        {
            _history.RemoveAt(_history.Count - 1);
            throw new InvalidOperationException("Yerel model servisine bağlanılamadı. Ollama'nın çalıştığından emin olun.", ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _history.RemoveAt(_history.Count - 1);
            throw new InvalidOperationException("Model yanıt süresi doldu. Lütfen daha kısa bir mesaj deneyin.", ex);
        }
    }

    public void Temizle() => _history.RemoveAll(x => x.Role != MessageRole.System);
    public void Dispose() => _httpClient.Dispose();
}
