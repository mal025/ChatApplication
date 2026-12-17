using ChatServer.Models;
using ChatServer.Services;
using Microsoft.AspNetCore.SignalR;

namespace ChatServer.Hubs;

// Tager imod kald fra klienterne og leverer beskeder til de rigtige grupper.
public class ChatHub : Hub
{
    private IChatService chatService;
    private ILogger<ChatHub> logger;

    public ChatHub(IChatService chatService, ILogger<ChatHub> logger)
    {
        this.chatService = chatService;
        this.logger = logger;
    }

    // Kaldes automatisk af SignalR, når en klient forbinder.
    public override async Task OnConnectedAsync()
    {
        logger.LogInformation("Klient forbundet: {ConnectionId}", Context.ConnectionId);
        await base.OnConnectedAsync();
    }
    // Kaldes automatisk af SignalR, når en klient afbrydes.
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        logger.LogInformation("Klient afbrudt: {ConnectionId}", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    // Klienten går ind i en chat og får de beskeder, den ikke har set.
    public async Task<List<ChatMessage>> JoinChat(string chatId, long lastSeen)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, chatId);

        List<ChatMessage> newMessages = chatService.GetNewMessages(chatId, lastSeen);
        return newMessages;
    }

    // Klienten sender en besked. Servicen giver den nummer og tidspunkt, og hubben leverer den til gruppen.
    public async Task SendMessage(string chatId, string user, string text)
    {
        ChatMessage message = chatService.SendMessage(chatId, user, text);
        await Clients.Group(chatId).SendAsync("ReceiveMessage", message);
    }
}