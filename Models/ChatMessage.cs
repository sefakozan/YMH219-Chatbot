namespace Ymh219Chatbot.Models;

public enum MessageRole { System, User, Assistant }

public sealed record ChatMessage(MessageRole Role, string Content, DateTime CreatedAt)
{
    public static ChatMessage User(string content) => new(MessageRole.User, content, DateTime.Now);
    public static ChatMessage Assistant(string content) => new(MessageRole.Assistant, content, DateTime.Now);
}
