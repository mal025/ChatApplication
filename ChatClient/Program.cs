namespace ChatClient;

public class Program
{
    public static async Task Main(string[] args)
    {
        Console.Write("Dit navn: ");
        string? user = Console.ReadLine();
        if (user == null)
        {
            user = "anon";
        }

        Console.Write("Gruppe: ");
        string? chatId = Console.ReadLine();
        if (chatId == null)
        {
            chatId = "gruppe1";
        }

        ChatSession session = new ChatSession(user, chatId);
        await session.Run();
    }
}