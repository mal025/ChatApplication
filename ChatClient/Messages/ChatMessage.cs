namespace ChatClient.Messages;

public class ChatMessage
{
    public string ChatId { get; set; } = "";
    public long Number { get; set; }
    public string User { get; set; } = "";
    public string Text { get; set; } = "";
    public DateTime Timestamp { get; set; }
}