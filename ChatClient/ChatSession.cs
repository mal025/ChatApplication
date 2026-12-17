using ChatClient.Messages;
using Microsoft.AspNetCore.SignalR.Client;

namespace ChatClient;

public class ChatSession
{
    private string user;
    private string chatId;
    private long lastSeen = 0; // Nummeret på den sidste besked, klienten har set
    private HubConnection connection; // forbindelsen til serverens hub

    public ChatSession(string user, string chatId)
    {
        this.user = user;
        this.chatId = chatId;
        
        // builder til at oprette en hubconnection på :5000/chat med automatisk reconnect
        HubConnectionBuilder builder = new HubConnectionBuilder();
        builder.WithUrl("http://localhost:5000/chat");
        builder.WithAutomaticReconnect();
        connection = builder.Build();
    }

    public async Task Run()
    {
        // Når serveren sender "ReceiveMessage", kør void ShowMessage()
        connection.On<ChatMessage>("ReceiveMessage", ShowMessage);

        // Tilmelder OnReconnected til hændelsen Reconnected.
        // HubConnectionopdaget opdager selv, når forbindelsen er genoprettet, og udløser hændelsen
        // Så kører SignalR alle tilmeldte metoder med det nye connectionId som parameter.
        connection.Reconnected += OnReconnected;

        await connection.StartAsync();
        await JoinChat();

        Console.WriteLine("Skriv en besked:");
        while (true)
        {
            string? text = Console.ReadLine();
            if (text != null)
            {
                // Bruger InvokeAsync til at fortælle serveren hvilken metode og data den skal arbejde med
                await connection.InvokeAsync("SendMessage", chatId, user, text);
            }
        }
    }

    // Går ind i chatten og viser de beskeder, klienten ikke har set.
    private async Task JoinChat()
    {
        List<ChatMessage> missed = await connection.InvokeAsync<List<ChatMessage>>("JoinChat", chatId, lastSeen);
        foreach (ChatMessage message in missed)
        {
            ShowMessage(message);
        }
    }

    // Efter en genforbindelse er klienten ikke i gruppen længere, så den skal ind igen.
    private async Task OnReconnected(string? connectionId)
    {
        Console.WriteLine("Forbindelsen er genoprettet");
        await JoinChat();
    }

    private void ShowMessage(ChatMessage message)
    {
        // Har vi allerede set beskeden, ignorerer vi den.
        if (message.Number <= lastSeen)
        {
            return;
        }

        lastSeen = message.Number;
        Console.WriteLine(message.Number + " " + message.User + ": " + message.Text);
    }
}