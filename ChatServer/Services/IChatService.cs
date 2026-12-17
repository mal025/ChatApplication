using ChatServer.Models;

namespace ChatServer.Services;

public interface IChatService
{
    // Giver en ny besked et nummer og et tidspunkt, gemmer den og returnerer den.
    ChatMessage SendMessage(string chatId, string user, string text);

    // Henter de beskeder i en chat, som er nyere end lastSeen (nummer højere end lastSeen).
    List<ChatMessage> GetNewMessages(string chatId, long lastSeen);
}