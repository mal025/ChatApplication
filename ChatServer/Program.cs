using ChatServer.Hubs;
using ChatServer.Repositories;
using ChatServer.Services;

namespace ChatServer;

public class Program
{
    public static void Main(string[] args)
    {
        // 1. Gør serveren klar
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        builder.Services.AddSignalR();
        builder.Services.AddSingleton<IMessageRepository, MessageRepository>();
        builder.Services.AddSingleton<IChatService, ChatService>();

        // 2. Byg serveren og fortæl, at ChatHub ligger på adressen /chat
        WebApplication app = builder.Build();
        app.MapHub<ChatHub>("/chat");

        // 3. Start serveren på port 5000
        app.Run("http://localhost:5000");
    }
}

