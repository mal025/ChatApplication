namespace ChatServer.Models;

public class ChatMessage
{
    public string ChatId { get; set; } = "";
    public long Number { get; set; }
    public string User { get; set; } = "";
    public string Text { get; set; } = "";
    public DateTime Timestamp { get; set; }

    public ChatMessage()
    {
    }

    public ChatMessage(string chatId, long number, string user, string text, DateTime timestamp)
    {
        ChatId = chatId;
        Number = number;
        User = user;
        Text = text;
        Timestamp = timestamp;
    }
}