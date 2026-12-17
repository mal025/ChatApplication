using ChatServer.Models;

namespace ChatServer.Repositories
{
    // Gemmer beskeder i hukommelsen i et dictionary, opdelt efter chat.
    public class MessageRepository : IMessageRepository
    {
        // Nøgle: ChatId (fx "gruppe1").
        // Værdi: beskederne i den chat tilhørende gruppen.
        private Dictionary<string, List<ChatMessage>> chats = new Dictionary<string, List<ChatMessage>>();

        // Gemmer en besked sidst i sin chat. Opretter chatten, hvis det er den første besked.
        public void Add(ChatMessage message)
        {
            if (!chats.ContainsKey(message.ChatId))
            {
                chats[message.ChatId] = new List<ChatMessage>(); // Opretter listen til den nye chat hvis det er en ny chat
            }

            chats[message.ChatId].Add(message);
        }

        // Henter alle beskeder i en chat med et nummer højere end det angivne.
        // Bruges af servicelaget til at give en klient de beskeder, den ikke har set.
        public List<ChatMessage> GetAfter(string chatId, long number)
        {
            List<ChatMessage> result = new List<ChatMessage>();

            if (!chats.ContainsKey(chatId))
            {
                return result;
            }

            List<ChatMessage> messages = chats[chatId];

            // Vi starter ved den nyeste besked og går baglæns, indtil vi når en besked klienten har set.
            int i = messages.Count - 1;
            while (i >= 0 && messages[i].Number > number)
            {
                result.Add(messages[i]);
                i = i - 1;
            }

            // Vi har samlet dem fra nyeste til ældste, så listen vendes til den rigtige rækkefølge.
            result.Reverse();
            return result;
        }

        // Finder det seneste nummer i en chat (0, hvis chatten ikke findes eller er tom).
        // Bruges af servicelaget til at give den næste besked et nummer.
        public long GetLastNumber(string chatId)
        {
            if (!chats.ContainsKey(chatId))
            {
                return 0;
            }

            List<ChatMessage> messages = chats[chatId];
            if (messages.Count == 0)
            {
                return 0;
            }

            ChatMessage lastMessage = messages[messages.Count - 1];
            return lastMessage.Number;
        }
    }
}