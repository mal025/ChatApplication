# ChatApplication

> **Bemærk:** Denne README er en automatisk genereret guide lavet af Claude (AI).

En simpel real-time chat bygget med **ASP.NET Core SignalR**. Projektet består af en server, der håndterer beskeder og grupper, og en konsol-klient, man kan chatte fra.

## Indhold

- **ChatServer** – SignalR-server med en hub på `/chat`. Nummererer og gemmer beskeder i hukommelsen og sender dem ud til alle i samme gruppe.
- **ChatClient** – Konsol-applikation, der forbinder til serveren, går ind i en gruppe og sender/modtager beskeder.

## Arkitektur

```
ChatClient (konsol)  ──SignalR──>  ChatServer (/chat)
                                        │
                                   ChatHub            (tager imod kald fra klienter)
                                        │
                                   ChatService        (nummererer + sætter tidsstempel, trådsikker)
                                        │
                                   MessageRepository  (gemmer beskeder i hukommelsen pr. gruppe)
```

Serveren bruger dependency injection: `IChatService` og `IMessageRepository` registreres som singletons, så alle klienter deler den samme beskedhistorik, så længe serveren kører.

### Sådan virker beskeder

- Hver besked i en gruppe får et fortløbende **nummer** (1, 2, 3 …). Nummereringen er låst med `lock`, så to samtidige beskeder ikke kan få samme nummer.
- Klienten husker `lastSeen` (nummeret på den sidst sete besked). Når den går ind i en gruppe eller genopretter forbindelsen, henter den kun beskeder med et højere nummer – så man ikke får dubletter eller går glip af noget.
- `HubConnection` har `WithAutomaticReconnect()`. Ved genforbindelse melder klienten sig ind i gruppen igen og henter de beskeder, den gik glip af.

> **Bemærk:** Beskeder gemmes kun i hukommelsen (`MessageRepository`). Når serveren stoppes, forsvinder al historik.

## Krav

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Serveren kører på `http://localhost:5000` (fast adresse sat i `ChatServer/Program.cs`).

## Kom i gang

### 1. Start serveren

```bash
cd ChatServer
dotnet run
```

Serveren lytter nu på `http://localhost:5000`, og hubben ligger på `/chat`.

### 2. Start en eller flere klienter

Åbn en **ny terminal** for hver klient (åbn gerne flere for at chatte mellem dem):

```bash
cd ChatClient
dotnet run
```

Klienten spørger om:

1. **Dit navn** – det navn, dine beskeder vises med (tomt input → `anon`).
2. **Gruppe** – navnet på den chat du vil ind i, fx `gruppe1` (tomt input → `gruppe1`).

Skriv derefter en besked og tryk Enter for at sende. Alle klienter i samme gruppe ser beskeden med dens nummer:

```
1 Anna: Hej!
2 Bo: Hej Anna 👋
```

## Projektopbygning

```
ChatApplication.sln
├── ChatServer/
│   ├── Program.cs                     # Opsætning: SignalR, DI, hub på /chat, port 5000
│   ├── Hubs/ChatHub.cs                # JoinChat + SendMessage, grupper
│   ├── Services/
│   │   ├── IChatService.cs
│   │   └── ChatService.cs             # Nummerering, tidsstempel, trådsikkerhed
│   ├── Repositories/
│   │   ├── IMessageRepository.cs
│   │   └── MessageRepository.cs       # Lagring i hukommelsen pr. gruppe
│   └── Models/ChatMessage.cs          # Besked: ChatId, Number, User, Text, Timestamp
└── ChatClient/
    ├── Program.cs                     # Spørger om navn + gruppe, starter session
    ├── ChatSession.cs                 # Forbindelse, reconnect, send/modtag
    └── Messages/ChatMessage.cs        # Klientens beskedmodel
```

## Hub-metoder (API)

Hubben på `/chat` udstiller:

| Metode | Parametre | Returnerer | Beskrivelse |
| --- | --- | --- | --- |
| `JoinChat` | `chatId: string`, `lastSeen: long` | `List<ChatMessage>` | Melder klienten ind i gruppen og returnerer de beskeder, den ikke har set. |
| `SendMessage` | `chatId: string`, `user: string`, `text: string` | – | Gemmer beskeden og sender den til alle i gruppen via `ReceiveMessage`. |

Serveren kalder tilbage til klienterne med eventet `ReceiveMessage`, der leverer en `ChatMessage`.
