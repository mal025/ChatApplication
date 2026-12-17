using ChatServer.Models;

namespace ChatServer.Repositories;

public interface IMessageRepository
{
    void Add(ChatMessage message);
    List<ChatMessage> GetAfter(string chatId, long number);
    long GetLastNumber(string chatId);
}