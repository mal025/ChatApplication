using ChatServer.Models;
using ChatServer.Repositories;

namespace ChatServer.Services;

// Indeholder reglerne for beskeder: nummerering og tidspunkt.
// Bruger repositoryet til lagring.
public class ChatService : IChatService
{
    private IMessageRepository repository;
    private ILogger<ChatService> logger;

    // Bruges som lås. Kun én tråd ad gangen kan være inde i en lock med dette objekt.
    private readonly object lockObject = new object();

    public ChatService(IMessageRepository repository, ILogger<ChatService> logger)
    {
        this.repository = repository;
        this.logger = logger;
    }

    public ChatMessage SendMessage(string chatId, string user, string text)
    {
        // Uden lock kunne to samtidige beskeder læse det samme sidste nummer og dermed begge få det samme nummer.
        lock (lockObject)
        {
            long number = repository.GetLastNumber(chatId) + 1;
            DateTime timestamp = DateTime.UtcNow;

            ChatMessage message = new ChatMessage(chatId, number, user, text, timestamp);
            repository.Add(message);

            logger.LogInformation("Besked {Number} gemt i {ChatId} fra {User}", number, chatId, user);
            return message;
        }
    }

    public List<ChatMessage> GetNewMessages(string chatId, long lastSeen)
    {
        // Lock her, så vi ikke læser listen, mens en anden tråd tilføjer en besked.
        lock (lockObject)
        {
            return repository.GetAfter(chatId, lastSeen);
        }
    }
}